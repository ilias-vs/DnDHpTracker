using System.Collections.ObjectModel;
using System.Windows.Input;
using DnDHpTracker.Mvvm;
using DnDHpTracker.Models;
using DnDHpTracker.Services;

namespace DnDHpTracker.ViewModels;

/// <summary>
/// Coordinates the panel collection, the toolbar commands and board (re)layout.
/// All heavy lifting is delegated to <see cref="IRollService"/> and <see cref="IPanelLayoutService"/>.
/// </summary>
public sealed class MainViewModel : ViewModelBase
{
    private readonly IRollService _rolls;
    private readonly IPanelLayoutService _layout;
    private int _nextId = 1;
    private double _viewportWidth = 1280;
    private double _requiredCanvasHeight;

    public MainViewModel(IRollService rolls, IPanelLayoutService layout)
    {
        _rolls = rolls ?? throw new ArgumentNullException(nameof(rolls));
        _layout = layout ?? throw new ArgumentNullException(nameof(layout));

        AddPanelCommand = new RelayCommand(AddPanel);
        RemovePanelCommand = new RelayCommand(RemovePanel);
        RearrangeCommand = new RelayCommand(Rearrange);
    }

    public ObservableCollection<PlayerPanel> Panels { get; } = new();

    public ICommand AddPanelCommand { get; }
    public ICommand RemovePanelCommand { get; }
    public ICommand RearrangeCommand { get; }

    public bool HasPanels => Panels.Count > 0;

    /// <summary>Board width in device-independent pixels; reported by the view on resize.</summary>
    public double ViewportWidth
    {
        get => _viewportWidth;
        set
        {
            if (SetProperty(ref _viewportWidth, value))
                Arrange();
        }
    }

    /// <summary>Height the canvas needs to fit every panel row (bound to Canvas.MinHeight).</summary>
    public double RequiredCanvasHeight => _requiredCanvasHeight;

    private void AddPanel()
    {
        var panel = new PlayerPanel(_nextId, $"Player {_nextId}", _rolls);
        _nextId++;
        panel.InitiativeChanged += (_, _) => Arrange();
        Panels.Add(panel);
        OnPropertyChanged(nameof(HasPanels));
        Arrange();
    }

    private void RemovePanel(object? parameter)
    {
        if (parameter is not PlayerPanel panel)
            return;

        if (Panels.Remove(panel))
        {
            OnPropertyChanged(nameof(HasPanels));
            Arrange();
        }
    }

    private void Rearrange()
    {
        foreach (var panel in Panels)
            panel.IsManuallyPlaced = false;

        Arrange();
    }

    private void Arrange()
    {
        _requiredCanvasHeight = _layout.Arrange(Panels, _viewportWidth);
        OnPropertyChanged(nameof(RequiredCanvasHeight));
    }
}