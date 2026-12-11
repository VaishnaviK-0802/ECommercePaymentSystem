using System;
using System.Collections.Generic;
using System.Text;


namespace ECommercePaymentSystem
{
    public class PayPalProcessor : PaymentProcessor
    {
        public PayPalProcessor(decimal amount) : base(amount)
        {
        }

        public override void ProcessPayment()
        {
            Console.WriteLine("PayPal Payment");
            Console.WriteLine("Checking PayPal login...");
            Console.WriteLine("PayPal authentication successful!");
            Console.WriteLine("Payment completed successfully.");
        }
    }
}

