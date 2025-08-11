namespace TiffingerThielTestapp.Database
{
    public class Product
    {
        public int ProductId { get; set; }
        public string ApiId { get; set; } 
        public string Name { get; set; }
        public ICollection<ProductAttribute> Attributes { get; set; } = new List<ProductAttribute>();
    }
}
