using RollModel.Core;
using Xunit;

namespace RollModel.Tests;

/// <summary>Supplies listed faces in order, in place of random ones.</summary>
internal sealed class ScriptedDice(params int[] faces)
{
    private readonly Queue<int> _faces = new(faces);

    public DiceRoller Roller => new(RollDie);

    /// <summary>Makes a roll that must use exactly the listed faces.</summary>
    public static IReadOnlyList<RollResult> Roll(RollRequest request, params int[] faces)
    {
        ScriptedDice dice = new(faces);
        IReadOnlyList<RollResult> results = dice.Roller.Roll(request);
        dice.AssertAllUsed();
        return results;
    }

    public void AssertAllUsed() => Assert.Empty(_faces);

    private int RollDie(int sides)
    {
        Assert.True(_faces.TryDequeue(out int face), $"No scripted face is left for a d{sides}.");
        Assert.InRange(face, 1, sides);
        return face;
    }
}
