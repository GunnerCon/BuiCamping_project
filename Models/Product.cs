namespace ProductAPI.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal PricePerDay { get; set; }
        public string Description {  get; set; }
        public string ImageUrl { get; set; }
        public int CategoryId { get; set; }

        public Category Category { get; set; }
        public List<Inventory> Inventories { get; set; }
        public List<Review> Reviews { get; set; }
    }
}