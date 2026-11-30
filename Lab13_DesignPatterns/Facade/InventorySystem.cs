using System;

namespace Lab13_DesignPatterns.Facade
{
    // Subsystem 1
    public class InventorySystem
    {
        public void CheckStock(string item)
        {
            Console.WriteLine($"{item} is in stock.");
        }
    }
}
