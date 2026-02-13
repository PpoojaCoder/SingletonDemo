class Program
{
    static void Main()
    {
        OrderService orderService = new OrderService();
        PaymentService paymentService = new PaymentService();

        orderService.PlaceOrder();
        paymentService.MakePayment();

        Console.WriteLine("Logs written successfully");
    }
}
                          