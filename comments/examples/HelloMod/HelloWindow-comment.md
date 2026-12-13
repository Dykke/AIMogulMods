# HelloWindow.cs comments
Source: examples/HelloMod/HelloWindow.cs

## L39 `_window = new ModWindow("hellomod", "Hello Mod", Build, Refresh);`
The kit's window opens through the game's `TycoonUI.Modal` and closes only through the game's own close, so the game keeps its open modal, its live updates and the paused speed in step (a window removed by hand once froze the game). `Build` runs when the window opens; `Refresh` runs once a second while it is shown, and only updates the labels and the table in place, so a number box the player is typing in is never rebuilt under them.

## L48 `ui.Text(body, "Facts about this game", "h3");`
Every look here comes from the game's own helpers and style classes (`h3`, `row`, `small muted`, `warn`), so the window follows the game's theme and the player's colour choice. A mod never sets a colour or a font of its own.

## L54 `ModFields.Option(row, "Greeting", Greetings, Array.IndexOf(Greetings, _greeting), at => _greeting = Greetings[at]);`
These fields hold the values of one action (what to send, how much), not settings. A setting the player keeps is declared in `ModInfo` and edited in the Mod Manager, never in the mod's own window.

## L55 `ModFields.NumberBox(row, "Fee", FeeRule, _fee, value => _fee = value);`
A typed box, never a slider. The rule clamps what is typed to 0 to 1000 and rounds it to a whole number, and the box shows the corrected value, so the handler only ever sees a value that is allowed.

## L68 `_table = new ModTable(ui, ModScroll.Add(body, 160), DayColumns);`
A long table goes in a scroll list, 160 pixels at most, so it never pushes the buttons off the window. The table sits in a plain element and never in the game's `.column` class, which squeezes rows.

## L80 `private void Send()`
Runs from a button click on the UI thread. The window only asks (`SayHello` queues through `GameActions`); the game changes on the simulation thread on the next game day.

## L87 `private void FillTable()`
Rebuilt once a second. The newest day is first. A row click shows how a clickable row reads; the rows copy the day into a local, because the click runs later.
