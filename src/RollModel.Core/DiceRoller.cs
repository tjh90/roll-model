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
        DiceString dice = DiceString.ParseRoll(request.Dice);

        return [RollOnce(dice)];
    }

    private RollResult RollOnce(DiceString dice)
    {
        DieResult[] main = [.. Enumerable.Range(0, dice.Count).Select(_ => RollPlainDie(dice.Sides))];

        return new RollResult(
            Label: null,
            Total: main.Sum(die => die.Final) + dice.Modifier,
            dice.Modifier,
            FindNatural(main),
            main,
            Added: [],
            Subtracted: []);
    }

    private DieResult RollPlainDie(int sides)
    {
        int face = _rollDie(sides);
        return new DieResult(
            sides, Original: face, face, Final: face, Rerolled: false, Raised: false, Dropped: false);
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
