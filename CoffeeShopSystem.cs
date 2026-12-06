using System;

public class CoffeeShopSystem
{
    private readonly CoffeeShopMenu _menu;
    private readonly PaymentProcessor _paymentProcessor;

    public CoffeeShopSystem(CoffeeShopMenu menu, PaymentProcessor paymentProcessor)
    {
        _menu = menu;
        _paymentProcessor = paymentProcessor;
    }

    public decimal CalculateTotalCost(Order order)
    {
        decimal coffeeTotal = order.CoffeeQuantity * _menu.CoffeePrice;
        decimal sandwichTotal = order.SandwichQuantity * _menu.SandwichPrice;
        return coffeeTotal + sandwichTotal;
    }

    public bool ProcessOrder(Order order, decimal paymentAmount)
    {
        decimal totalCost = CalculateTotalCost(order);

        Console.WriteLine($"Order processed for {order.CustomerName}");
        Console.WriteLine($"Total amount to pay: {totalCost:C}");

        return _paymentProcessor.ProcessPayment(totalCost, paymentAmount);
    }
}