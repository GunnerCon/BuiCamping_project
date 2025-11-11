public class ProductCreateRequest
{
    public string Name { set; get; }
    public string Description { set; get; }
    public decimal PricePerDay { set; get; }
    public string ImageUrl { set; get; }
    public int CategoryId { set; get; }
}
