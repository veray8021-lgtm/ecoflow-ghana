namespace EcoFlowGhana.Models;
public sealed class WasteReport
{
    public string Id { get; set; } = "";
    public string ReporterName { get; set; } = "";
    public string Location { get; set; } = "";
    public string Category { get; set; } = "";
    public string Description { get; set; } = "";
    public string Date { get; set; } = "";
    public string Status { get; set; } = "Pending";
    public string? ImageName { get; set; }
}
public sealed record CreateReportRequest(string ReporterName, string Location, string Category, string Description, string? ImageName);
public sealed record UpdateStatusRequest(string Status);
public sealed record AssignRequest(string ReportId, string TeamId);
