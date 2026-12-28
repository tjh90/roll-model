using System.Security.Cryptography;

namespace RollModel.Core;

/// <summary>Validates and makes rolls. Every front end uses this, so they share the same rules.</summary>
public sealed class DiceRoller
{
    private readonly Func<int, int> _rollDie;

    /// <summary>Creates a roller that uses the operating system's secure random source.</summary>
    public DiceRoller()
        : this(sides => RandomNumberGenerator.GetInt32(1, sides + 1))
    {
    }

    /// <summary>Creates a roller with a chosen source of faces, so that tests are repeatable.</summary>
    /// <param name="rollDie">Receives a number of sides and returns a face from 1 to that number.</param>
    public DiceRoller(Func<int, int> rollDie)
    {
        ArgumentNullException.ThrowIfNull(rollDie);
        _rollDie = rollDie;
    }

    /// <summary>Makes a roll, returning one result per repetition.</summary>
    /// <exception cref="InvalidRollException">The request is invalid. No dice were rolled.</exception>
    public IReadOnlyList<RollResult> Roll(RollRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        ValidRoll roll = RollValidator.Validate(request);

        RollResult[] results = new RollResult[request.Times];
        for (int index = 0; index < results.Length; index++)
        {
            results[index] = RollOnce(roll);
        }

        return results;
    }

    private RollResult RollOnce(ValidRoll roll)
    {
        RollRequest request = roll.Request;
        int mainCount = request.Mode == RollMode.Normal ? roll.Main.Count : 2;
        int[] mainSides = [.. Enumerable.Repeat(roll.Main.Sides, mainCount)];

        bool includeAdded = request.Added.IncludeAdded;

        // The reroll limit is shared by every die that the rules apply to, so those are rolled together.
        DieResult[] pool = RollWithRules(
            includeAdded ? [.. mainSides, .. GetSides(roll.Added)] : mainSides, request);
        DieResult[] main = ApplyKeep(pool[..mainCount], request);
        DieResult[] added = includeAdded ? pool[mainCount..] : RollPlain(roll.Added);
        DieResult[] subtracted = RollPlain(roll.Subtracted);
        int subtotal = main.Where(die => !die.Dropped).Sum(die => die.Final)
            + added.Sum(die => die.Final)
            - subtracted.Sum(die => die.Final);
        int multiplier = request.Multiplier ?? 1;

        return new RollResult(
            request.Label,
            (subtotal * multiplier) + roll.Main.Modifier,
            roll.Main.Modifier,
            multiplier,
            FindNatural(main),
            main,
            added,
            subtracted);
    }

    /// <summary>Rolls one die for each number of sides, then applies the reroll and minimum.</summary>
    private DieResult[] RollWithRules(int[] sides, RollRequest request)
    {
        int[] originals = [.. sides.Select(_rollDie)];
        int[] faces = [.. originals];
        HashSet<int> rerolled = [];
        foreach (int index in FindRerolls(sides, originals, request))
        {
            faces[index] = _rollDie(sides[index]);
            rerolled.Add(index);
        }

        return [.. faces.Select((face, index) =>
        {
            int final = Math.Max(face, request.Minimum ?? face);
            return new DieResult(
                sides[index],
                originals[index],
                face,
                final,
                Rerolled: rerolled.Contains(index),
                Raised: final > face,
                Dropped: false);
        })];
    }

    /// <summary>Rolls dice that no rule applies to.</summary>
    private DieResult[] RollPlain(IEnumerable<DiceString> groups) =>
        [.. GetSides(groups).Select(sides =>
        {
            int face = _rollDie(sides);
            return new DieResult(
                sides, face, face, face, Rerolled: false, Raised: false, Dropped: false);
        })];

    /// <summary>The number of sides of each die, in the order rolled.</summary>
    private static IEnumerable<int> GetSides(IEnumerable<DiceString> groups) =>
        groups.SelectMany(group => Enumerable.Repeat(group.Sides, group.Count));

    /// <summary>
    /// Finds dice to reroll, greatest expected gain first. The gain is a die's average, less the face
    /// it shows. Equal gains stay in the order rolled.
    /// </summary>
    private static int[] FindRerolls(int[] sides, int[] faces, RollRequest request)
    {
        if (request.Reroll is not { } reroll)
        {
            return [];
        }

        int limit = request.Mode == RollMode.Normal ? reroll.Limit ?? faces.Length : 1;

        // Doubling the gain keeps it a whole number, because an average can end in a half.
        return [.. Enumerable.Range(0, faces.Length)
            .Where(index => faces[index] <= reroll.Value)
            .OrderByDescending(index => sides[index] + 1 - (2 * faces[index]))
            .Take(limit)];
    }

    private static DieResult[] ApplyKeep(DieResult[] dice, RollRequest request)
    {
        Keep? keep = request.Mode switch
        {
            RollMode.Advantage => new Keep(KeepWhich.Highest, 1),
            RollMode.Disadvantage => new Keep(KeepWhich.Lowest, 1),
            _ => request.Keep,
        };

        HashSet<int> kept = FindKept([.. dice.Select(die => die.Face)], keep);
        return [.. dice.Select((die, index) => die with { Dropped = !kept.Contains(index) })];
    }

    /// <summary>
    /// Finds dice to keep. Equal dice stay in the order rolled. Comparing faces is enough, because
    /// raising dice to a minimum never changes which of two faces is higher, only whether they tie.
    /// </summary>
    private static HashSet<int> FindKept(int[] faces, Keep? keep)
    {
        IEnumerable<int> indexes = Enumerable.Range(0, faces.Length);
        return keep switch
        {
            null => [.. indexes],
            { Which: KeepWhich.Highest } =>
                [.. indexes.OrderByDescending(index => faces[index]).Take(keep.Count)],
            _ => [.. indexes.OrderBy(index => faces[index]).Take(keep.Count)],
        };
    }

    private static Natural? FindNatural(IEnumerable<DieResult> main)
    {
        DieResult[] kept = [.. main.Where(die => !die.Dropped)];
        return kept switch
        {
            [{ Sides: 20, Face: 20 }] => Natural.Twenty,
            [{ Sides: 20, Face: 1 }] => Natural.One,
            _ => null,
        };
    }
}
