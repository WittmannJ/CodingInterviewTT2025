namespace TiffingerThielTestapp.Database
{
    public class ProductAttribute
    {
        public int ProductAttributeId { get; set; }
        public string Key { get; set; }
        public string Value { get; set; }

        public int ProductId { get; set; }
        public Product Product { get; set; }
    }
}
