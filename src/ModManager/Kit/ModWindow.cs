using System;
using System.Collections.Generic;
using AIMogulMods.ModManager.Core;
using AIMogulMods.ModManager.Ui;
using AITycoon.Runtime;
using UnityEngine;
using UnityEngine.UIElements;

namespace AIMogulMods.ModManager.Kit;

public sealed class ModWindow
{
    private const float RefreshSeconds = 1f;

    private readonly string _modId;
    private readonly string _title;
    private readonly IReadOnlyList<ModPage> _pages;
    private readonly Action _onFrame;

    private VisualElement? _overlay;
    private VisualElement? _body;
    private int _page;
    private float _nextRefresh;
    private bool _isDirty;
    private bool _isSubscribed;
    private bool _hasLoggedFailure;

    public ModWindow(string modId, string title, IReadOnlyList<ModPage> pages)
    {
        if (pages.Count == 0) throw new ArgumentException("A window needs at least one page", nameof(pages));

        _modId = modId;
        _title = title;
        _pages = pages;
        _onFrame = OnFrame;
    }

    public ModWindow(string modId, string title, Action<TycoonUI, VisualElement> build, Action? refresh = null)
        : this(modId, title, new[] { new ModPage("", build, refresh) })
    {
    }

    public bool IsOpen => GameUi.IsShown(_overlay);

    public void Open()
    {
        if (IsOpen) return;

        var ui = ManagerHost.View;
        if (ui == null)
        {
            ManagerLog.Write(LogLevel.Warn, $"{_modId}: the game UI is not ready, the window {_title} did not open");
            return;
        }
        try
        {
            _page = 0;
            _body = ui.Modal(_title);
            _overlay = GameUi.FindUp(_body, "overlay") ?? _body;
            _nextRefresh = Time.unscaledTime + RefreshSeconds;
            Subscribe();
            Render(ui);
        }
        catch (Exception e)
        {
            Fail("opening the window", e);
        }
    }

    public void Close()
    {
        GameUi.CloseModal(_overlay);
        Detach();
    }

    public void Toggle()
    {
        if (IsOpen) Close();
        else Open();
    }

    public void Rebuild() => _isDirty = true;

    private void Subscribe()
    {
        if (_isSubscribed) return;
        _isSubscribed = true;
        ManagerHost.Frame += _onFrame;
    }

    private void Detach()
    {
        if (_isSubscribed) ManagerHost.Frame -= _onFrame;
        _isSubscribed = false;
        _overlay = null;
        _body = null;
    }

    private void OnFrame()
    {
        try
        {
            if (!GameUi.IsShown(_overlay))
            {
                Detach();
                return;
            }
            var ui = ManagerHost.View;
            if (ui == null) return;
            if (_isDirty)
            {
                _isDirty = false;
                Render(ui);
                return;
            }
            if (Time.unscaledTime < _nextRefresh) return;
            _nextRefresh = Time.unscaledTime + RefreshSeconds;
            _pages[_page].Refresh?.Invoke();
        }
        catch (Exception e)
        {
            Fail("refreshing the window", e);
        }
    }

    private void Render(TycoonUI ui)
    {
        if (_body == null) return;
        _body.Clear();
        if (_pages.Count > 1) AddTabs(ui, _body);
        var content = new VisualElement();
        _body.Add(content);
        try
        {
            _pages[_page].Build(ui, content);
        }
        catch (Exception e)
        {
            Fail("building the page", e);
            ui.Text(content, "This page could not be built. The Mod Manager console has the reason.", "small warn");
        }
    }

    private void AddTabs(TycoonUI ui, VisualElement body)
    {
        var tabs = ui.Box(body, "row subnav");
        for (var i = 0; i < _pages.Count; i++)
        {
            var at = i;
            var button = ui.Button(tabs, _pages[i].Title, GameUi.Act(() =>
            {
                _page = at;
                _isDirty = true;
            }), false);
            if (at == _page) button.AddToClassList("active");
        }
    }

    private void Fail(string operation, Exception e)
    {
        if (_hasLoggedFailure) return;
        _hasLoggedFailure = true;
        ManagerLog.Write(LogLevel.Error, $"{_modId}: {operation} failed in the window {_title}, later failures of it are not logged: {e}");
    }
}
