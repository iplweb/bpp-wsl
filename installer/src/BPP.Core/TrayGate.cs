namespace BPP.Core;

/// <summary>Whether the tray has anything to run: our distro is registered and Setup finished installing it.</summary>
public static class TrayGate
{
    /// <param name="registeredDir">Where WSL keeps the distro of our name, null when there is none.</param>
    /// <param name="ourDir">The directory our installer imports into.</param>
    /// <param name="setupIncomplete">Setup started replacing the distro and has not finished.</param>
    public static bool MayStart(string? registeredDir, string ourDir, bool setupIncomplete)
        => !setupIncomplete && registeredDir != null && DistroOwnership.SameDirectory(registeredDir, ourDir);
}
