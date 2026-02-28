namespace WepApi.Dtos.Products
{
    public class ProductUpdateDto
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public int? Count{ get; set; }
        public decimal? Price { get; set; }
        public int? CategoryId{ get; set; }
    }
}
