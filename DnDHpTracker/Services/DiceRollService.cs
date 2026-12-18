namespace DnDHpTracker.Services;

/// <summary>
/// Default <see cref="IRollService"/> using uniformly random integers.
/// </summary>
public sealed class DiceRollService : IRollService
{
    private readonly Random _random = new();

    public RollOutcome RollWithModifier(int sides, int modifier)
    {
        if (sides <= 0)
            throw new ArgumentOutOfRangeException(nameof(sides), "A die must have at least one side.");

        int raw = _random.Next(1, sides + 1);
        return new RollOutcome(raw, modifier, raw + modifier);
    }
}