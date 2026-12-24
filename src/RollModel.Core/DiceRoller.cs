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
        DieResult[] main = RollMain(roll);
        DieResult[] added = RollBonus(roll.Added);
        DieResult[] subtracted = RollBonus(roll.Subtracted);
        int total = main.Where(die => !die.Dropped).Sum(die => die.Final)
            + added.Sum(die => die.Final)
            - subtracted.Sum(die => die.Final)
            + roll.Main.Modifier;

        return new RollResult(
            roll.Request.Label,
            total,
            roll.Main.Modifier,
            FindNatural(main),
            main,
            added,
            subtracted);
    }

    private DieResult[] RollMain(ValidRoll roll)
    {
        RollRequest request = roll.Request;
        int sides = roll.Main.Sides;
        int count = request.Mode == RollMode.Normal ? roll.Main.Count : 2;
        Keep? keep = request.Mode switch
        {
            RollMode.Advantage => new Keep(KeepWhich.Highest, 1),
            RollMode.Disadvantage => new Keep(KeepWhich.Lowest, 1),
            _ => request.Keep,
        };

        int[] originals = RollFaces(count, sides);
        int[] faces = [.. originals];
        HashSet<int> rerolled = [];
        foreach (int index in FindRerolls(originals, request))
        {
            faces[index] = _rollDie(sides);
            rerolled.Add(index);
        }

        HashSet<int> kept = FindKept(faces, keep);

        return [.. faces.Select((face, index) =>
        {
            int final = Math.Max(face, request.Minimum ?? face);
            return new DieResult(
                sides,
                originals[index],
                face,
                final,
                Rerolled: rerolled.Contains(index),
                Raised: final > face,
                Dropped: !kept.Contains(index));
        })];
    }

    private DieResult[] RollBonus(IEnumerable<DiceString> groups) =>
        [.. groups.SelectMany(group => RollFaces(group.Count, group.Sides)
            .Select(face => new DieResult(
                group.Sides, face, face, face, Rerolled: false, Raised: false, Dropped: false)))];

    private int[] RollFaces(int count, int sides)
    {
        int[] faces = new int[count];
        for (int index = 0; index < count; index++)
        {
            faces[index] = _rollDie(sides);
        }

        return faces;
    }

    /// <summary>Finds dice to reroll, lowest first. Equal dice stay in the order rolled.</summary>
    private static int[] FindRerolls(int[] faces, RollRequest request)
    {
        if (request.Reroll is not { } reroll)
        {
            return [];
        }

        int limit = request.Mode == RollMode.Normal ? reroll.Limit ?? faces.Length : 1;
        return [.. Enumerable.Range(0, faces.Length)
            .Where(index => faces[index] <= reroll.Value)
            .OrderBy(index => faces[index])
            .Take(limit)];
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
