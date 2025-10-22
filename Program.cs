using ProcessMonitor.Endpoints;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Process Monitor API is running!");

// Bring in your process routes
app.MapProcessEndpoints();
app.MapSystemEndpoints();

app.Run();
