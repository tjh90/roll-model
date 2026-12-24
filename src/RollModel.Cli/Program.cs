using System.Text;
using RollModel.Cli;
using RollModel.Core;

// Without this, Windows corrupts accented characters when output is captured.
Console.OutputEncoding = Encoding.UTF8;

return CliApp.Run(args, new DiceRoller(), Console.Out, Console.Error);
