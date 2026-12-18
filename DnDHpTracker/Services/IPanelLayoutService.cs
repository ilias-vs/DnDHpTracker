using DnDHpTracker.Models;

namespace DnDHpTracker.Services;

/// <summary>
/// Positions player panels on the board. Keeping layout rules (initiative order, grid
/// wrapping, manual placement) behind an interface makes them reusable and testable,
/// and lets alternative strategies (columns, circles, ...) be swapped in later.
/// </summary>
public interface IPanelLayoutService
{
    /// <summary>
    /// Assigns X/Y positions to every panel that has not been manually placed, ordered by
    /// initiative (highest first, unrolled panels last). Returns the canvas height required
    /// to contain all rows.
    /// </summary>
    double Arrange(IReadOnlyList<PlayerPanel> panels, double viewportWidth);
}