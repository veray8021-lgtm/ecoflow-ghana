namespace EcoFlowGhana.Models;
public sealed class Vehicle { public string Id { get; set; } = ""; public string Name { get; set; } = ""; public string Plate { get; set; } = ""; public string Type { get; set; } = "Compactor"; public string Status { get; set; } = "Available"; }
public sealed class Team { public string Id { get; set; } = ""; public string Name { get; set; } = ""; public string Lead { get; set; } = ""; public string Zone { get; set; } = "Accra"; }
public sealed class CollectionSnapshot { public List<Vehicle> Vehicles { get; set; } = []; public List<Team> Teams { get; set; } = []; }
