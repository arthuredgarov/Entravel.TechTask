using Entravel.TechTask.DataAccess;
using Entravel.TechTask.Domain;
using Microsoft.EntityFrameworkCore;

namespace Entravel.TechTask.Extensions;

internal static class OrderDbContextExtensions
{
    public static async Task SeedDataAsync(this OrderDbContext context)
    {
        if (await context.Set<InventoryItem>().AnyAsync())
            return;

        context.Set<InventoryItem>().AddRange(
            new InventoryItem("LAPTOP-001", 10),
            new InventoryItem("MOUSE-001", 50),
            new InventoryItem("KEYBOARD-001", 25));

        await context.SaveChangesAsync();
    }
}