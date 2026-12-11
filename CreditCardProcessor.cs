using System;
using System.Collections.Generic;
using System.Text;


namespace ECommercePaymentSystem
{
    public class CreditCardProcessor : PaymentProcessor
    {
        public CreditCardProcessor(decimal amount) : base(amount)
        {
        }

        public override void ProcessPayment()
        {
            Console.WriteLine("Credit Card Payment");
            Console.WriteLine("Validating card details...");
            Console.WriteLine("Card authorization successful!");
            Console.WriteLine("Payment completed successfully.");
        }
    }
}
