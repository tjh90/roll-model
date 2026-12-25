using System.Globalization;
using System.Numerics;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RollModel.Core;

namespace RollModel.Desktop.ViewModels;

/// <summary>What the user has chosen. Numbers are kept as typed, so that nothing is silently replaced.</summary>
internal sealed partial class RollForm : ObservableObject
{
    /// <summary>The choice of die that lets the user type the number of sides.</summary>
    public const string OtherDie = "Other";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Summary))]
    public partial string? Count { get; set; } = "1";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Die), nameof(Summary))]
    public partial string? Sides { get; set; } = "20";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Die))]
    public partial bool IsOtherDie { get; private set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Summary))]
    public partial string? Modifier { get; set; } = "0";

    /// <summary>The chosen standard die's sides, or <see cref="OtherDie"/>.</summary>
    public string? Die
    {
        get => IsOtherDie ? OtherDie : Sides;
        set
        {
            IsOtherDie = value == OtherDie;
            if (!IsOtherDie)
            {
                Sides = value;
            }
        }
    }

    /// <summary>The roll in words, or what is stopping it.</summary>
    public string Summary
    {
        get
        {
            try
            {
                return RollDescription.Describe(CreateRequest());
            }
            catch (InvalidRollException exception)
            {
                return exception.Message;
            }
        }
    }

    /// <summary>Builds the request. The core checks everything except that numbers are filled in.</summary>
    /// <exception cref="InvalidRollException">A field does not hold a whole number.</exception>
    public RollRequest CreateRequest()
    {
        BigInteger count = Read(Count, "Number of dice");
        BigInteger sides = Read(Sides, "Sides");
        BigInteger modifier = Read(Modifier, "Modifier");
        string sign = modifier.Sign > 0 ? "+" : "";
        string suffix = modifier.IsZero ? "" : string.Create(CultureInfo.InvariantCulture, $"{sign}{modifier}");

        return new RollRequest
        {
            Dice = string.Create(CultureInfo.InvariantCulture, $"{count}d{sides}{suffix}"),
        };
    }

    [RelayCommand]
    private void IncreaseCount() => Count = Step(Count, 1);

    // Going below 1 would only ever lead to an error.
    [RelayCommand]
    private void DecreaseCount() =>
        Count = WholeNumber.Parse(Count) is { } count && count <= 1 ? "1" : Step(Count, -1);

    [RelayCommand]
    private void IncreaseModifier() => Modifier = Step(Modifier, 1);

    [RelayCommand]
    private void DecreaseModifier() => Modifier = Step(Modifier, -1);

    /// <summary>Changes a number by a step. Leaves anything else alone, for the user to correct.</summary>
    private static string? Step(string? text, int step) =>
        WholeNumber.Parse(text) is { } number
            ? (number + step).ToString(CultureInfo.InvariantCulture)
            : text;

    private static BigInteger Read(string? text, string name) =>
        WholeNumber.Parse(text) ?? throw new InvalidRollException($"{name} needs a whole number.");
}
