namespace Entravel.TechTask.Domain;

public sealed class InventoryItem
{
    public InventoryItem(string productSku, int availableQuantity)
    {
        ProductSku = productSku;
        AvailableQuantity = availableQuantity;
    }

    private InventoryItem(Guid id, string productSku, int availableQuantity)
    {
        Id = id;
        ProductSku = productSku;
        AvailableQuantity = availableQuantity;
    }

    public Guid Id { get; }

    public string ProductSku { get; }

    public int AvailableQuantity { get; set; }
}