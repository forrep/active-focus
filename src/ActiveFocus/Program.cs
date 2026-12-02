using System;
using System.Threading;
using System.Windows.Forms;

namespace ActiveFocus;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        // Keep the PowerShell edition's mutex so the two editions cannot run together.
        using var mutex = new Mutex(false, @"Local\ActiveFocus-PowerShell");
        bool ownsMutex = false;
        try
        {
            try { ownsMutex = mutex.WaitOne(0); }
            catch (AbandonedMutexException) { ownsMutex = true; }
            if (!ownsMutex)
            {
                MessageBox.Show("ActiveFocus is already running.", "ActiveFocus");
                return;
            }
            BorderApp.Run(Settings.Load());
        }
        catch (Exception ex)
        {
            AppLog.Error(ex);
            MessageBox.Show(ex.Message + "\n\nLog: " + AppLog.Path, "ActiveFocus", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally { if (ownsMutex) mutex.ReleaseMutex(); }
    }
}
