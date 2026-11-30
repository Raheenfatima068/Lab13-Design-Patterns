# Lab 13 - Singleton and Facade Design Patterns (C#)

**Course:** Software Modeling Technologies (SMT)
**Project type:** C# Console Application (.NET 10, Visual Studio)

## Patterns implemented

### 1. Singleton (Creational) - App Settings
`Singleton/AppSettings.cs` - private constructor, static instance and a public `GetInstance()` method. Every module changes the same settings object, so all values end up in one place.

### 2. Facade (Structural) - Online Order
`Facade/` - subsystem classes `InventorySystem`, `PaymentSystem`, `ShippingSystem` and `NotificationSystem`, plus `OnlineOrderFacade`, which gives the client one simple method: `PlaceOrder()`.

## Expected output

```
========== SINGLETON DESIGN PATTERN ==========
Settings loaded.
Total settings: 2
[Store] Campus Bookshop
[Currency] PKR
Are both references the same object? True

========== FACADE DESIGN PATTERN ==========
Data Structures Book is in stock.
Payment of 1500 PKR received.
Delivery arranged.
Confirmation message sent.

Press Enter to exit...
```

## How to run
Open `Lab13_DesignPatterns.sln` in Visual Studio and press **F5** (or Ctrl + F5).
