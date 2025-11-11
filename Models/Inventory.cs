using System;
using ProductAPI.Models;


public class Inventory
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public int QuantityAvailablle { get; set; }
    public DateTime LastUpdate { get; set; }

    public Product Product { get; set; }
}