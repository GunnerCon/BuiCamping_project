using System.Collections.Generic;
using ProductAPI.Models;


public class Cart
{
    public int Id { get; set; }
    public int AccountId { get; set; }

    public Account? Account { get; set; }
    public List<CartItem> Items { get; set; }
}