using System;
using AIMogulMods.ModManager;
using AIMogulMods.ModManager.Core;
using AIMogulMods.ModManager.Kit;
using AIMogulMods.ModManager.Ui;
using AITycoon.Runtime;
using UnityEngine.UIElements;

namespace AIMogulMods.HelloMod;

internal sealed class HelloWindow
{
    private static readonly string[] Greetings = { "Hello", "Howdy", "Hi" };

    private static readonly NumberRule FeeRule = new(0, 1000, 1);

    private static readonly ModColumn[] DayColumns =
    {
        new("Date", 2),
        new("Day in this game", 1.5f, true),
        new("Hellos so far", 1.5f, true),
    };

    private readonly HelloModPlugin _mod;
    private readonly ModWindow _window;

    private string _greeting;
    private double _fee = HelloModPlugin.DefaultFee;
    private bool _isNoticeShown = true;
    private Label? _hellosFact;
    private Label? _daysFact;
    private Label? _basicsFact;
    private TycoonUI? _ui;
    private ModNote? _status;
    private ModTable? _table;

    public HelloWindow(HelloModPlugin mod)
    {
        _mod = mod;
        _greeting = mod.Greeting;
        _window = new ModWindow("hellomod", "Hello Mod", Build, Refresh);
    }

    public void Toggle() => _window.Toggle();

    public void Close() => _window.Close();

    private void Build(TycoonUI ui, VisualElement body)
    {
        _ui = ui;
        ui.Text(body, "Facts about this game", "h3");
        _hellosFact = ModFields.Fact(ui, body, "Hellos", ModFormat.Count(_mod.Hellos));
        _daysFact = ModFields.Fact(ui, body, "Days", ModFormat.Days(_mod.DaysInThisGame));
        _basicsFact = ModFields.Fact(ui, body, "Basics researched", BasicsResearched());

        ui.Text(body, "Say hello", "h3");
        var row = ModFields.FieldRow(ui, body);
        ModFields.Option(row, "Greeting", Greetings, Array.IndexOf(Greetings, _greeting), at => _greeting = Greetings[at]);
        ModFields.NumberBox(row, "Fee", FeeRule, _fee, value => _fee = value);
        ModFields.Switch(ui, body, "Show a notice", _isNoticeShown, isOn => _isNoticeShown = isOn);
        var send = ui.Box(body, "row");
        _status = new ModNote(ui, send, "The fee is charged on the next game day.");
        ModFields.Share(_status.Label);
        ui.Button(send, "Say hello", GameUi.Act(Send), true);

        ui.Text(body, "Notes", "h3");
        new ModNote(ui, body, "A normal note, for things the player can read at leisure.");
        new ModNote(ui, body, "A warning note, in the game's amber.", ModNoteKind.Warning);
        new ModNote(ui, body, "An error note, in the game's orange.", ModNoteKind.Error);

        ui.Text(body, "Days seen since the game started", "h3");
        _table = new ModTable(ui, ModScroll.Add(body, 160), DayColumns);
        FillTable();
        ui.Button(body, "Close", GameUi.Act(_window.Close), false);
    }

    private void Refresh()
    {
        if (_hellosFact != null) _hellosFact.text = ModFormat.Count(_mod.Hellos);
        if (_daysFact != null) _daysFact.text = ModFormat.Days(_mod.DaysInThisGame);
        if (_basicsFact != null) _basicsFact.text = BasicsResearched();
        FillTable();
    }

    private string BasicsResearched()
    {
        var sim = _ui?.S;
        return sim != null && ModResearch.IsDone(sim, sim.Player, HelloResearch.Basics) ? "Yes" : "No";
    }

    private void Send()
    {
        var isQueued = _mod.SayHello(_greeting, (int)_fee, _isNoticeShown);
        if (isQueued) _status?.Set("Queued. The fee is charged on the next game day.");
        else _status?.Set("Too many hellos are waiting. Try again after the next game day.", ModNoteKind.Error);
    }

    private void FillTable()
    {
        if (_table == null) return;
        _table.Clear();
        foreach (var day in _mod.RecentDays())
        {
            var shown = day;
            _table.AddRow(() => _status?.Set($"{shown.Date:yyyy-MM-dd} was day {shown.DayInGame} of this game.", ModNoteKind.Warning),
                $"{shown.Date:yyyy-MM-dd}", ModFormat.Count(shown.DayInGame), ModFormat.Count(shown.HellosSoFar));
        }
    }
}
