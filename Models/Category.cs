using System.Collections.Generic;
using ProductAPI.Models;

public class Category
{
    public int Id { get; set; } 
    public string Name { get; set; }

    public List<Product> Products { get; set; }
}