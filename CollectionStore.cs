using System.Text.Json;
using EcoFlowGhana.Models;
namespace EcoFlowGhana.Services;
public sealed class CollectionStore
{
    private readonly string _path; private readonly object _gate = new(); private CollectionSnapshot _data;
    public CollectionStore(IWebHostEnvironment env) { var dir = Path.Combine(env.ContentRootPath, "Data"); Directory.CreateDirectory(dir); _path = Path.Combine(dir, "collections.json"); if (File.Exists(_path)) { try { _data = JsonSerializer.Deserialize<CollectionSnapshot>(File.ReadAllText(_path)) ?? Seed(); } catch { _data = Seed(); } } else { _data = Seed(); Save(); } }
    private static CollectionSnapshot Seed() => new() { Vehicles = [new Vehicle { Id="VH-1001", Name="Eco Truck 01", Plate="GR-4821-24", Type="Compactor", Status="On Route" }, new Vehicle { Id="VH-1002", Name="Eco Truck 02", Plate="CR-2104-25", Type="Skip Loader", Status="Available" }], Teams = [new Team { Id="TM-1001", Name="Accra North Team", Lead="Kwame Owusu", Zone="Accra" }, new Team { Id="TM-1002", Name="Kasoa Operations", Lead="Abena Asare", Zone="Kasoa" }] };
    public CollectionSnapshot All() { lock (_gate) return JsonSerializer.Deserialize<CollectionSnapshot>(JsonSerializer.Serialize(_data))!; }
    public bool HasTeam(string id) { lock (_gate) return _data.Teams.Any(t => t.Id == id); }
    public void AddVehicle(Vehicle v) { lock (_gate) { _data.Vehicles.Add(v); Save(); } }
    public void AddTeam(Team t) { lock (_gate) { _data.Teams.Add(t); Save(); } }
    private void Save() => File.WriteAllText(_path, JsonSerializer.Serialize(_data, new JsonSerializerOptions { WriteIndented = true }));
}
