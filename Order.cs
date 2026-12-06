using System;

public class Order
{
    public string CustomerName { get; }
    public int CoffeeQuantity { get; }
    public int SandwichQuantity { get; }

    public Order(string customerName, int coffeeQuantity, int sandwichQuantity)
    {
        if (coffeeQuantity < 0 || sandwichQuantity < 0)
            throw new ArgumentException("Quantities cannot be negative.");
        if (coffeeQuantity == 0 && sandwichQuantity == 0)
            throw new ArgumentException("Order must contain at least one item.");

        CustomerName = customerName;
        CoffeeQuantity = coffeeQuantity;
        SandwichQuantity = sandwichQuantity;
    }
}