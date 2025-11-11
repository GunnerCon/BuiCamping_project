using System;
using ProductAPI.Models;


public class Review
{
    public int id { get; set; }
    public int AccountId { get; set; }
    public int ProductId { get; set; }
    public int Rating { get; set; }
    public string Comment { get; set; }
    public DateTime CreatedAt { get; set; }

    public Account Account { get; set; }
    public Product Product { get; set; }
}
 