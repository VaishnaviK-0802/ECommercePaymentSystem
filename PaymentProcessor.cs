using System;
using System.Collections.Generic;
using System.Text;


namespace ECommercePaymentSystem
{
    public abstract class PaymentProcessor
    {
        protected decimal Amount { get; set; }

        public PaymentProcessor(decimal amount)
        {
            Amount = amount;
        }

        public abstract void ProcessPayment();

        public void PrintReceipt()
        {
            Console.WriteLine($"Payment Amount: {Amount}");
        }
    }
}
