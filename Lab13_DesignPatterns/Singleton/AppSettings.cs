using System;
using System.Collections.Generic;

namespace Lab13_DesignPatterns.Singleton
{
    // Singleton Design Pattern (Creational)
    // One shared settings object is used by the whole application.
    public class AppSettings
    {
        // 1. Static instance - shared by the whole class
        private static AppSettings? instance;

        // Lock object keeps the Singleton safe when multiple threads call GetInstance()
        private static readonly object padlock = new object();

        private readonly Dictionary<string, string> settings = new Dictionary<string, string>();

        // 2. Private constructor - "new AppSettings()" is not possible outside this class
        private AppSettings()
        {
            Console.WriteLine("Settings loaded.");
        }

        // 3. Public static method - global access point to the single instance
        public static AppSettings GetInstance()
        {
            lock (padlock)
            {
                if (instance == null)
                {
                    instance = new AppSettings();
                }
                return instance;
            }
        }

        public void Set(string key, string value)
        {
            settings[key] = value;
        }

        public void ShowSettings()
        {
            Console.WriteLine($"Total settings: {settings.Count}");
            foreach (KeyValuePair<string, string> item in settings)
            {
                Console.WriteLine($"[{item.Key}] {item.Value}");
            }
        }
    }
}
