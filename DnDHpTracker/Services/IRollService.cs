namespace DnDHpTracker.Services;

/// <summary>
/// Outcome of a dice roll including the applied modifier.
/// </summary>
public readonly record struct RollOutcome(int Raw, int Modifier, int Total);

/// <summary>
/// Abstraction over dice mechanics so roll logic is testable and replaceable
/// (d20 today, d100 / advantage / seeded rolls tomorrow) without touching the UI.
/// </summary>
public interface IRollService
{
    RollOutcome RollWithModifier(int sides, int modifier);
}