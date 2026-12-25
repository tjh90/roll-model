using RollModel.Core;
using RollModel.Desktop.ViewModels;
using Xunit;

namespace RollModel.Tests.Desktop;

public class RollSessionTests
{
    [Fact]
    public void Rolls_are_listed_newest_first()
    {
        RollSession session = new(new ScriptedDice(4, 17).Roller);

        session.RollCommand.Execute(null);
        session.RollCommand.Execute(null);

        Assert.Equal([(2, 17), (1, 4)], Summarize(session));
        Assert.Equal(session.Results[0], session.Latest);
        Assert.Null(session.Error);
    }

    [Fact]
    public void Roll_again_repeats_a_listed_roll_without_changing_the_form()
    {
        RollSession session = new(new ScriptedDice(4, 5, 17, 6, 1).Roller);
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
    public void Only_the_newest_100_results_are_listed()
    {
        RollSession session = new(new DiceRoller());

        for (int roll = 0; roll < 101; roll++)
        {
            session.RollCommand.Execute(null);
        }

        Assert.Equal(Enumerable.Range(2, 100).Reverse(), session.Results.Select(result => result.Number));
    }

    [Fact]
    public void Clearing_keeps_the_form_and_the_numbering()
    {
        RollSession session = new(new ScriptedDice(1, 2, 3).Roller);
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
        RollSession session = new(dice.Roller);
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
        RollSession session = new(new DiceRoller(_ => throw new InvalidOperationException("No dice.")));

        session.RollCommand.Execute(null);

        Assert.Equal("The roll failed unexpectedly: No dice.", session.Error);
        Assert.Empty(session.Results);
    }

    private static IEnumerable<(int Number, int Total)> Summarize(RollSession session) =>
        session.Results.Select(result => (result.Number, result.Results[0].Total));
}
