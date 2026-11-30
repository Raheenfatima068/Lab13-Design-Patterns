using System;

namespace Lab13_DesignPatterns.Facade
{
    // Subsystem 2
    public class PaymentSystem
    {
        public void ProcessPayment(int amount)
        {
            Console.WriteLine($"Payment of {amount} PKR received.");
        }
    }
}
