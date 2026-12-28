using RollModel.Core;
using RollModel.Desktop.ViewModels;
using Xunit;

namespace RollModel.Tests.Desktop;

public class RollFormTests
{
    [Fact]
    public void A_new_form_rolls_one_d20()
    {
        RollForm form = new();

        Assert.Equivalent(new RollRequest { Dice = "1d20" }, form.CreateRequest(), strict: true);
        Assert.Equal("1d20", form.Summary);
        Assert.Equal("20", form.Die);
    }

    [Theory]
    [InlineData("2", "6", "3", "2d6+3")]
    [InlineData("1", "4", "-1", "1d4-1")]
    [InlineData("1", "20", "+5", "1d20+5")]
    [InlineData("8", "6", "-0", "8d6")]
    [InlineData(" 08 ", " 6", "0 ", "8d6")]
    [InlineData("0", "1", "1001", "0d1+1001")]
    [InlineData("99999999999999999999", "20", "0", "99999999999999999999d20")]
    public void Numbers_become_notation(string count, string sides, string modifier, string expected)
    {
        RollForm form = new() { Count = count, Sides = sides, Modifier = modifier };

        Assert.Equal(expected, form.CreateRequest().Dice);
        Assert.Equal(expected, form.Summary);
    }

    [Theory]
    [InlineData("", "20", "0", "Number of dice needs a whole number.")]
    [InlineData(null, "20", "0", "Number of dice needs a whole number.")]
    [InlineData("1.5", "20", "0", "Number of dice needs a whole number.")]
    [InlineData("1,000", "20", "0", "Number of dice needs a whole number.")]
    [InlineData("1", "six", "0", "Sides needs a whole number.")]
    [InlineData("1", "20", "+", "Modifier needs a whole number.")]
    [InlineData("", "", "", "Number of dice needs a whole number.")]
    public void The_first_field_without_a_whole_number_is_named(
        string? count, string? sides, string? modifier, string message)
    {
        RollForm form = new() { Count = count, Sides = sides, Modifier = modifier };

        Assert.Equal(message, Assert.Throws<InvalidRollException>(form.CreateRequest).Message);
        Assert.Equal(message, form.Summary);
    }

    [Fact]
    public void Other_keeps_the_sides_until_they_are_changed()
    {
        RollForm form = new() { Die = "8" };
        form.Die = RollForm.OtherDie;
        Assert.Equal("8", form.Sides);

        // Typing a standard number does not hide the field being typed in.
        form.Sides = "6";
        Assert.Equal(RollForm.OtherDie, form.Die);

        form.Die = "12";
        Assert.Equal("12", form.Sides);
        Assert.False(form.IsOtherDie);
    }

    [Fact]
    public void Buttons_change_numbers_by_one()
    {
        RollForm form = new();

        form.IncreaseCountCommand.Execute(null);
        form.IncreaseModifierCommand.Execute(null);
        Assert.Equal("2d20+1", form.Summary);

        form.DecreaseModifierCommand.Execute(null);
        form.DecreaseModifierCommand.Execute(null);
        form.DecreaseCountCommand.Execute(null);
        form.DecreaseCountCommand.Execute(null);
        Assert.Equal("1d20-1", form.Summary);
    }

    [Fact]
    public void Buttons_leave_text_that_is_not_a_number()
    {
        RollForm form = new() { Count = "two" };

        form.IncreaseCountCommand.Execute(null);
        form.DecreaseCountCommand.Execute(null);

        Assert.Equal("two", form.Count);
    }

    [Fact]
    public void Every_rule_in_use_is_requested_and_described()
    {
        RollForm form = new()
        {
            Count = "8",
            Sides = "6",
            KeepRule = KeepRule.Lowest,
            KeepCount = "5",
            IsRerolling = true,
            RerollValue = "2",
            HasRerollLimit = true,
            RerollLimit = "3",
            HasMinimum = true,
            Minimum = "3",
            HasMultiplier = true,
            Multiplier = "5",
            IsRepeating = true,
            Times = "4",
            HasLabel = true,
            Label = "Goblin attack",
        };
        AddRow(form, isSubtracted: true, "1", "4");
        AddRow(form, isSubtracted: false, "2", "8");

        Assert.Equivalent(
            new RollRequest
            {
                Dice = "8d6",
                Keep = new Keep(KeepWhich.Lowest, 5),
                Reroll = new Reroll(2, 3),
                Minimum = 3,
                Added = new AddedDice(["2d8"]),
                Subtract = ["1d4"],
                Multiplier = 5,
                Times = 4,
                Label = "Goblin attack",
            },
            form.CreateRequest(),
            strict: true);
        Assert.Equal(
            "8d6, add 2d8, subtract 1d4, keep lowest 5, reroll 2 or lower on at most 3 dice, minimum 3, "
                + "multiply by 5, 4 times",
            form.Summary);
    }

    [Theory]
    [InlineData(RollMode.Advantage, "1d20, advantage")]
    [InlineData(RollMode.Disadvantage, "1d20, disadvantage")]
    public void Advantage_and_disadvantage_are_requested_and_described(RollMode mode, string summary)
    {
        RollForm form = new() { Mode = mode };

        Assert.Equal(mode, form.CreateRequest().Mode);
        Assert.Equal(summary, form.Summary);
    }

    [Theory]
    [InlineData("1", null, "1d20, reroll 1")]
    [InlineData("2", null, "1d20, reroll 2 or lower")]
    [InlineData("1", "1", "1d20, reroll 1 on at most 1 die")]
    public void Rerolls_are_described(string value, string? limit, string summary)
    {
        RollForm form = new()
        {
            IsRerolling = true,
            RerollValue = value,
            HasRerollLimit = limit is not null,
            RerollLimit = limit,
        };

        Assert.Equal(summary, form.Summary);
    }

    [Fact]
    public void Including_added_dice_is_requested_and_described()
    {
        RollForm form = new() { HasMinimum = true, Minimum = "3", IsRepeating = true, IncludeAdded = true };
        AddRow(form, isSubtracted: false, "1", "8");

        Assert.True(form.CreateRequest().Added.IncludeAdded);
        Assert.Equal("1d20, add 1d8, minimum 3, include added dice, 6 times", form.Summary);
    }

    [Fact]
    public void Added_dice_can_be_included_only_when_a_rule_could_cover_them()
    {
        RollForm form = new() { IncludeAdded = true };
        int announced = 0;
        form.PropertyChanged += (_, change) =>
            announced += change.PropertyName == nameof(RollForm.CanIncludeAdded) ? 1 : 0;

        AssertIncluded(false, () => form.HasBonusDice = true);
        AssertIncluded(true, () => form.HasMinimum = true);
        AssertIncluded(true, () => form.IsRerolling = true);
        AssertIncluded(true, () => form.HasMinimum = false);
        AssertIncluded(false, () => form.IsRerolling = false);
        AssertIncluded(true, () => form.IsRerolling = true);
        AssertIncluded(false, () => form.BonusDice[0].IsSubtracted = true);
        AssertIncluded(true, () => AddRow(form, isSubtracted: false, "1", "6"));
        AssertIncluded(false, () => form.BonusDice.RemoveAt(1));

        // The choice itself is kept, for when it can apply again.
        Assert.True(form.IncludeAdded);

        void AssertIncluded(bool expected, Action change)
        {
            announced = 0;
            change();
            Assert.NotEqual(0, announced);
            Assert.Equal(expected, form.CanIncludeAdded);
            Assert.Equal(expected, form.CreateRequest().Added.IncludeAdded);
        }
    }

    [Fact]
    public void Rules_that_are_turned_off_are_left_out_even_if_their_fields_are_not_valid()
    {
        RollForm form = new() { KeepCount = "", RerollValue = "", HasRerollLimit = true, RerollLimit = "", Minimum = "", Multiplier = "", Times = "", Label = "x" };

        Assert.Equivalent(new RollRequest { Dice = "1d20" }, form.CreateRequest(), strict: true);
    }

    [Fact]
    public void Turning_a_rule_on_starts_it_with_a_usable_choice()
    {
        RollForm form = new() { HasBonusDice = true, IsKeeping = true, IsRerolling = true, HasMinimum = true };
        Assert.Equal("1d20, add 1d4, keep highest 1, reroll 1, minimum 2", form.Summary);

        // Turning on a rule that is already on changes nothing.
        form.KeepRule = KeepRule.Lowest;
        form.IsKeeping = true;
        form.HasBonusDice = true;
        Assert.Equal(KeepRule.Lowest, form.KeepRule);
        Assert.Single(form.BonusDice);

        form.IsKeeping = false;
        form.HasBonusDice = false;
        Assert.Equal("1d20, reroll 1, minimum 2", form.Summary);
    }

    [Fact]
    public void At_most_ten_rows_of_bonus_dice_can_be_added()
    {
        RollForm form = new();
        for (int row = 0; row < 10; row++)
        {
            Assert.True(form.AddBonusDiceCommand.CanExecute(null));
            form.AddBonusDiceCommand.Execute(null);
        }

        Assert.False(form.AddBonusDiceCommand.CanExecute(null));
        Assert.Equal(10, form.CreateRequest().Added.Add.Count);

        form.BonusDice.RemoveAt(3);
        Assert.True(form.AddBonusDiceCommand.CanExecute(null));
        Assert.Equal(Enumerable.Range(1, 9), form.BonusDice.Select(row => row.Number));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void An_empty_label_is_the_same_as_none(string? label)
    {
        RollForm form = new() { HasLabel = true, Label = label };

        Assert.Null(form.CreateRequest().Label);
    }

    [Fact]
    public void Each_rules_empty_field_is_named()
    {
        AssertMessage("Dice to keep needs a whole number.", form =>
        {
            form.IsKeeping = true;
            form.KeepCount = "";
        });
        AssertMessage("Reroll this value or lower needs a whole number.", form =>
        {
            form.IsRerolling = true;
            form.RerollValue = "x";
        });
        AssertMessage("Most dice to reroll needs a whole number.", form =>
        {
            form.IsRerolling = form.HasRerollLimit = true;
            form.RerollLimit = "";
        });
        AssertMessage("Count lower dice as needs a whole number.", form =>
        {
            form.HasMinimum = true;
            form.Minimum = "";
        });
        AssertMessage("Multiply by needs a whole number.", form =>
        {
            form.HasMultiplier = true;
            form.Multiplier = "1.5";
        });
        AssertMessage("Times to roll needs a whole number.", form =>
        {
            form.IsRepeating = true;
            form.Times = "";
        });
        AssertMessage("Bonus dice 2, number of dice needs a whole number.", form =>
        {
            AddRow(form, isSubtracted: false, "1", "4");
            AddRow(form, isSubtracted: true, "", "4");
        });
        AssertMessage("Bonus dice 1, sides needs a whole number.", form =>
            AddRow(form, isSubtracted: false, "1", ""));
    }

    internal static void AddRow(RollForm form, bool isSubtracted, string count, string sides)
    {
        form.AddBonusDiceCommand.Execute(null);
        BonusDiceForm row = form.BonusDice[^1];
        row.IsSubtracted = isSubtracted;
        row.Count = count;
        row.Sides = sides;
    }

    private static void AssertMessage(string message, Action<RollForm> change)
    {
        RollForm form = new();
        change(form);
        Assert.Equal(message, form.Summary);
        Assert.Equal(message, Assert.Throws<InvalidRollException>(form.CreateRequest).Message);
    }
}
