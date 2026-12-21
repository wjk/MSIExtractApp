// Copyright (c) William Kent. All rights reserved.
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using MSIExtract.ShellExtension;
using Shmuelie.WinRTServer;

namespace MSIExtract;

/// <summary>
/// The main entry point of the application.
/// </summary>
internal class Program
{
    /// <summary>
    /// Gets or sets the file specified on the program's command line, if any.
    /// </summary>
    internal static string? InitialFile { get; set; }

    /// <summary>
    /// The main entry point of the application.
    /// </summary>
    /// <param name="args">
    /// The arguments specified on the command line.
    /// </param>
    [STAThread]
    private static void Main(string[] args)
    {
        if (args.Contains("/COMServer", StringComparer.InvariantCultureIgnoreCase))
        {
            RunCOMServer();
            return;
        }

        if (args.Length > 0)
        {
            string path = args[0];
            if (File.Exists(path))
            {
                InitialFile = path;
            }
        }

        XamlGeneratedProgram.XamlGeneratedMain();
    }

    private static void RunCOMServer()
    {
        AutoResetEvent stopEvent = new AutoResetEvent(false);

        async Task RunServerAsync()
        {
            await using (ComServer server = new ComServer())
            {
                StrategyBasedComWrappers wrappers = new StrategyBasedComWrappers();

                server.RegisterClass<MSIViewerOpenCommand, ShellCommandLib.Interop.IExplorerCommand>(wrappers);
                server.Start();
                await server.WaitForRunDown();
            }

            stopEvent.Set();
        }

        void ThreadEntry(object? param)
        {
            RunServerAsync().GetAwaiter().GetResult();
        }

        /*
        int pid = System.Diagnostics.Process.GetCurrentProcess().Id;
        MessageBox(nint.Zero, $"Pausing to give time to attach to process {pid}.", "MSI Viewer", 0);
        */

        Thread thread = new Thread(ThreadEntry);
        thread.SetApartmentState(ApartmentState.MTA);
        thread.Start();

        stopEvent.WaitOne();
    }

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern int MessageBox(nint owningWindow, string text, string caption, uint flags);
}
