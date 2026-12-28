using System.Collections.ObjectModel;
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

    private const int MaxBonusDice = 10;

    public RollForm()
    {
        BonusDice.CollectionChanged += (_, _) => OnBonusDiceChanged();
    }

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

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Summary))]
    public partial RollMode Mode { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsKeeping), nameof(Summary))]
    public partial KeepRule KeepRule { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Summary))]
    public partial string? KeepCount { get; set; } = "1";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanIncludeAdded), nameof(Summary))]
    public partial bool IsRerolling { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Summary))]
    public partial string? RerollValue { get; set; } = "1";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Summary))]
    public partial bool HasRerollLimit { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Summary))]
    public partial string? RerollLimit { get; set; } = "1";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanIncludeAdded), nameof(Summary))]
    public partial bool HasMinimum { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Summary))]
    public partial string? Minimum { get; set; } = "2";

    /// <summary>Whether reroll and minimum cover added dice. Has an effect only while it can be chosen.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Summary))]
    public partial bool IncludeAdded { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Summary))]
    public partial bool HasMultiplier { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Summary))]
    public partial string? Multiplier { get; set; } = "10";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Summary))]
    public partial bool IsRepeating { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Summary))]
    public partial string? Times { get; set; } = "6";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Summary))]
    public partial bool HasLabel { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Summary))]
    public partial string? Label { get; set; }

    public ObservableCollection<BonusDiceForm> BonusDice { get; } = [];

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

    public bool IsKeeping
    {
        get => KeepRule != KeepRule.All;
        set
        {
            if (value != IsKeeping)
            {
                KeepRule = value ? KeepRule.Highest : KeepRule.All;
            }
        }
    }

    public bool HasBonusDice
    {
        get => BonusDice.Count > 0;
        set
        {
            if (value && !HasBonusDice)
            {
                AddBonusDice();
            }
            else if (!value)
            {
                BonusDice.Clear();
            }
        }
    }

    /// <summary>Whether there are added dice, and a reroll or minimum that could cover them.</summary>
    public bool CanIncludeAdded => (IsRerolling || HasMinimum) && BonusDice.Any(row => !row.IsSubtracted);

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
            Dice = FormatDice(count, sides) + suffix,
            Mode = Mode,
            Added = new AddedDice(ReadBonusDice(isSubtracted: false), CanIncludeAdded && IncludeAdded),
            Subtract = ReadBonusDice(isSubtracted: true),
            Keep = KeepRule switch
            {
                KeepRule.Highest => new Keep(KeepWhich.Highest, ReadInt(KeepCount, "Dice to keep")),
                KeepRule.Lowest => new Keep(KeepWhich.Lowest, ReadInt(KeepCount, "Dice to keep")),
                _ => null,
            },
            Reroll = IsRerolling
                ? new Reroll(
                    ReadInt(RerollValue, "Reroll this value or lower"),
                    HasRerollLimit ? ReadInt(RerollLimit, "Most dice to reroll") : null)
                : null,
            Minimum = HasMinimum ? ReadInt(Minimum, "Count lower dice as") : null,
            Multiplier = HasMultiplier ? ReadInt(Multiplier, "Multiply by") : null,
            Times = IsRepeating ? ReadInt(Times, "Times to roll") : 1,
            Label = HasLabel && !string.IsNullOrEmpty(Label) ? Label : null,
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

    [RelayCommand(CanExecute = nameof(CanAddBonusDice))]
    private void AddBonusDice()
    {
        BonusDiceForm row = new();
        row.PropertyChanged += (_, _) =>
        {
            OnPropertyChanged(nameof(CanIncludeAdded));
            OnPropertyChanged(nameof(Summary));
        };
        BonusDice.Add(row);
    }

    private bool CanAddBonusDice() => BonusDice.Count < MaxBonusDice;

    private void OnBonusDiceChanged()
    {
        for (int index = 0; index < BonusDice.Count; index++)
        {
            BonusDice[index].Number = index + 1;
        }

        AddBonusDiceCommand.NotifyCanExecuteChanged();
        OnPropertyChanged(nameof(HasBonusDice));
        OnPropertyChanged(nameof(CanIncludeAdded));
        OnPropertyChanged(nameof(Summary));
    }

    private string[] ReadBonusDice(bool isSubtracted) =>
        [.. BonusDice
            .Where(row => row.IsSubtracted == isSubtracted)
            .Select(row => FormatDice(Read(row.Count, row.CountName), Read(row.Sides, row.SidesName)))];

    private static string FormatDice(BigInteger count, BigInteger sides) =>
        string.Create(CultureInfo.InvariantCulture, $"{count}d{sides}");

    /// <summary>Changes a number by a step. Leaves anything else alone, for the user to correct.</summary>
    private static string? Step(string? text, int step) =>
        WholeNumber.Parse(text) is { } number
            ? (number + step).ToString(CultureInfo.InvariantCulture)
            : text;

    /// <summary>Numbers too large to store become the nearest that can be, so the core rejects them.</summary>
    private static int ReadInt(string? text, string name) =>
        (int)BigInteger.Clamp(Read(text, name), int.MinValue, int.MaxValue);

    private static BigInteger Read(string? text, string name) =>
        WholeNumber.Parse(text) ?? throw new InvalidRollException($"{name} needs a whole number.");
}
