using System.Text.Json;
using EcoFlowGhana.DataStructures;
using EcoFlowGhana.Models;

namespace EcoFlowGhana.Services;
public sealed class ReportStore
{
    private readonly DoublyLinkedList<WasteReport> _list = new();
    private readonly string _path;
    private readonly object _gate = new();
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };
    public ReportStore(IWebHostEnvironment env) { var dir = Path.Combine(env.ContentRootPath, "Data"); Directory.CreateDirectory(dir); _path = Path.Combine(dir, "reports.json"); if (File.Exists(_path)) { try { foreach (var r in JsonSerializer.Deserialize<List<WasteReport>>(File.ReadAllText(_path)) ?? []) _list.InsertEnd(r); } catch { Seed(); } } else Seed(); }
    private void Seed() { var samples = new[] { new WasteReport { Id="EF-261202-10001", ReporterName="Ama Mensah", Location="Kasoa", Category="Plastic", Description="Overflowing public bin beside the market entrance.", Date=DateTime.Now.AddHours(-2).ToString("dd MMM yyyy, HH:mm"), Status="Pending" }, new WasteReport { Id="EF-261202-10002", ReporterName="Kofi Arthur", Location="Tema", Category="Organic", Description="Food waste accumulation near the lorry station.", Date=DateTime.Now.AddHours(-5).ToString("dd MMM yyyy, HH:mm"), Status="Assigned" }, new WasteReport { Id="EF-261201-10003", ReporterName="Esi Ofori", Location="Accra", Category="General", Description="Illegal dumping along the roadside.", Date=DateTime.Now.AddDays(-1).ToString("dd MMM yyyy, HH:mm"), Status="Resolved" }, new WasteReport { Id="EF-261201-10004", ReporterName="Daniel Boateng", Location="Cape Coast", Category="Metal", Description="Scrap metal and mixed refuse require collection.", Date=DateTime.Now.AddDays(-1).ToString("dd MMM yyyy, HH:mm"), Status="Assigned" }, new WasteReport { Id="EF-261201-10005", ReporterName="Adwoa Serwaa", Location="Madina", Category="Plastic", Description="Plastic bottles scattered around a drainage channel.", Date=DateTime.Now.AddDays(-1).ToString("dd MMM yyyy, HH:mm"), Status="Resolved" } }; foreach (var r in samples) _list.InsertEnd(r); Save(); }
    public List<WasteReport> All() { lock (_gate) return _list.Forward().ToList(); }
    public List<WasteReport> Forward() { lock (_gate) return _list.Forward().ToList(); }
    public List<WasteReport> Backward() { lock (_gate) return _list.Backward().ToList(); }
    public WasteReport? Find(string id) { lock (_gate) return _list.Find(r => r.Id.Equals(id, StringComparison.OrdinalIgnoreCase)); }
    public void InsertEnd(WasteReport report) { lock (_gate) { _list.InsertEnd(report); Save(); } }
    public bool Delete(string id) { lock (_gate) { var ok = _list.Delete(r => r.Id.Equals(id, StringComparison.OrdinalIgnoreCase)); if (ok) Save(); return ok; } }
    public bool UpdateStatus(string id, string status) { if (!new[] { "Pending", "Assigned", "Resolved" }.Contains(status)) return false; lock (_gate) { var ok = _list.Update(r => r.Id.Equals(id, StringComparison.OrdinalIgnoreCase), r => r.Status = status); if (ok) Save(); return ok; } }
    private void Save() => File.WriteAllText(_path, JsonSerializer.Serialize(_list.Forward(), JsonOptions));
}
