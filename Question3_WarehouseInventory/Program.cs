using System;
using Question3_WarehouseInventory.Models;
using Question3_WarehouseInventory.Repository;
using Question3_WarehouseInventory.Exceptions;

namespace Question3_WarehouseInventory
{
    public class WareHouseManager
    {
        private InventoryRepository<ElectronicItem> _electronics = new InventoryRepository<ElectronicItem>();
        private InventoryRepository<GroceryItem> _groceries = new InventoryRepository<GroceryItem>();

        public void SeedData()
        {
            _electronics.AddItem(new ElectronicItem(1, "Smartphone", 10, "TechBrand", 24));
            _electronics.AddItem(new ElectronicItem(2, "Laptop", 5, "ComputeX", 12));

            _groceries.AddItem(new GroceryItem(101, "Rice 5kg", 20, DateTime.Today.AddMonths(12)));
            _groceries.AddItem(new GroceryItem(102, "Milk 1L", 50, DateTime.Today.AddDays(20)));
        }

        public void PrintAllItems<T>(InventoryRepository<T> repo) where T : IInventoryItem
        {
            foreach (var item in repo.GetAllItems())
                Console.WriteLine(item);
        }

        public void IncreaseStock<T>(InventoryRepository<T> repo, int id, int quantity) where T : IInventoryItem
        {
            try
            {
                var current = repo.GetItemById(id).Quantity;
                repo.UpdateQuantity(id, current + quantity);
                Console.WriteLine($"Stock updated for {id}. New Qty = {current + quantity}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error increasing stock: {ex.Message}");
            }
        }

        public void RemoveItemById<T>(InventoryRepository<T> repo, int id) where T : IInventoryItem
        {
            try
            {
                repo.RemoveItem(id);
                Console.WriteLine($"Removed item with ID {id}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error removing item: {ex.Message}");
            }
        }

        public static void Main()
        {
            var mgr = new WareHouseManager();
            try
            {
                mgr.SeedData();
            }
            catch (DuplicateItemException ex)
            {
                Console.WriteLine(ex.Message);
            }

            Console.WriteLine("=== Groceries ===");
            mgr.PrintAllItems(mgr._groceries);

            Console.WriteLine("=== Electronics ===");
            mgr.PrintAllItems(mgr._electronics);

            // Try to add a duplicate
            try
            {
                mgr._electronics.AddItem(new ElectronicItem(1, "Tablet", 3, "TechBrand", 18));
            }
            catch (DuplicateItemException ex)
            {
                Console.WriteLine($"Caught duplicate: {ex.Message}");
            }

            // Remove a non-existent item
            mgr.RemoveItemById(mgr._groceries, 999);

            // Update with invalid quantity
            try
            {
                mgr._groceries.UpdateQuantity(101, -5);
            }
            catch (InvalidQuantityException ex)
            {
                Console.WriteLine($"Invalid quantity: {ex.Message}");
            }
        }
    }
}
