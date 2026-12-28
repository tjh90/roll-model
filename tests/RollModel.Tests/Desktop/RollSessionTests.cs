using RollModel.Core;
using RollModel.Desktop.ViewModels;
using Xunit;

namespace RollModel.Tests.Desktop;

public class RollSessionTests
{
    [Fact]
    public void Rolls_are_listed_newest_first()
    {
        RollSession session = new(new ScriptedDice(4, 17).Roller, NoClipboard);

        session.RollCommand.Execute(null);
        session.RollCommand.Execute(null);

        Assert.Equal([(2, 17), (1, 4)], Summarize(session));
        Assert.Equal(session.Results[0], session.Latest);
        Assert.Null(session.Error);
    }

    [Fact]
    public void Roll_again_repeats_a_listed_roll_without_changing_the_form()
    {
        RollSession session = new(new ScriptedDice(4, 5, 17, 6, 1).Roller, NoClipboard);
        session.Form.Count = "2";
        session.Form.Die = "6";
        session.RollCommand.Execute(null);
        session.Form.Count = "1";
        session.Form.Die = "20";
        session.RollCommand.Execute(null);

        session.RollAgainCommand.Execute(session.Results[1]);

        Assert.Equal([(3, 7), (2, 17), (1, 9)], Summarize(session));
        Assert.Equal("2d6", session.Results[0].Description);
        Assert.Equal("1d20", session.Form.Summary);
    }

    [Fact]
    public void Roll_again_still_includes_added_dice_after_a_reset()
    {
        RollSession session = new(new ScriptedDice(5, 1, 6, 2).Roller, NoClipboard);
        IncludeAddedDice(session.Form);
        session.RollCommand.Execute(null);

        session.ResetCommand.Execute(null);
        Assert.False(session.Form.IncludeAdded);
        session.RollAgainCommand.Execute(session.Latest);

        // The added die counts as 3 both times.
        Assert.Equal([(2, 9), (1, 8)], Summarize(session));
        Assert.Equal("1d20, add 1d4, minimum 3, include added dice", session.Results[0].Description);
    }

    [Fact]
    public void Including_added_dice_with_advantage_shows_the_shared_message()
    {
        RollSession session = new(new ScriptedDice().Roller, NoClipboard);
        IncludeAddedDice(session.Form);
        session.Form.Mode = RollMode.Advantage;

        session.RollCommand.Execute(null);

        Assert.Equal(
            "Advantage and disadvantage cannot be used when the reroll or minimum includes added dice. "
                + "Roll the added dice separately.",
            session.Error);
        Assert.Empty(session.Results);
    }

    [Fact]
    public void Only_the_newest_100_results_are_listed()
    {
        RollSession session = new(new DiceRoller(), NoClipboard);

        for (int roll = 0; roll < 101; roll++)
        {
            session.RollCommand.Execute(null);
        }

        Assert.Equal(Enumerable.Range(2, 100).Reverse(), session.Results.Select(result => result.Number));
    }

    [Fact]
    public void Clearing_keeps_the_form_and_the_numbering()
    {
        RollSession session = new(new ScriptedDice(1, 2, 3).Roller, NoClipboard);
        session.Form.Modifier = "5";
        session.RollCommand.Execute(null);
        session.RollCommand.Execute(null);

        session.ClearResultsCommand.Execute(null);
        Assert.Empty(session.Results);
        Assert.Equal("1d20+5", session.Form.Summary);

        session.RollCommand.Execute(null);
        Assert.Equal([(3, 8)], Summarize(session));
    }

    [Theory]
    [InlineData("0", "The number of dice in '0d20' must be from 1 to 100.")]
    [InlineData("", "Number of dice needs a whole number.")]
    public void An_invalid_roll_shows_a_message_until_the_next_good_roll(string count, string message)
    {
        ScriptedDice dice = new(4, 17);
        RollSession session = new(dice.Roller, NoClipboard);
        session.RollCommand.Execute(null);

        session.Form.Count = count;
        session.RollCommand.Execute(null);
        Assert.Equal(message, session.Error);
        Assert.Equal([(1, 4)], Summarize(session));

        session.Form.Count = "1";
        session.RollCommand.Execute(null);
        Assert.Null(session.Error);
        Assert.Equal([(2, 17), (1, 4)], Summarize(session));
        dice.AssertAllUsed();
    }

    [Fact]
    public void An_unexpected_failure_is_reported_without_a_result()
    {
        RollSession session = new(new DiceRoller(_ => throw new InvalidOperationException("No dice.")), NoClipboard);

        session.RollCommand.Execute(null);

        Assert.Equal("The roll failed unexpectedly: No dice.", session.Error);
        Assert.Empty(session.Results);
    }

    [Fact]
    public void Reset_restores_the_form_and_keeps_the_results()
    {
        RollSession session = new(new ScriptedDice(4).Roller, NoClipboard);
        session.RollCommand.Execute(null);
        session.Form.Mode = RollMode.Advantage;
        session.Form.Count = "0";
        session.Form.IsRerolling = true;
        session.Form.HasBonusDice = true;
        session.RollCommand.Execute(null);
        Assert.NotNull(session.Error);

        session.ResetCommand.Execute(null);

        Assert.Equivalent(new RollRequest { Dice = "1d20" }, session.Form.CreateRequest(), strict: true);
        Assert.Null(session.Error);
        Assert.Equal([(1, 4)], Summarize(session));
    }

    [Fact]
    public void Changing_bonus_dice_does_not_change_a_listed_roll()
    {
        RollSession session = new(new ScriptedDice(10, 3, 11, 2).Roller, NoClipboard);
        session.Form.HasBonusDice = true;
        session.RollCommand.Execute(null);

        session.Form.BonusDice[0].Sides = "12";
        session.Form.HasBonusDice = false;
        session.RollAgainCommand.Execute(session.Latest);

        Assert.All(session.Results, result => Assert.Equal("1d20, add 1d4", result.Description));
        Assert.Equal([(2, 13), (1, 13)], Summarize(session));
    }

    /// <summary>Every message of the core that the form can express, apart from those tested above.</summary>
    [Fact]
    public void Messages_from_the_core_are_shown_unchanged()
    {
        AssertRejected("The number of sides in '1d1' must be from 2 to 100.", form => form.Sides = "1");
        AssertRejected("The modifier in '1d20+1001' must be from -1000 to +1000.", form => form.Modifier = "1001");
        AssertRejected("'-1d20' is not a valid roll. Use a form such as 1d20, 2d6+3, or 1d4-1.", form => form.Count = "-1");
        AssertRejected(
            "'1d-4' is not a valid bonus dice group. Use a form such as 1d4, without a modifier.",
            form => RollFormTests.AddRow(form, isSubtracted: false, "1", "-4"));
        AssertRejected(
            "The number of dice in '0d4' must be from 1 to 100.",
            form => RollFormTests.AddRow(form, isSubtracted: true, "0", "4"));
        AssertRejected(
            "Advantage and disadvantage already choose which die to keep, so they cannot be combined with a keep rule.",
            form => (form.Mode, form.IsKeeping) = (RollMode.Advantage, true));
        AssertRejected(
            "Advantage and disadvantage need a single d20. Use 1d20; the second die is rolled automatically.",
            form => (form.Mode, form.Count, form.Sides) = (RollMode.Advantage, "2", "6"));
        AssertRejected(
            "The number of dice to keep must be from 1 to 1, the number of dice rolled.",
            form => (form.IsKeeping, form.KeepCount) = (true, "99999999999"));
        AssertRejected(
            "The reroll value for a d20 must be from 1 to 19.",
            form => (form.IsRerolling, form.RerollValue) = (true, "20"));
        AssertRejected(
            "The reroll limit must be from 1 to 100.",
            form => (form.IsRerolling, form.HasRerollLimit, form.RerollLimit) = (true, true, "101"));
        AssertRejected(
            "Only one die can be rerolled with advantage or disadvantage, so the reroll limit must be 1.",
            form => (form.Mode, form.IsRerolling, form.HasRerollLimit, form.RerollLimit) =
                (RollMode.Disadvantage, true, true, "2"));
        AssertRejected(
            "The minimum for a d20 must be from 1 to 20.",
            form => (form.HasMinimum, form.Minimum) = (true, "-99999999999"));
        AssertRejected(
            "The number of repetitions must be from 1 to 100.",
            form => (form.IsRepeating, form.Times) = (true, "101"));
        AssertRejected(
            "The label must be 1 to 200 characters on one line, without control characters.",
            form => (form.HasLabel, form.Label) = (true, new string('x', 201)));
        AssertRejected(
            "The label must be 1 to 200 characters on one line, without control characters.",
            form => (form.HasLabel, form.Label) = (true, "Two\nlines"));
        AssertRejected(
            "The multiplier must be from 2 to 1000.",
            form => (form.HasMultiplier, form.Multiplier) = (true, "1"));
        AssertRejected(
            "A roll with a modifier cannot be multiplied, because rules differ on whether the modifier is "
                + "multiplied too. Leave out the modifier.",
            form => (form.HasMultiplier, form.Modifier) = (true, "5"));
    }

    /// <summary>Chooses 1d20 and an added 1d4, with a minimum of 3 on both.</summary>
    private static void IncludeAddedDice(RollForm form) =>
        (form.HasBonusDice, form.HasMinimum, form.Minimum, form.IncludeAdded) = (true, true, "3", true);

    private static void AssertRejected(string message, Action<RollForm> change)
    {
        // Rolling any die would fail, because there are no scripted faces.
        RollSession session = new(new ScriptedDice().Roller, NoClipboard);
        change(session.Form);

        session.RollCommand.Execute(null);

        Assert.Equal(message, session.Error);
        Assert.Empty(session.Results);
    }

    private static IEnumerable<(int Number, int Total)> Summarize(RollSession session) =>
        session.Results.Select(result => (result.Number, result.Results[0].Total));

    private static Task NoClipboard(string text) => throw new NotSupportedException();
}
