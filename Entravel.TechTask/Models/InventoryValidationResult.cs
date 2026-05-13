namespace Entravel.TechTask.Models;

public sealed record InventoryValidationResult(Dictionary<string, string[]> Errors);