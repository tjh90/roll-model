using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using RollModel.Core;
using RollModel.Desktop.ViewModels;
using RollModel.Desktop.Views;

namespace RollModel.Desktop;

internal sealed partial class App : Application
{
    public override void Initialize() => AvaloniaXamlLoader.Load(this);

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new MainWindow { DataContext = new RollSession(new DiceRoller()) };
        }

        base.OnFrameworkInitializationCompleted();
    }
}
