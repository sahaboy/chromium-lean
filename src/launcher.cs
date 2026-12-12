using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

static class Native
{
    public const int PROCESS_QUERY_INFORMATION = 0x0400;
    public const int PROCESS_SET_QUOTA = 0x0100;
    public const int PROCESS_SET_INFORMATION = 0x0200;

    [DllImport("kernel32.dll", SetLastError = true)]
    public static extern IntPtr OpenProcess(int access, bool inherit, int pid);

    [DllImport("kernel32.dll", SetLastError = true)]
    public static extern bool CloseHandle(IntPtr h);

    [DllImport("psapi.dll", SetLastError = true)]
    public static extern bool EmptyWorkingSet(IntPtr hProcess);

    [StructLayout(LayoutKind.Sequential)]
    public struct MEMORY_PRIORITY_INFORMATION { public uint MemoryPriority; }

    [DllImport("kernel32.dll", SetLastError = true)]
    public static extern bool SetProcessInformation(IntPtr hProcess, int infoClass,
        ref MEMORY_PRIORITY_INFORMATION info, int size);
}

class Program
{
    const string RealExe = "chrome-bin.exe";
    const string ProcessName = "chrome-bin";

    const string ChromeApiKey = "AIzaSyBOti4mM-6x9WDnZIjIeyEU21OpBXqWBgw";
    const string ChromeClientId = "77185425430.apps.googleusercontent.com";
    const string ChromeClientSecret = "OTJgUOQcT7lO7GsGZq2G4IlT";

    static string Quote(string s)
    {
        if (s.Length == 0) return "\"\"";
        bool need = false;
        foreach (char c in s)
        {
            if (c == ' ' || c == '\t' || c == '"' || c == '\\') { need = true; break; }
        }
        if (!need) return s;

        var sb = new StringBuilder();
        sb.Append('"');
        int bs = 0;
        foreach (char c in s)
        {
            if (c == '\\') { bs++; }
            else if (c == '"') { sb.Append('\\', bs * 2 + 1); sb.Append('"'); bs = 0; }
            else { sb.Append('\\', bs); sb.Append(c); bs = 0; }
        }
        sb.Append('\\', bs * 2);
        sb.Append('"');
        return sb.ToString();
    }

    static Process[] RunProcesses(string prefix)
    {
        var list = new List<Process>();
        foreach (var pr in Process.GetProcessesByName(ProcessName))
        {
            try
            {
                if (pr.MainModule.FileName.StartsWith(prefix,
                        StringComparison.OrdinalIgnoreCase))
                    list.Add(pr);
            }
            catch { }
        }
        return list.ToArray();
    }

    static void StartGovernor(Process main, string dir)
    {
        if (Environment.GetEnvironmentVariable("RABOT_NO_TRIM") == "1") return;
        bool trimActive = Environment.GetEnvironmentVariable("RABOT_TRIM_ACTIVE") != "0";
        string prefix = Path.GetFullPath(dir) + Path.DirectorySeparatorChar;
        var th = new Thread(delegate()
        {
            double lastCpu = -1;
            while (!main.HasExited)
            {
                Thread.Sleep(4000);
                if (main.HasExited) break;
                Process[] procs = RunProcesses(prefix);
                if (procs.Length == 0) continue;

                double cpu = 0;
                foreach (var pr in procs)
                {
                    try { cpu += pr.TotalProcessorTime.TotalSeconds; }
                    catch { }
                }
                if (trimActive || lastCpu < 0 || (cpu - lastCpu) / 4.0 / 4.0 < 0.05)
                {
                    foreach (var pr in procs)
                    {
                        IntPtr h = Native.OpenProcess(
                            Native.PROCESS_QUERY_INFORMATION |
                            Native.PROCESS_SET_QUOTA | Native.PROCESS_SET_INFORMATION,
                            false, pr.Id);
                        if (h == IntPtr.Zero) continue;
                        try
                        {
                            var mpi = new Native.MEMORY_PRIORITY_INFORMATION();
                            mpi.MemoryPriority = 2;
                            Native.SetProcessInformation(h, 0, ref mpi,
                                Marshal.SizeOf(typeof(Native.MEMORY_PRIORITY_INFORMATION)));
                            Native.EmptyWorkingSet(h);
                        }
                        finally { Native.CloseHandle(h); }
                    }
                }
                lastCpu = cpu;
            }
        });
        th.IsBackground = true;
        th.Start();
    }

    static void SetIfEmpty(ProcessStartInfo psi, string name, string value)
    {
        if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable(name)))
            psi.EnvironmentVariables[name] = value;
    }

    static int Main(string[] args)
    {
        string dir = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
        string exe = Path.Combine(dir, RealExe);
        if (!File.Exists(exe)) return 1;

        var psi = new ProcessStartInfo(exe);
        psi.UseShellExecute = false;
        psi.WorkingDirectory = dir;

        if (Environment.GetEnvironmentVariable("RABOT_GOOGLE") != "0")
        {
            SetIfEmpty(psi, "GOOGLE_API_KEY", ChromeApiKey);
            SetIfEmpty(psi, "GOOGLE_DEFAULT_CLIENT_ID", ChromeClientId);
            SetIfEmpty(psi, "GOOGLE_DEFAULT_CLIENT_SECRET", ChromeClientSecret);
        }

        string[] defaults = {
            "--process-per-site",
            "--renderer-process-limit=1",
            "--disable-gpu",
            "--enable-low-end-device-mode",
            "--enable-features=NetworkServiceInProcess",
            "--disable-features=IsolateOrigins,site-per-process,AudioServiceOutOfProcess",
            "--disable-component-update",
            "--metrics-recording-only",
            "--no-pings",
            "--disable-domain-reliability",
            "--disable-default-apps"
        };
        var sb = new StringBuilder();
        bool lean = Environment.GetEnvironmentVariable("RABOT_LEAN") != "0";
        bool allowGpu = Environment.GetEnvironmentVariable("RABOT_ALLOW_GPU") == "1";
        if (lean)
        {
            foreach (string f in defaults)
            {
                if (allowGpu && f == "--disable-gpu") continue;
                sb.Append(f).Append(' ');
            }
        }
        for (int i = 0; i < args.Length; i++)
        {
            sb.Append(Quote(args[i])).Append(' ');
        }
        psi.Arguments = sb.ToString().TrimEnd();

        var p = Process.Start(psi);
        StartGovernor(p, dir);
        p.WaitForExit();
        return p.ExitCode;
    }
}
