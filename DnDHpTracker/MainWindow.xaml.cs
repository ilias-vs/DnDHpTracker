using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using DnDHpTracker.Models;
using DnDHpTracker.ViewModels;

namespace DnDHpTracker;

public partial class MainWindow : Window
{
    private const double DragThreshold = 3; // pixels before a press counts as a drag

    private FrameworkElement? _dragCard;
    private PlayerPanel? _dragPanel;
    private Point _dragStartPointer;
    private Point _dragStartPanel;
    private bool _dragMoved;

    public MainWindow()
    {
        InitializeComponent();
    }

    private void BoardScroller_SizeChanged(object sender, SizeChangedEventArgs e)
    {
        if (DataContext is MainViewModel viewModel)
            viewModel.ViewportWidth = e.NewSize.Width;
    }

    private void PanelCard_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (sender is not FrameworkElement card || card.DataContext is not PlayerPanel panel)
            return;

        // Let text boxes and buttons handle the click instead of starting a drag.
        if (IsFromInteractiveControl(e.OriginalSource as DependencyObject))
            return;

        _dragCard = card;
        _dragPanel = panel;
        _dragStartPointer = e.GetPosition(BoardCanvas);
        _dragStartPanel = new Point(panel.X, panel.Y);
        _dragMoved = false;

        card.CaptureMouse();
        card.MouseMove += PanelCard_MouseMove;
        card.MouseLeftButtonUp += PanelCard_MouseUp;
    }

    private void PanelCard_MouseMove(object sender, MouseEventArgs e)
    {
        if (_dragCard is null || _dragPanel is null)
            return;

        Vector delta = e.GetPosition(BoardCanvas) - _dragStartPointer;
        if (!_dragMoved && Math.Abs(delta.X) < DragThreshold && Math.Abs(delta.Y) < DragThreshold)
            return;

        _dragMoved = true;
        _dragPanel.IsManuallyPlaced = true; // auto-layout leaves manually placed panels alone
        _dragPanel.X = _dragStartPanel.X + delta.X;
        _dragPanel.Y = _dragStartPanel.Y + delta.Y;
    }

    private void PanelCard_MouseUp(object sender, MouseButtonEventArgs e)
    {
        if (_dragCard is null)
            return;

        _dragCard.ReleaseMouseCapture();
        _dragCard.MouseMove -= PanelCard_MouseMove;
        _dragCard.MouseLeftButtonUp -= PanelCard_MouseUp;
        _dragCard = null;
        _dragPanel = null;
    }

    private static bool IsFromInteractiveControl(DependencyObject? source)
    {
        while (source is not null)
        {
            if (source is TextBox or ButtonBase)
                return true;
            source = VisualTreeHelper.GetParent(source);
        }

        return false;
    }
}