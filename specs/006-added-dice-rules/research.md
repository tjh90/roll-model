# Research: Reroll and Minimum for Added Dice

There were no unknown technologies. These are the design choices, checked against the current code.

## 1. Where the choice lives in the request

**Decision**: an `AddedDice` record on `RollRequest`, holding the added groups and a yes-or-no `IncludeAdded` that is
false by default. It replaces the list of added groups. The maintainer asked for this after the first version, which
had `IncludeAdded` directly on `RollRequest`.

**Rationale**: the choice means nothing without added dice, so the two belong together, as `Reroll` holds its own
limit. The record can still hold the choice with no dice, so the core still checks for that.

**Alternatives considered**:

- A property directly on `RollRequest`: a smaller change, but it separates the choice from the dice it affects.
- A flag on `Reroll` and another for the minimum: allows combinations that the specification does not offer.
- A flag on each added group: covering only some groups is out of scope.

## 2. One pool or separate handling

**Decision**: roll the main dice and any included added dice into one list, apply reroll and minimum to that list,
then split it and apply the keep rule to the main dice.

**Rationale**: the limit is shared, so all the dice must be known before any is chosen. With the option off, the
list holds only main dice, which is exactly what happens today. There is one code path to test.

**Alternatives considered**:

- A second path for when the option is on: repeats the reroll and minimum rules.
- Always putting added dice in the pool, and skipping them later: changes the order of random values for existing
  requests.

## 3. Order of random values

**Decision**: with the option on, the order is main dice, added groups, rerolls from the greatest gain down, then
subtracted groups. With it off, the order stays as it is.

**Rationale**: the [core contract](../001-dice-roller-cli/contracts/core-api.md) lets tests rely on the order.
Users cannot see the difference, because random values are independent.

**Alternatives considered**: rolling all the dice before any reroll in every case. It would be one order to
describe, but it would change a documented order for no benefit to users.

## 4. Comparing expected gains

**Decision**: compare `sides + 1 - 2 × face`, highest first, with a stable sort.

**Rationale**: a die's average is `(sides + 1) / 2`, so this is twice the gain and always a whole number. A stable
sort leaves equal dice in the order rolled, with main dice first. For dice of one size, it orders them from the
lowest face up, as today.

**Alternatives considered**:

- Fractions: these work, but need care when comparing for equality.
- Allowing for the minimum in the gain: rejected in the specification. It would make a 1 and a 2 equal under a
  minimum of 3, and so change which die is rerolled today.

## 5. Which die size an error names

**Decision**: check the reroll value and the minimum against the smallest die that they apply to, and name it.
The existing messages are reused.

**Rationale**: a value that suits the smallest die suits them all. Naming the first unsuitable die instead could
lead the user through several errors in turn.

**Alternatives considered**: a new message that lists every size. It is longer, and does not help the user more.

## 6. Which layer rejects invalid combinations

**Decision**: the core rejects all three combinations in FR-011.

**Rationale**: a request can express each of them, so the earlier rule applies: front ends reject only what a
request cannot express. Both front ends then show the same message.

**Alternatives considered**: a CLI message such as `--include-added needs --reroll or --min.` It would match
`--reroll-limit needs --reroll.`, but the core would still need its own check.

## 7. The control in the desktop app

**Decision**: a checkbox below the bonus dice rows, shown only when there is an added group and reroll or minimum
is on. When it is hidden, the request leaves the option out.

**Rationale**: it always concerns added dice, so it belongs with them. Hiding it keeps ordinary Bless rolls free of
a choice that they do not need. Turning a rule off then never causes an error about a leftover choice.
`Limit rerolls` already works in this way.

**Alternatives considered**:

- Always showing it with the bonus dice: turning off the minimum would leave a roll that is rejected until the user
  also clears the checkbox.
- A checkbox under both reroll and minimum: two controls for one choice.
- A seventh button under `Extra rules`: suggests a separate rule, and needs others to be on first.

## 8. Wording for the reroll limit

**Decision**: the help describes the order as `furthest below average first`.

**Rationale**: it is correct with the option on or off, and short enough for a help line. The guide explains it in
full.

**Alternatives considered**: keeping `lowest first` and adding an exception to the new option. The two lines would
then disagree when read separately.
