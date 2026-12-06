using System;

public class PaymentProcessor
{
    public bool ProcessPayment(decimal totalCost, decimal paymentAmount)
    {
        if (paymentAmount < totalCost)
        {
            Console.WriteLine("Payment Failed: Insufficient funds provided by customer.");
            return false;
        }

        decimal change = paymentAmount - totalCost;
        Console.WriteLine($"Payment Successful! Total Cost: {totalCost:C}, Change Returned: {change:C}");
        return true;
    }
}