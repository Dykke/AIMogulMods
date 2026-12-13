using Xunit;

namespace AIMogulMods.ModManager.Core.Tests;

public class ModSaveClaimsTests
{
    [Fact]
    public void A_free_suffix_is_granted()
    {
        Assert.Null(new ModSaveClaims().Claim("hellomod", "Someone.Hello", ".hellomod"));
    }

    [Fact]
    public void A_suffix_another_mod_holds_is_refused()
    {
        var claims = new ModSaveClaims();
        claims.Claim("one", "Someone.One", ".data");

        Assert.Contains("one", claims.Claim("two", "Someone.Two", ".data"));
    }

    [Fact]
    public void The_same_mod_may_claim_its_suffix_again()
    {
        var claims = new ModSaveClaims();
        claims.Claim("one", "Someone.One", ".data");

        Assert.Null(claims.Claim("one", "Someone.One", ".data"));
    }

    [Fact]
    public void Suffixes_clash_without_regard_to_case()
    {
        var claims = new ModSaveClaims();
        claims.Claim("one", "Someone.One", ".data");

        Assert.NotNull(claims.Claim("two", "Someone.Two", ".DATA"));
    }

    [Fact]
    public void A_mod_that_claims_a_second_suffix_is_refused()
    {
        var claims = new ModSaveClaims();
        claims.Claim("one", "Someone.One", ".data");

        Assert.NotNull(claims.Claim("one", "Someone.One", ".more"));
    }

    [Theory]
    [InlineData(".gpufab")]
    [InlineData(".rivals")]
    [InlineData(".appstudio")]
    [InlineData(".mods")]
    public void A_reserved_suffix_from_another_assembly_is_refused(string suffix)
    {
        Assert.NotNull(new ModSaveClaims().Claim("someone", "Someone.Mod", suffix));
    }

    [Theory]
    [InlineData("gpufab", ".gpufab")]
    [InlineData("airival", ".rivals")]
    [InlineData("appstudio", ".appstudio")]
    [InlineData("modmanager", ".mods")]
    public void A_reserved_suffix_goes_to_its_own_mod_from_our_assembly(string id, string suffix)
    {
        Assert.Null(new ModSaveClaims().Claim(id, "AIMogulMods.Whatever", suffix));
    }

    [Fact]
    public void A_reserved_suffix_is_refused_to_the_wrong_mod_of_ours()
    {
        Assert.NotNull(new ModSaveClaims().Claim("alerts", "AIMogulMods.Alerts", ".gpufab"));
    }

    [Fact]
    public void A_reserved_suffix_is_matched_without_case()
    {
        Assert.NotNull(new ModSaveClaims().Claim("someone", "Someone.Mod", ".GpuFab"));
    }
}
