using System;

namespace Lab13_DesignPatterns.Singleton
{
    public static class SingletonDemo
    {
        public static void Run()
        {
            Console.WriteLine("========== SINGLETON DESIGN PATTERN ==========");

            // Store module gets the settings
            AppSettings storeSettings = AppSettings.GetInstance();
            storeSettings.Set("Store", "Campus Bookshop");

            // Billing module gets the settings too
            AppSettings billingSettings = AppSettings.GetInstance();
            billingSettings.Set("Currency", "PKR");

            // Both modules changed the same object, so one list shows everything
            storeSettings.ShowSettings();

            Console.WriteLine("Are both references the same object? " + ReferenceEquals(storeSettings, billingSettings));
            Console.WriteLine();
        }
    }
}
