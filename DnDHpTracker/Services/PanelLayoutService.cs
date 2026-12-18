using DnDHpTracker.Models;

namespace DnDHpTracker.Services;

/// <summary>
/// Grid layout: panels flow left-to-right, top-to-bottom in initiative order,
/// starting in the top-left corner. Panels the user dragged are left where they are.
/// </summary>
public sealed class PanelLayoutService : IPanelLayoutService
{
    public const double PanelWidth = 280;
    public const double PanelHeight = 268;
    public const double Gap = 16;
    public const double Margin = 16;

    public double Arrange(IReadOnlyList<PlayerPanel> panels, double viewportWidth)
    {
        if (panels.Count == 0)
            return 0;

        int columns = Math.Max(1, (int)((viewportWidth - Margin * 2 + Gap) / (PanelWidth + Gap)));

        var ordered = panels
            .OrderByDescending(p => p.Initiative ?? int.MinValue)
            .ThenBy(p => p.Id);

        int slot = 0;
        foreach (var panel in ordered)
        {
            int index = slot++;
            if (panel.IsManuallyPlaced)
                continue; // keep the user's chosen spot, but still consume its slot

            panel.X = Margin + index % columns * (PanelWidth + Gap);
            panel.Y = Margin + index / columns * (PanelHeight + Gap);
        }

        int rows = (panels.Count + columns - 1) / columns;
        return Margin * 2 + rows * PanelHeight + (rows - 1) * Gap;
    }
}