using System;
using System.Collections.Generic;
using AIMogulMods.ModManager.Core;
using AIMogulMods.ModManager.Ui;
using AITycoon.Runtime;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Attributes;
using UnityEngine;
using UnityEngine.UIElements;

namespace AIMogulMods.ModManager;

public sealed class ManagerHost : MonoBehaviour
{
    private const int ThemeTries = 30;
    private const string TextFieldClass = "unity-base-text-field";

    private const float RepeatSeconds = 0.25f;

    private static EventCallback<KeyDownEvent>? _onKeyDown;
    private static IntPtr _keyTree;
    private static KeyCode _lastKey;
    private static float _lastKeyTime;
    private static bool _hasKeyFailed;
    private static bool _isIdleHotkeyLogged;
    private static Action<string?>? _capture;

    private bool _isHealthy;
    private readonly HashSet<string> _failedSteps = new();
    private static bool _isThemeReported;
    private static int _themeTriesLeft = ThemeTries;
    private float _nextLookup;

    public ManagerHost(IntPtr pointer) : base(pointer) { }

    public static VisualElement? Root { get; private set; }

    public static TycoonUI? View { get; private set; }

    public static GameBootstrap? App { get; private set; }

    internal static ThemeTokens Theme { get; } = new();

    internal static event Action<string>? ManagerHotkey;

    public static event Action? Frame;

    private static Plugin Owner => Plugin.Instance;

    internal static void CaptureNextKey(Action<string?> done) => _capture = done;

    private static void Attach(TycoonUI view, VisualElement root)
    {
        View = view;
        Root = root;
        Theme.Clear();
        _themeTriesLeft = ThemeTries;
        _isThemeReported = false;
        Owner.Log.LogInfo("UI root attached");
        ListenForKeys(root);
    }

    private static void ListenForKeys(VisualElement root)
    {
        var tree = root.panel?.visualTree;
        if (tree == null || tree.Pointer == _keyTree) return;
        _onKeyDown ??= DelegateSupport.ConvertDelegate<EventCallback<KeyDownEvent>>(new Action<KeyDownEvent>(OnKeyDown))!;
        tree.RegisterCallback(_onKeyDown, TrickleDown.TrickleDown);
        _keyTree = tree.Pointer;
    }

    private static void OnKeyDown(KeyDownEvent key)
    {
        try
        {
            var code = key.keyCode;
            if (code == KeyCode.None) return;
            var now = Time.unscaledTime;
            if (code == _lastKey && now - _lastKeyTime < RepeatSeconds) return;
            _lastKey = code;
            _lastKeyTime = now;
            if (_capture != null)
            {
                var done = _capture;
                _capture = null;
                key.StopPropagation();
                done(code == KeyCode.Escape ? null : KeyNames.FromKeyCode(code));
                return;
            }
            if (IsTyping(key.target?.TryCast<VisualElement>())) return;
            var name = KeyNames.FromKeyCode(code);
            foreach (var id in Owner.Hotkeys.IdsFor(name)) Route(id, name);
        }
        catch (Exception e)
        {
            if (_hasKeyFailed) return;
            _hasKeyFailed = true;
            Owner.Log.LogError($"Manager hotkeys failed, later failures are not logged: {e}");
        }
    }

    private void Update()
    {
        Step("crash guard", TickHealth);
        if (Time.unscaledTime >= _nextLookup)
        {
            _nextLookup = Time.unscaledTime + 1f;
            Step("UI lookup", TickRoot);
            Step("theme", TickTheme);
        }
        Step("mod removal", RemovalRuntime.Tick);
        Step("windows", () => Frame?.Invoke());
    }

    private void OnApplicationQuit() => Owner.Guard.End();

    [HideFromIl2Cpp]
    private void Step(string name, Action action)
    {
        try
        {
            action();
        }
        catch (Exception e)
        {
            if (_failedSteps.Add(name)) Owner.Log.LogError($"Manager {name} failed, later failures of it are not logged: {e}");
        }
    }

    private void TickHealth()
    {
        if (_isHealthy || Time.realtimeSinceStartup < CrashGuard.HealthySeconds) return;
        _isHealthy = true;
        Owner.Guard.MarkHealthy();
    }

    private static void TickRoot()
    {
        var app = UnityEngine.Object.FindFirstObjectByType(Il2CppType.Of<GameBootstrap>(), FindObjectsInactive.Exclude)?.TryCast<GameBootstrap>();
        if (app != null) App = app;
        var view = app?.View;
        var root = view?.root;
        if (view == null || root == null || Root != null && Root.Pointer == root.Pointer) return;
        Attach(view, root);
    }

    private static void TickTheme()
    {
        if (Root == null || _isThemeReported) return;
        Theme.Refresh(Root);
        if (Theme.IsComplete || --_themeTriesLeft <= 0)
        {
            if (Theme.IsComplete) Owner.Log.LogInfo(Theme.Report());
            else Owner.Log.LogWarning(Theme.Report() + "; the manager falls back to the game's built-in control styles");
            _isThemeReported = true;
        }
    }

    private static void Route(string hotkeyId, string keyName)
    {
        if (hotkeyId.StartsWith("manager.", StringComparison.Ordinal))
        {
            Owner.Log.LogInfo($"Hotkey {hotkeyId} ({keyName})");
            ManagerHotkey?.Invoke(hotkeyId);
            return;
        }
        if (View is not { InGame: true })
        {
            if (_isIdleHotkeyLogged) return;
            _isIdleHotkeyLogged = true;
            Owner.Log.LogInfo($"Mod hotkey {hotkeyId} ({keyName}) ignored: mod hotkeys only work while a game is running");
            return;
        }
        Owner.Registry.Hotkey(hotkeyId);
    }

    private static bool IsTyping(VisualElement? target)
    {
        for (var element = target; element != null; element = element.parent)
        {
            if (element.ClassListContains(TextFieldClass)) return true;
        }
        return false;
    }
}
