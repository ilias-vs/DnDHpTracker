using System.Windows.Input;
using System.Windows.Threading;
using DnDHpTracker.Mvvm;
using DnDHpTracker.Services;

namespace DnDHpTracker.Models;

/// <summary>
/// State and behaviour of a single player panel: hit points, initiative rolls and board
/// position. Dice rules and layout rules live behind interfaces, so this class only
/// coordinates them (single responsibility).
/// </summary>
public sealed class PlayerPanel : ViewModelBase
{
    private const int DefaultMaxHp = 10;
    private const int HpBarTrackWidth = 248; // card width minus its padding
    private const int SpinTicks = 8;         // number animation frames while "rolling"

    private readonly IRollService _rolls;
    private readonly DispatcherTimer _spinTimer;

    private string _name;
    private int _currentHp = DefaultMaxHp;
    private int _maxHp = DefaultMaxHp;
    private int _deltaAmount = 1;
    private int _initiativeBonus;
    private int? _rawRoll;
    private int? _spinValue;
    private int _spinTicks;
    private double _x;
    private double _y;

    public PlayerPanel(int id, string name, IRollService rolls)
    {
        Id = id;
        _name = name;
        _rolls = rolls ?? throw new ArgumentNullException(nameof(rolls));

        AddHpCommand = new RelayCommand(() => ChangeHp(+1));
        SubtractHpCommand = new RelayCommand(() => ChangeHp(-1));
        RollInitiativeCommand = new RelayCommand(RollInitiative);

        _spinTimer = new DispatcherTimer(DispatcherPriority.Render)
        {
            Interval = TimeSpan.FromMilliseconds(45),
        };
        _spinTimer.Tick += OnSpinTick;
    }

    /// <summary>Raised when the initiative value — and therefore the board order — may have changed.</summary>
    public event EventHandler? InitiativeChanged;

    public int Id { get; }

    public string Name
    {
        get => _name;
        set => SetProperty(ref _name, value);
    }

    public int CurrentHp
    {
        get => _currentHp;
        private set
        {
            if (SetProperty(ref _currentHp, value))
            {
                OnPropertyChanged(nameof(HpPercent));
                OnPropertyChanged(nameof(HpBarWidth));
            }
        }
    }

    public int MaxHp
    {
        get => _maxHp;
        set
        {
            if (SetProperty(ref _maxHp, Math.Max(1, value)))
            {
                OnPropertyChanged(nameof(HpPercent));
                OnPropertyChanged(nameof(HpBarWidth));
            }
        }
    }

    /// <summary>Amount applied by the − / + buttons.</summary>
    public int DeltaAmount
    {
        get => _deltaAmount;
        set => SetProperty(ref _deltaAmount, value);
    }

    /// <summary>Current HP as a 0..1 fraction of maximum, used for the bar and status colour.</summary>
    public double HpPercent => _maxHp > 0 ? (double)_currentHp / _maxHp : 0;

    public double HpBarWidth => Math.Clamp(HpPercent, 0, 1) * HpBarTrackWidth;

    public ICommand AddHpCommand { get; }
    public ICommand SubtractHpCommand { get; }
    public ICommand RollInitiativeCommand { get; }

    /// <summary>Modifier added to the d20 roll. Changing it re-scores an existing roll.</summary>
    public int InitiativeBonus
    {
        get => _initiativeBonus;
        set
        {
            if (SetProperty(ref _initiativeBonus, value))
                RaiseInitiative();
        }
    }

    /// <summary>Initiative = d20 result + modifier. Null until the first roll.</summary>
    public int? Initiative => _rawRoll.HasValue ? _rawRoll.Value + _initiativeBonus : null;

    /// <summary>Value shown in the (initially blank) result field; spins briefly while rolling.</summary>
    public string InitiativeDisplay =>
        _spinValue?.ToString() ?? Initiative?.ToString() ?? string.Empty;

    /// <summary>Small breakdown next to the result, e.g. "17 + 3".</summary>
    public string RollBreakdown => _rawRoll.HasValue
        ? $"{_rawRoll.Value} {(_initiativeBonus < 0 ? "−" : "+")} {Math.Abs(_initiativeBonus)}"
        : string.Empty;

    // Board position (bound to Canvas.Left / Canvas.Top).
    public double X
    {
        get => _x;
        set => SetProperty(ref _x, Math.Max(0, value));
    }

    public double Y
    {
        get => _y;
        set => SetProperty(ref _y, Math.Max(0, value));
    }

    /// <summary>True once the user has dragged the panel; auto-layout then leaves it alone.</summary>
    public bool IsManuallyPlaced { get; set; }

    private void ChangeHp(int sign)
    {
        int amount = Math.Max(1, Math.Abs(_deltaAmount));
        CurrentHp = sign > 0
            ? Math.Min(_currentHp + amount, _maxHp)
            : _currentHp - amount;
    }

    private void RollInitiative()
    {
        _rawRoll = _rolls.RollWithModifier(20, _initiativeBonus).Raw;
        _spinValue = null;
        _spinTicks = 0;
        _spinTimer.Start();
        RaiseInitiative();
    }

    private void OnSpinTick(object? sender, EventArgs e)
    {
        if (++_spinTicks >= SpinTicks)
        {
            _spinTimer.Stop();
            _spinValue = null;
        }
        else
        {
            _spinValue = _rolls.RollWithModifier(20, _initiativeBonus).Total;
        }

        OnPropertyChanged(nameof(InitiativeDisplay));
    }

    private void RaiseInitiative()
    {
        OnPropertyChanged(nameof(Initiative));
        OnPropertyChanged(nameof(InitiativeDisplay));
        OnPropertyChanged(nameof(RollBreakdown));
        InitiativeChanged?.Invoke(this, EventArgs.Empty);
    }
}