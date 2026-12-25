using RollModel.Core;

namespace RollModel.Desktop.ViewModels;

/// <summary>Describes a roll in the same words wherever it appears.</summary>
internal static class RollDescription
{
    public static string Describe(RollRequest request) => request.Dice;
}
