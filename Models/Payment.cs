using System;
using ProductAPI.Models;


public class Payment
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public DateTime PaidAt { get; set; }
    public string Method { get; set; } 
    public decimal TotalAmount { get; set; }
    public bool IsPaidn { get; set; }

    public Order Order { get; set; }
}