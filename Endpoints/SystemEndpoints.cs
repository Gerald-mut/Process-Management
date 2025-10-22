using System.Diagnostics;
using System.Runtime.InteropServices;

namespace ProcessMonitor.Endpoints
{
    public static class SystemEndpoints
    {
        public static void MapSystemEndpoints(this WebApplication app)
        {
            app.MapGet("/api/system", () =>
            {
                // 🧠 Get CPU Usage
                var cpuUsage = GetCpuUsage();

                // 💾 Get total + available memory
                var totalMemory = GC.GetGCMemoryInfo().TotalAvailableMemoryBytes / 1024 / 1024;
                var usedMemory = (totalMemory - (GC.GetGCMemoryInfo().HighMemoryLoadThresholdBytes / 1024 / 1024));

                // ⏱️ Uptime
                var uptime = TimeSpan.FromMilliseconds(Environment.TickCount64);

                var systemInfo = new
                {
                    CpuUsage = $"{cpuUsage}%",
                    TotalMemory = $"{totalMemory} MB",
                    UsedMemory = $"{usedMemory} MB",
                    Uptime = $"{uptime.Days}d {uptime.Hours}h {uptime.Minutes}m"
                };

                return Results.Ok(systemInfo);
            });
        }

        private static double GetCpuUsage()
        {
            using var cpuCounter = new PerformanceCounter("Processor", "% Processor Time", "_Total");
            cpuCounter.NextValue(); // first call always returns 0
            Thread.Sleep(500); // short delay for accurate reading
            return Math.Round(cpuCounter.NextValue(), 2);
        }
    }
}
