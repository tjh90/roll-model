using System.Text.Json;
using Xunit;

namespace RollModel.Tests.Cli;

/// <summary>
/// Compares exact JSON, so that the format in contracts/cli.md cannot change by accident.
/// </summary>
public class JsonOutputTests
{
    private const string PlainD6 =
        """
        {"sides":6,"original":4,"face":4,"final":4,"rerolled":false,"raised":false,"dropped":false}
        """;

    [Fact]
    public void One_roll_is_an_array_of_one_object() => AssertPrints(
        """[{"label":null,"total":16,"modifier":2,"multiplier":1,"natural":null,"main":["""
            + """{"sides":20,"original":1,"face":14,"final":14"""
            + ""","rerolled":true,"raised":false,"dropped":false}"""
            + """],"added":[],"subtracted":[]}]""",
        [1, 14],
        "1d20+2", "--reroll", "1");

    [Fact]
    public void Every_field_is_filled_in() => AssertPrints(
        """[{"label":"Goblin attack","total":10,"modifier":-1,"multiplier":1,"natural":1,"main":["""
            + """{"sides":20,"original":1,"face":1,"final":10"""
            + ""","rerolled":true,"raised":true,"dropped":false},"""
            + """{"sides":20,"original":15,"face":15,"final":15"""
            + ""","rerolled":false,"raised":false,"dropped":true}"""
            + """],"added":["""
            + """{"sides":4,"original":3,"face":3,"final":3"""
            + ""","rerolled":false,"raised":false,"dropped":false}"""
            + """],"subtracted":["""
            + """{"sides":6,"original":2,"face":2,"final":2"""
            + ""","rerolled":false,"raised":false,"dropped":false}"""
            + """]}]""",
        [1, 15, 1, 3, 2],
        "1d20-1", "--disadvantage", "--reroll", "1", "--min", "10",
        "--add", "1d4", "--subtract", "1d6", "--label", "Goblin attack");

    [Fact]
    public void Added_dice_show_their_changes() => AssertPrints(
        """[{"label":null,"total":7,"modifier":0,"multiplier":1,"natural":null,"main":["""
            + PlainD6
            + """],"added":["""
            + """{"sides":8,"original":1,"face":2,"final":3"""
            + ""","rerolled":true,"raised":true,"dropped":false}"""
            + """],"subtracted":[]}]""",
        [4, 1, 2],
        "1d6", "--add", "1d8", "--reroll", "1", "--min", "3", "--include-added");

    [Fact]
    public void Repeated_rolls_have_the_same_structure()
    {
        string result =
            """{"label":"Orc","total":4,"modifier":0,"multiplier":1,"natural":null,"main":["""
            + PlainD6
            + """],"added":[],"subtracted":[]}""";

        AssertPrints(
            $"[{result},{result}]", [4, 4], "1d6", "--times", "2", "--label", "Orc");
    }

    [Fact]
    public void A_natural_20_is_the_number_20()
    {
        CliRun run = CliRun.WithFaces([20], "1d20", "--json");

        using JsonDocument json = JsonDocument.Parse(run.Output);
        Assert.Equal(20, json.RootElement[0].GetProperty("natural").GetInt32());
    }

    [Theory]
    [InlineData("Épée de Zoë 🗡")]
    [InlineData("it's \"quoted\" \\ <b>")]
    public void Labels_parse_back_unchanged(string label)
    {
        CliRun run = CliRun.WithFaces([4], "1d6", "--json", "--label", label);

        using JsonDocument json = JsonDocument.Parse(run.Output);
        Assert.Equal(label, json.RootElement[0].GetProperty("label").GetString());
    }

    [Theory]
    [InlineData("The number of dice in '0d6' must be from 1 to 100.", "0d6", "--json")]
    [InlineData("--json can be given only once.", "1d6", "--json", "--json")]
    [InlineData("Unrecognized command or argument 'false'.", "1d6", "--json", "false")]
    public void Errors_are_plain_text(string message, params string[] args) =>
        Assert.Equal(new CliRun(2, "", message + "\n"), CliRun.WithFaces([], args));

    private static void AssertPrints(string expected, int[] faces, params string[] args) =>
        Assert.Equal(
            new CliRun(0, expected + "\n", ""), CliRun.WithFaces(faces, [.. args, "--json"]));
}
