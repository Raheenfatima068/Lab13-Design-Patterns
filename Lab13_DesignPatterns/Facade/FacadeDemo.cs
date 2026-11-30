using System;

namespace Lab13_DesignPatterns.Facade
{
    public static class FacadeDemo
    {
        public static void Run()
        {
            Console.WriteLine("========== FACADE DESIGN PATTERN ==========");

            // The client only talks to the Facade - one object, one method call
            OnlineOrderFacade order = new OnlineOrderFacade();
            order.PlaceOrder("Data Structures Book", 1500);

            Console.WriteLine();
        }
    }
}
