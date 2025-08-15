using System;

namespace Question5_InventoryLogger.Models
{
    public record InventoryItem(int Id, string Name, int Quantity, DateTime DateAdded) : IInventoryEntity;
}
