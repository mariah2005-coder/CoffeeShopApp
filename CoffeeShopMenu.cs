using System;

public class CoffeeShopMenu
{
    public decimal CoffeePrice { get; private set; }
    public decimal SandwichPrice { get; private set; }

    public CoffeeShopMenu(decimal coffeePrice, decimal sandwichPrice)
    {
        UpdatePrices(coffeePrice, sandwichPrice);
    }

    public void UpdatePrices(decimal newCoffeePrice, decimal newSandwichPrice)
    {
        if (newCoffeePrice < 0 || newSandwichPrice < 0)
            throw new ArgumentException("Prices cannot be negative.");

        CoffeePrice = newCoffeePrice;
        SandwichPrice = newSandwichPrice;
    }
}