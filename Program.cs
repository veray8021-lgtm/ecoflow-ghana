using EcoFlowGhana.DataStructures;
using EcoFlowGhana.Models;
using EcoFlowGhana.Services;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<ReportStore>();
builder.Services.AddSingleton<CollectionStore>();
builder.Services.AddCors(options => options.AddDefaultPolicy(policy => policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));
var app = builder.Build();
app.UseCors();
app.UseDefaultFiles();
app.UseStaticFiles();

app.MapGet("/api/health", () => Results.Ok(new { status = "online", service = "ECOFLOW GHANA API", engine = "C# Doubly Linked List" }));
app.MapGet("/api/reports", (ReportStore store, string? q, string? location, string? category, string? status) =>
{
    IEnumerable<WasteReport> reports = store.All();
    if (!string.IsNullOrWhiteSpace(q)) reports = reports.Where(r => r.Id.Contains(q, StringComparison.OrdinalIgnoreCase) || r.ReporterName.Contains(q, StringComparison.OrdinalIgnoreCase));
    if (!string.IsNullOrWhiteSpace(location) && location != "All") reports = reports.Where(r => r.Location == location);
    if (!string.IsNullOrWhiteSpace(category) && category != "All") reports = reports.Where(r => r.Category == category);
    if (!string.IsNullOrWhiteSpace(status) && status != "All") reports = reports.Where(r => r.Status == status);
    return Results.Ok(reports);
});
app.MapGet("/api/reports/{id}", (string id, ReportStore store) => store.Find(id) is { } report ? Results.Ok(report) : Results.NotFound(new { error = "Report not found." }));
app.MapPost("/api/reports", (CreateReportRequest request, ReportStore store) =>
{
    if (string.IsNullOrWhiteSpace(request.ReporterName) || string.IsNullOrWhiteSpace(request.Location) || string.IsNullOrWhiteSpace(request.Category) || string.IsNullOrWhiteSpace(request.Description))
        return Results.BadRequest(new { error = "Name, location, category and description are required." });
    var report = new WasteReport { Id = $"EF-{DateTime.UtcNow:yyMMdd}-{Guid.NewGuid().ToString("N")[..5].ToUpper()}", ReporterName = request.ReporterName.Trim(), Location = request.Location, Category = request.Category, Description = request.Description.Trim(), Date = DateTime.Now.ToString("dd MMM yyyy, HH:mm"), Status = "Pending", ImageName = request.ImageName };
    store.InsertEnd(report);
    return Results.Created($"/api/reports/{report.Id}", report);
});
app.MapPatch("/api/reports/{id}/status", (string id, UpdateStatusRequest request, ReportStore store) => store.UpdateStatus(id, request.Status) ? Results.Ok(store.Find(id)) : Results.NotFound(new { error = "Report not found or invalid status." }));
app.MapDelete("/api/reports/{id}", (string id, ReportStore store) => store.Delete(id) ? Results.NoContent() : Results.NotFound(new { error = "Report not found." }));
app.MapGet("/api/reports/traverse/{direction}", (string direction, ReportStore store) => direction.ToLower() switch { "forward" => Results.Ok(store.Forward()), "backward" => Results.Ok(store.Backward()), _ => Results.BadRequest(new { error = "Direction must be forward or backward." }) });
app.MapGet("/api/collections", (CollectionStore store) => Results.Ok(store.All()));
app.MapPost("/api/collections/vehicles", (Vehicle vehicle, CollectionStore store) => { if (string.IsNullOrWhiteSpace(vehicle.Name)) return Results.BadRequest(new { error = "Vehicle name is required." }); vehicle.Id = $"VH-{Guid.NewGuid().ToString("N")[..5].ToUpper()}"; store.AddVehicle(vehicle); return Results.Ok(vehicle); });
app.MapPost("/api/collections/teams", (Team team, CollectionStore store) => { if (string.IsNullOrWhiteSpace(team.Name)) return Results.BadRequest(new { error = "Team name is required." }); team.Id = $"TM-{Guid.NewGuid().ToString("N")[..5].ToUpper()}"; store.AddTeam(team); return Results.Ok(team); });
app.MapPost("/api/collections/assign", (AssignRequest request, ReportStore reports, CollectionStore collections) => { var report = reports.Find(request.ReportId); if (report is null) return Results.NotFound(new { error = "Report not found." }); if (!collections.HasTeam(request.TeamId)) return Results.BadRequest(new { error = "Select a valid collection team." }); reports.UpdateStatus(request.ReportId, "Assigned"); return Results.Ok(new { message = "Collection assigned.", report = reports.Find(request.ReportId) }); });
app.MapGet("/api/analytics", (ReportStore store, CollectionStore collections) => { var all = store.All(); return Results.Ok(new { total = all.Count, pending = all.Count(r => r.Status == "Pending"), assigned = all.Count(r => r.Status == "Assigned"), resolved = all.Count(r => r.Status == "Resolved"), vehicles = collections.All().Vehicles.Count, byCommunity = all.GroupBy(r => r.Location).Select(g => new { name = g.Key, count = g.Count() }), byCategory = all.GroupBy(r => r.Category).Select(g => new { name = g.Key, count = g.Count() }) }); });
app.MapFallbackToFile("index.html");
app.Run();
