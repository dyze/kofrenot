using System.Diagnostics;
using System.IO;
using System.Windows;
using Kofrenot.Core.Logging;

namespace Kofrenot.UI.Views;

/// <summary>Opens what a value leads to (a web address, a mail to write, a map, a call) with the app Windows uses for it.</summary>
public static class LinkOpener
{
    // The link is the user's: it is not logged.
    public static void Open(Window owner, ILog log, Uri link)
    {
        try
        {
            Process.Start(new ProcessStartInfo(link.AbsoluteUri) { UseShellExecute = true });
            log.Info("Action", "Link opened");
        }
        catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or IOException)
        {
            log.Warn("Action", $"Cannot open an address: {ex.Message}");
            MessageDialog.Inform(owner, $"Cannot open this address: {ex.Message}");
        }
    }
}
