using System;
using Question5_InventoryLogger.Models;
using Question5_InventoryLogger.Logger;

namespace Question5_InventoryLogger
{
    public class InventoryApp
    {
        private InventoryLogger<InventoryItem> _logger;

        public InventoryApp()
        {
            _logger = new InventoryLogger<InventoryItem>("inventory.json");
        }

        public void SeedSampleData()
        {
            _logger.Add(new InventoryItem(1, "USB Keyboard", 15, DateTime.Now));
            _logger.Add(new InventoryItem(2, "HDMI Cable", 30, DateTime.Now));
            _logger.Add(new InventoryItem(3, "SSD 512GB", 8, DateTime.Now));
            _logger.Add(new InventoryItem(4, "Wireless Mouse", 20, DateTime.Now));
        }

        public void SaveData() => _logger.SaveToFile();

        public void LoadData() => _logger.LoadFromFile();

        public void PrintAllItems()
        {
            Console.WriteLine("=== Inventory Items ===");
            foreach (var item in _logger.GetAll())
                Console.WriteLine(item);
        }

        public static void Main()
        {
            var app = new InventoryApp();
            app.SeedSampleData();
            app.SaveData();

            // Simulate a new session by creating a new app (fresh logger)
            app = new InventoryApp();
            app.LoadData();
            app.PrintAllItems();
        }
    }
}
