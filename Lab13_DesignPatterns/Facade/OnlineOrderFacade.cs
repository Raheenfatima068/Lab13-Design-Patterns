namespace Lab13_DesignPatterns.Facade
{
    // Facade Class (Structural pattern)
    // Hides four order subsystems behind one simple method.
    public class OnlineOrderFacade
    {
        private readonly InventorySystem inventory = new InventorySystem();
        private readonly PaymentSystem payment = new PaymentSystem();
        private readonly ShippingSystem shipping = new ShippingSystem();
        private readonly NotificationSystem notification = new NotificationSystem();

        public void PlaceOrder(string item, int amount)
        {
            inventory.CheckStock(item);
            payment.ProcessPayment(amount);
            shipping.ArrangeDelivery();
            notification.SendConfirmation();
        }
    }
}
