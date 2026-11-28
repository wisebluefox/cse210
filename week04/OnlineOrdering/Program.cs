using System;

class Program
{
    static void Main(string[] args)
    {
        Address address1 = new Address(
            "123 Oak Street", "Denver", "Colorado", "USA");
        Customer customer1 = new Customer("Jordan Lee", address1);
        Order order1 = new Order(customer1);

        order1.AddProduct(new Product("Water Bottle", "WB-100", 12.50m, 2));
        order1.AddProduct(new Product("Notebook", "NB-205", 4.25m, 3));

        Address address2 = new Address(
            "1234 Thornydale Rd", "Tucson", "Arizona", "USA");
        Customer customer2 = new Customer("Taylor Chen", address2);
        Order order2 = new Order(customer2);

        order2.AddProduct(new Product("Backpack", "BP-310", 39.99m, 1));
        order2.AddProduct(new Product("Travel Mug", "TM-415", 16.75m, 2));
        order2.AddProduct(new Product("Pen Set", "PS-520", 7.50m, 2));

        Console.WriteLine("ORDER 1");
        Console.WriteLine(order1.GetPackingLabel());
        Console.WriteLine(order1.GetShippingLabel());
        Console.WriteLine("Total cost: $" + order1.GetTotalCost());
        Console.WriteLine();

        Console.WriteLine("ORDER 2");
        Console.WriteLine(order2.GetPackingLabel());
        Console.WriteLine(order2.GetShippingLabel());
        Console.WriteLine("Total cost: $" + order2.GetTotalCost());
    }
}