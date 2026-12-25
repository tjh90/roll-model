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
}
