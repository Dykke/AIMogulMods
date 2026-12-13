using Xunit;

namespace AIMogulMods.ModManager.Core.Tests;

public sealed class PrivacyFilterTests
{
    private readonly PrivacyFilter _filter = new(@"C:\Users\jordan", "jordan", "DESKTOP-9X");

    [Theory]
    [InlineData(@"at C:\Users\jordan\AppData\x.log", @"at %USERPROFILE%\AppData\x.log")]
    [InlineData("at C:/Users/jordan/AppData/x.log", "at %USERPROFILE%/AppData/x.log")]
    [InlineData(@"""dir"": ""C:\\Users\\Jordan\\mods""", @"""dir"": ""%USERPROFILE%\\mods""")]
    [InlineData(@"D:\Users\jordan\Games", @"D:\Users\<user>\Games")]
    [InlineData(@"C:\Users\JORDAN~1\AppData\Local\Temp", @"C:\Users\<user>\AppData\Local\Temp")]
    public void The_user_folder_is_taken_out_of_paths(string line, string expected) =>
        Assert.Equal(expected, _filter.Clean(line));

    [Theory]
    [InlineData("owner: jordan.", "owner: <user>.")]
    [InlineData("host DESKTOP-9X ready", "host <computer> ready")]
    public void The_user_and_computer_names_are_taken_out(string line, string expected) =>
        Assert.Equal(expected, _filter.Clean(line));

    [Fact]
    public void A_name_inside_another_word_is_left() =>
        Assert.Equal("jordanian dinar", _filter.Clean("jordanian dinar"));

    [Fact]
    public void A_short_name_is_only_taken_out_of_paths()
    {
        var filter = new PrivacyFilter(@"C:\Users\al", "al", "pc");

        Assert.Equal(@"al of D:\Users\<user>\a", filter.Clean(@"al of D:\Users\al\a"));
    }

    [Theory]
    [InlineData("steam 76561198000000001 ok", "steam <steam-id> ok")]
    [InlineData("mail someone.else+x@example.co.uk now", "mail <email> now")]
    public void Ids_and_email_addresses_are_taken_out(string line, string expected) =>
        Assert.Equal(expected, _filter.Clean(line));

    [Fact]
    public void Unknown_names_change_nothing() =>
        Assert.Equal("plain line", new PrivacyFilter("", "", "").Clean("plain line"));
}
