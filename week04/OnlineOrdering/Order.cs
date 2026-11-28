using System.Collections.Generic;

public class Order
{
    private List<Product> _products;
    private Customer _customer;

    public Order(Customer customer)
    {
        _products = new List<Product>();
        _customer = customer;
    }

    public void AddProduct(Product product)
    {
        _products.Add(product);
    }

    public decimal GetTotalCost()
    {
        decimal totalCost = 0;

        foreach (Product product in _products)
        {
            totalCost += product.GetTotalCost();
        }

        if (_customer.IsInUSA())
        {
            totalCost += 5;
        }
        else
        {
            totalCost += 35;
        }

        return totalCost;
    }

    public string GetPackingLabel()
    {
        string label = "Packing Label\n";

        foreach (Product product in _products)
        {
            label += product.GetName() + " (" + product.GetProductId() + ")\n";
        }

        return label;
    }

    public string GetShippingLabel()
    {
        return "Shipping Label\n" + _customer.GetName() + "\n" +
            _customer.GetAddress().GetFullAddress();
    }
}