using JaffarisKlädsButik.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JaffarisKlädsButik.Helpers;

public class Cart
{
    public List<CartItem> Items { get; set; } = new List<CartItem>();
    public int TotalItems => Items.Sum(i => i.Quantity);
    public decimal ShippingCost { get; set; } = 0;

    // Denna metod räknar ut det totala priset
    public decimal GetTotal()
    {
        decimal itemsTotal = Items.Sum(i => i.Product.Price * i.Quantity);
        return itemsTotal + ShippingCost;
    }
    public decimal TotalPrice => GetTotal();

    // Lägg till produkt (öka antal om den redan finns)
    public void AddProduct(Product p)
    {
        var existing = Items.FirstOrDefault(i => i.Product.ProductId == p.ProductId);
        if (existing != null)
        {
            existing.Quantity++;
        }
        else
        {
            Items.Add(new CartItem { Product = p, Quantity = 1 });
        }
    }

    // Ta bort en produkt helt
    public void RemoveProduct(int id) => Items.RemoveAll(i => i.Product.ProductId == id);

    // Töm korgen
    public void Clear()
    {
        Items.Clear();
        ShippingCost = 0; // Nollställ även frakten vid utcheckning!
    }
}