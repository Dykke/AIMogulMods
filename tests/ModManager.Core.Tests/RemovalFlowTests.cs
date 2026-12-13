using System;
using System.Linq;
using Xunit;

namespace AIMogulMods.ModManager.Core.Tests;

public class RemovalFlowTests
{
    private readonly FakeRemovalHost _host = new();
    private readonly RemovalFlow _flow;

    public RemovalFlowTests() => _flow = new RemovalFlow(_host, () => _host.Now);

    private void ToLoading()
    {
        _flow.Start("gpufab");
        _flow.Saved("first.json");
    }

    private void ToSavingClean()
    {
        ToLoading();
        _flow.ShouldClean("first.json");
        _flow.Cleaned("");
        _flow.SessionReady();
    }

    private void Wait(int seconds) => _host.Now = _host.Now.AddSeconds(seconds);

    [Fact]
    public void A_removal_starts_by_saving()
    {
        _flow.Start("gpufab");

        Assert.Equal(new[] { "save" }, _host.Calls);
    }

    [Fact]
    public void A_second_start_is_refused()
    {
        _flow.Start("gpufab");

        Assert.False(_flow.Start("hello"));
    }

    [Fact]
    public void A_save_with_no_removal_running_does_nothing()
    {
        _flow.Saved("first.json");

        Assert.Empty(_host.Calls);
    }

    [Fact]
    public void A_failed_backup_neither_switches_nor_loads()
    {
        _host.IsBackupOk = false;
        _flow.Start("gpufab");

        _flow.Saved("first.json");

        Assert.Equal("report failed", string.Join(" ", _host.Calls.Last().Split(' ').Take(2)));
    }

    [Fact]
    public void A_failed_backup_ends_the_removal()
    {
        _host.IsBackupOk = false;
        _flow.Start("gpufab");

        _flow.Saved("first.json");

        Assert.Equal(RemovalStep.Idle, _flow.Step);
    }

    [Fact]
    public void The_saved_file_is_backed_up_then_the_mod_switched_off_then_that_file_loaded()
    {
        ToLoading();

        Assert.Equal(new[] { "save", "backup first.json gpufab", "switch gpufab off", "load first.json" }, _host.Calls);
    }

    [Fact]
    public void The_file_being_loaded_is_cleaned()
    {
        ToLoading();

        Assert.True(_flow.ShouldClean("first.json"));
    }

    [Fact]
    public void Nothing_is_cleaned_before_the_load()
    {
        _flow.Start("gpufab");

        Assert.False(_flow.ShouldClean("first.json"));
    }

    [Fact]
    public void Another_file_loading_is_not_cleaned()
    {
        ToLoading();

        Assert.False(_flow.ShouldClean("other.json"));
    }

    [Fact]
    public void Another_file_loading_stops_the_removal()
    {
        ToLoading();

        _flow.ShouldClean("other.json");

        Assert.Equal(RemovalStep.Idle, _flow.Step);
    }

    [Fact]
    public void Another_file_loading_switches_the_mod_back_on()
    {
        ToLoading();

        _flow.ShouldClean("other.json");

        Assert.Contains("switch gpufab on", _host.Calls);
    }

    [Fact]
    public void A_load_while_the_first_save_is_awaited_stops_the_removal()
    {
        _flow.Start("gpufab");

        _flow.ShouldClean("other.json");

        Assert.Equal(RemovalStep.Idle, _flow.Step);
    }

    [Fact]
    public void A_load_while_the_clean_save_is_awaited_stops_the_removal()
    {
        ToSavingClean();

        _flow.ShouldClean("other.json");

        Assert.Equal(RemovalStep.Idle, _flow.Step);
    }

    [Fact]
    public void A_load_after_the_clean_is_not_cleaned_again()
    {
        ToLoading();
        _flow.ShouldClean("first.json");
        _flow.Cleaned("");

        Assert.False(_flow.ShouldClean("first.json"));
    }

    [Fact]
    public void A_slow_load_is_waited_for_past_the_save_patience()
    {
        ToLoading();
        Wait(120);

        _flow.Tick();

        Assert.Equal(RemovalStep.Loading, _flow.Step);
    }

    [Fact]
    public void A_load_that_never_comes_gives_up_after_the_load_patience()
    {
        ToLoading();
        Wait(301);

        _flow.Tick();

        Assert.Equal(RemovalStep.Idle, _flow.Step);
    }

    [Fact]
    public void The_mod_being_removed_is_known()
    {
        _flow.Start("gpufab");

        Assert.True(_flow.IsRemoving("gpufab"));
    }

    [Fact]
    public void Another_mod_is_not_being_removed()
    {
        _flow.Start("gpufab");

        Assert.False(_flow.IsRemoving("hello"));
    }

    [Fact]
    public void A_clean_game_is_saved_once_the_session_is_ready()
    {
        ToSavingClean();

        Assert.Equal("save", _host.Calls.Last());
    }

    [Fact]
    public void A_clean_game_waits_for_the_session()
    {
        ToLoading();
        _flow.ShouldClean("first.json");

        _flow.Cleaned("");

        Assert.Equal("load first.json", _host.Calls.Last());
    }

    [Fact]
    public void The_second_save_reports_done_with_the_new_file()
    {
        ToSavingClean();

        _flow.Saved("clean.json");

        Assert.Equal("report done gpufab clean.json", _host.Calls.Last());
    }

    [Fact]
    public void The_second_save_ends_the_removal()
    {
        ToSavingClean();

        _flow.Saved("clean.json");

        Assert.Equal(RemovalStep.Idle, _flow.Step);
    }

    [Fact]
    public void A_cleanup_problem_switches_back_on_loads_the_first_file_and_reports()
    {
        ToLoading();
        _flow.ShouldClean("first.json");

        _flow.Cleaned("boom");

        Assert.Equal(new[] { "switch gpufab on", "load first.json", "report failed gpufab boom" }, _host.Calls.Skip(4));
    }

    [Fact]
    public void A_cleanup_problem_saves_nothing()
    {
        ToLoading();
        _flow.ShouldClean("first.json");
        _flow.Cleaned("boom");

        _flow.SessionReady();

        Assert.Single(_host.Calls, call => call == "save");
    }

    [Fact]
    public void A_first_save_that_never_comes_gives_up_after_the_patience()
    {
        _flow.Start("gpufab");
        Wait(61);

        _flow.Tick();

        Assert.Equal(RemovalStep.Idle, _flow.Step);
    }

    [Fact]
    public void A_first_save_that_never_comes_loads_nothing()
    {
        _flow.Start("gpufab");
        Wait(61);

        _flow.Tick();

        Assert.DoesNotContain(_host.Calls, call => call.StartsWith("load"));
    }

    [Fact]
    public void A_late_save_inside_the_patience_keeps_the_removal()
    {
        _flow.Start("gpufab");
        Wait(59);

        _flow.Tick();

        Assert.Equal(RemovalStep.Saving, _flow.Step);
    }

    [Fact]
    public void A_clean_save_that_never_comes_switches_the_mod_back_on()
    {
        ToSavingClean();
        Wait(61);

        _flow.Tick();

        Assert.Contains("switch gpufab on", _host.Calls);
    }

    [Fact]
    public void A_clean_save_that_never_comes_loads_the_first_file_again()
    {
        ToSavingClean();
        Wait(61);

        _flow.Tick();

        Assert.Equal(2, _host.Calls.Count(call => call == "load first.json"));
    }

    [Fact]
    public void A_mod_that_was_off_is_not_switched()
    {
        _host.IsModOn = false;

        ToLoading();

        Assert.DoesNotContain(_host.Calls, call => call.StartsWith("switch"));
    }

    [Fact]
    public void A_mod_that_was_off_stays_off_after_a_problem()
    {
        _host.IsModOn = false;
        ToLoading();
        _flow.ShouldClean("first.json");

        _flow.Cleaned("boom");

        Assert.DoesNotContain(_host.Calls, call => call.StartsWith("switch"));
    }

    [Fact]
    public void A_new_removal_can_start_after_one_ends()
    {
        ToSavingClean();
        _flow.Saved("clean.json");

        Assert.True(_flow.Start("hello"));
    }
}
