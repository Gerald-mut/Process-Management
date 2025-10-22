using System.Diagnostics;

namespace ProcessMonitor.Endpoints
{
    public static class ProcessEndpoints
    {
        public static void MapProcessEndpoints(this WebApplication app)
        {
            // Get list of processes
            app.MapGet("/api/processes", () =>
            {
                var processes = Process.GetProcesses()
                    .Select(p => new
                    {
                        p.Id,
                        p.ProcessName,
                        Memory = $"{p.WorkingSet64 / 1024 / 1024} MB"
                    }).ToList();

                return Results.Ok(processes);
            });

            // Kill process by ID
            app.MapDelete("/api/processes/{id:int}", (int id) =>
            {
                try
                {
                    var process = Process.GetProcessById(id);
                    process.Kill();
                    return Results.Ok($"Process {id} killed successfully.");
                }
                catch (Exception ex)
                {
                    return Results.BadRequest($"Error: {ex.Message}");
                }
            });
        }
    }
}
