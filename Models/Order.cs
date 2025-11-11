using System;
using System.Collections.Generic;
using ProductAPI.Models;


public class Order
{
    public int Id { get; set; }
    public int AccountId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime RentalStart { get; set; }
    public DateTime RentalEnd { get; set; }
    public string Status { get; set; }

    public Account Account { get; set; }
    public List<OrderItem> Items { get; set; }
    public Payment Payment { get; set; }
}