using BPP.Core;

namespace BPP.Core.Tests;

public class ComputerNameTests
{
    [Theory]
    [InlineData("WINBPP", "winbpp.local")]
    [InlineData("Win-Bpp2", "win-bpp2.local")]
    [InlineData("pc.firma.local", "pc.local")]
    [InlineData("zażółć", null)]
    [InlineData("a_b", null)]
    [InlineData("-a", null)]
    [InlineData("a\n", null)]
    [InlineData("", null)]
    public void Mdns_name(string host, string? expected) => Assert.Equal(expected, ComputerName.Mdns(host));

    [Fact]
    public void Wslenv_keeps_what_the_user_has()
    {
        Assert.Equal("BPP_COMPUTER_NAME/u", ComputerName.AddToWslEnv(null));
        Assert.Equal("A/p:B:BPP_COMPUTER_NAME/u", ComputerName.AddToWslEnv("A/p:B"));
    }
}
