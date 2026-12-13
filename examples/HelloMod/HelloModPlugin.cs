using System;
using System.Collections.Generic;
using AIMogulMods.ModManager;
using AIMogulMods.ModManager.Core;
using AITycoon.Core;
using BepInEx;

namespace AIMogulMods.HelloMod;

[BepInPlugin(Guid, "Hello Mod", "1.0.0")]
[BepInDependency(Plugin.Guid)]
public sealed class HelloModPlugin : ManagedMod
{
    public const string Guid = "zicarius.aimogulmods.hellomod";

    public const int DefaultFee = 10;

    private const string ModId = "hellomod";
    private const string GreetingKey = "greeting";
    private const string SayHelloKey = "say_hello";
    private const string WindowKey = "window";
    private const string FeeCategory = "hello_postage";
    private const int DayLogEvery = 10;
    private const int RecentLimit = 40;

    private readonly ModSaveFile<HelloData> _save = new(ModId, HelloData.CurrentVersion, HelloData.Check);
    private readonly List<HelloDay> _recent = new();
    private readonly HelloWindow _window;

    private HelloData _data = new();
    private int _daysThisSession;
    private int _monthsThisSession;

    public HelloModPlugin()
    {
        _window = new HelloWindow(this);
    }

    public override ModInfo Info { get; } = new(
        ModId,
        "Hello Mod",
        "1.0.0",
        "zicarius",
        new[]
        {
            SettingSpec.Choice(GreetingKey, "Greeting", new[] { "Hello", "Howdy", "Hi" }, "Hello", hint: "The word the notice and the window use"),
            SettingSpec.Button(SayHelloKey, "Say hello", "Posts a notice, and a small fee to the ledger on the next game day"),
        },
        new[] { new HotkeySpec(WindowKey, "Hello Mod: open the window", "F9") });

    public string Greeting { get; private set; } = "Hello";

    public int Hellos => _data.Hellos;

    public int DaysInThisGame => _data.Days;

    public IReadOnlyList<HelloDay> RecentDays()
    {
        lock (_recent) return new List<HelloDay>(_recent);
    }

    public override void Load()
    {
        ModResearch.Register(ModId, HelloResearch.Items);
        base.Load();
    }

    public override void ApplySetting(string key, object value)
    {
        if (key == GreetingKey) Greeting = (string)value;
    }

    public override void OnButton(string key)
    {
        if (key == SayHelloKey) SayHello(Greeting, DefaultFee, true);
    }

    public override void OnHotkey(string id)
    {
        if (id == WindowKey) _window.Toggle();
    }

    public bool SayHello(string greeting, int fee, bool isNoticeShown)
    {
        var text = $"{greeting} from Hello Mod";
        if (isNoticeShown) NoticeQueue.Shared.Post(new ModNotice("hello", "hellomod:hello", text));
        var isQueued = GameActions.Enqueue(ModId, sim => ApplyHello(sim, fee));
        if (isQueued) Log.LogInfo($"{text}, the fee of {fee} is charged on the next game day");
        return isQueued;
    }

    protected override void OnEnabled()
    {
        ModSave.Register(this, _save, _ => _data, LoadData);
        GameClock.OnDaily(ModId, OnDay);
        GameClock.OnMonthly(ModId, OnMonth);
        Log.LogInfo("Hello Mod is on");
    }

    protected override void OnDisabled() => _window.Close();

    private void LoadData(Simulation sim, HelloData? data)
    {
        _data = data ?? new HelloData();
        Log.LogInfo($"Hello Mod: {(data == null ? "no saved data, starting fresh" : "saved data loaded")}, hellos {_data.Hellos}, days {_data.Days}");
    }

    private void OnDay(Simulation sim, DateTime date)
    {
        _data.Days++;
        _daysThisSession++;
        lock (_recent)
        {
            _recent.Insert(0, new HelloDay(date, _data.Days, _data.Hellos));
            if (_recent.Count > RecentLimit) _recent.RemoveAt(_recent.Count - 1);
        }
        if (_daysThisSession % DayLogEvery == 1) Log.LogInfo($"Hello Mod: day {_daysThisSession} of this session ({date:yyyy-MM-dd}), {_data.Days} days in this game");
    }

    private void OnMonth(Simulation sim, DateTime date)
    {
        _monthsThisSession++;
        Log.LogInfo($"Hello Mod: month {_monthsThisSession} of this session ({date:yyyy-MM-dd})");
    }

    private void ApplyHello(Simulation sim, int fee)
    {
        _data.Hellos++;
        ModLedger.Post(sim, sim.Player, -fee, FeeCategory, false);
        Log.LogInfo($"Hello Mod: hello number {_data.Hellos} applied, the fee of {fee} is in the ledger as {FeeCategory}");
    }
}
