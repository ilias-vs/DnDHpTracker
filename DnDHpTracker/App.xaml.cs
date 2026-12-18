using System.Windows;
using DnDHpTracker.Services;
using DnDHpTracker.ViewModels;

namespace DnDHpTracker;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // Manual composition root: dependencies are injected through constructors,
        // so swapping the dice or layout implementation never touches the UI.
        IRollService rolls = new DiceRollService();
        IPanelLayoutService layout = new PanelLayoutService();
        var viewModel = new MainViewModel(rolls, layout);

        var window = new MainWindow { DataContext = viewModel };
        MainWindow = window;
        window.Show();
    }
}