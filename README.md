# D&D HP Tracker

A minimal, dark-themed desktop tracker for D&D sessions. Press **+** to create a player
panel, roll initiative (1d20 + modifier), and track hit points. Panels are arranged
automatically by initiative — highest initiative in the top-left corner — and can be
dragged anywhere you like.

## Run

```
dotnet run --project DnDHpTracker
```

(or open `DnDHpTracker.slnx` in Rider and press F5)

## Features

- **Home board** with a **+** button that spawns player panels.
- **HP calculator** per panel: `−` / `+` buttons apply the entered amount, current/max HP
  are editable, a slim bar plus color (green → amber → red) shows health at a glance.
- **Initiative**: enter a modifier, press **Roll d20**; the result field starts blank and
  shows `roll + modifier` with a short spin animation. Changing the modifier re-scores the roll.
- **Automatic layout**: panels flow left-to-right, top-to-bottom in initiative order
  (unrolled panels go last).
- **Drag & drop**: drag any panel to reposition it; it stays where you put it until you
  press **Auto-arrange**, which snaps everything back into initiative order.

## Architecture (KISS + SOLID)

```
DnDHpTracker/
  Models/PlayerPanel.cs        – panel state & behavior (HP, initiative, position)
  ViewModels/MainViewModel.cs  – panel collection, commands, triggers re-layout
  Services/IRollService.cs     – dice abstraction (+ DiceRollService implementation)
  Services/IPanelLayoutService.cs – layout abstraction (+ PanelLayoutService grid implementation)
  Mvvm/                        – tiny ViewModelBase / RelayCommand (no external deps)
  Converters/                  – HP fraction → status color
  Themes/Dark.xaml             – minimal dark theme
```

- **SRP** – dice math, layout rules and coordination each live in one place.
- **OCP** – new dice (d100, advantage) or layouts (columns, circles) are new implementations
  of the existing interfaces, no changes to existing code.
- **DIP** – `MainViewModel` and `PlayerPanel` depend only on `IRollService` /
  `IPanelLayoutService`; dependencies are injected in `App.xaml.cs` (composition root).
- **ISP** – interfaces are small and single-purpose.

## Ideas for later

- Persist panels between sessions (JSON save/load)
- Condition marks / notes per panel
- Different dice (d4…d100, advantage/disadvantage) via new `IRollService` implementations
- Grouping panels by side (players vs. monsters)