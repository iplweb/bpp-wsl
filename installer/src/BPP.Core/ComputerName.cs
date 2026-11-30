using System.Text.RegularExpressions;

namespace BPP.Core;

/// <summary>
/// This computer's name in the local network: Windows answers mDNS queries for <c>&lt;name&gt;.local</c>.
/// The rules match <c>_hosts_is_mdns</c> in the distro's lib/hosts.sh.
/// </summary>
public static class ComputerName
{
    /// <summary>Environment variable that carries the name to <c>bpp-ctl</c>; a distro older than it ignores it.</summary>
    public const string EnvVar = "BPP_COMPUTER_NAME";

    private static readonly Regex Label = new(@"\A[a-z0-9]([a-z0-9-]{0,61}[a-z0-9])?\z", RegexOptions.CultureInvariant);

    /// <summary>The lower-case name, or null when it cannot be an mDNS name (Polish letters, underscore, …).</summary>
    public static string? Normalize(string hostName)
    {
        var name = hostName.Split('.')[0].ToLowerInvariant();
        return Label.IsMatch(name) ? name : null;
    }

    /// <summary><c>winbpp.local</c>, or null (see <see cref="Normalize"/>).</summary>
    public static string? Mdns(string hostName) => Normalize(hostName) is { } n ? n + ".local" : null;

    /// <summary>Adds our variable to the WSLENV list, which names the variables WSL passes on.</summary>
    public static string AddToWslEnv(string? current)
        => string.IsNullOrEmpty(current) ? EnvVar + "/u" : current + ":" + EnvVar + "/u";
}
