using System;

class Program
{
    static void Main()
    {
        var menu = new CoffeeShopMenu(280m, 420m);
        var system = new CoffeeShopSystem(menu, new PaymentProcessor());

        Console.WriteLine("--- Order 1: Coffee + Sandwich ---");
        system.ProcessOrder(new Order("Ali", 1, 1), 1000m);

        Console.WriteLine("\n--- Order 2: Insufficient payment ---");
        system.ProcessOrder(new Order("Sara", 2, 0), 300m);

        Console.WriteLine("\n--- Menu prices updated ---");
        menu.UpdatePrices(300m, 450m);

        Console.WriteLine("\n--- Order 3: After price update ---");
        system.ProcessOrder(new Order("Ahmed", 1, 2), 1500m);
    }
}