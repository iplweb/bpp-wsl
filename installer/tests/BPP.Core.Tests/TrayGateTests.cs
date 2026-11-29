using BPP.Core;
using Xunit;

namespace BPP.Core.Tests;

public class TrayGateTests
{
    private const string Ours = @"C:\Users\u\AppData\Local\BPP\distro";

    [Fact]
    public void Starts_with_a_finished_installation()
        => Assert.True(TrayGate.MayStart(@"\\?\" + Ours, Ours, setupIncomplete: false));

    [Fact]
    public void Does_not_start_without_a_distro() // e.g. after the restart that enabling WSL required
        => Assert.False(TrayGate.MayStart(null, Ours, setupIncomplete: false));

    [Fact]
    public void Does_not_start_while_the_installation_is_unfinished()
        => Assert.False(TrayGate.MayStart(Ours, Ours, setupIncomplete: true));

    [Fact]
    public void Does_not_start_with_somebody_elses_distro()
        => Assert.False(TrayGate.MayStart(@"D:\wsl\BPP", Ours, setupIncomplete: false));
}
