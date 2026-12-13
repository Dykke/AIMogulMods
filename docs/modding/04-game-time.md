# 4. Game time, changes and money

## Two copies of the game

The game simulates on its own thread. What the UI shows (`ManagerHost.View.S`) is a **copy** of the simulation. Read from it freely, never write to it: a change made there is free of the game's rules and can be lost or half applied.

To change the game, run your code on the simulation thread. There are two ways.

## Run code each day or month

```csharp
protected override void OnEnabled()
{
    GameClock.OnDaily("yourname_mymod", (sim, date) => { });
    GameClock.OnMonthly("yourname_mymod", (sim, date) => { });
}
```

The handler runs on the simulation thread, so it may change `sim`. It runs only while your mod is on, at most once per game date. One handler per mod and kind: registering again replaces it. An exception is logged once and does not stop other mods.

Data that both a handler and your window touch needs a `lock`: they are on different threads.

## Change the game from a button

```csharp
var isQueued = GameActions.Enqueue("yourname_mymod", sim =>
{
    ModLedger.Post(sim, sim.Player, -10, "yourname_mymod_fee", isOperating: false);
});
```

The action is applied on the simulation thread, at the latest on the next game day. While the game is paused nothing happens, so tell the player "applies on the next game day". Actions are dropped when another game is loaded or your mod is switched off. At most 500 may wait; `Enqueue` returns false after that.

## Money

`ModLedger.Post(sim, company, amount, category, isOperating)` moves the cash and writes a line in the company's ledger. A negative amount is a cost. The category is the key of the line, so prefix it with your mod id. `isOperating` says whether it counts as operating money. Change money this way and not by writing `company.cash`, or the player cannot see where it went.

A mod that acts by itself should not act while the game is paused. Use the clock and the queue and this takes care of itself.
