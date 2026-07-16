namespace E_commerce.Models.Product
{
    public class AddUpdateProductRequest
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public int? Quantity { get; set; }
        public decimal? Price { get; set; }
        public decimal? Taxes { get; set; }
        public string? Size { get; set; }
        public string? Tag { get; set; }
        public int Category { get; set; }
        public int Brand { get; set; }
        public int UOM { get; set; }
        public string? Image { get; set; }
        public IFormFile? ImageFile { get; set; }
    }
}