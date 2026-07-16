namespace E_commerce.Models.Product
{
    public class ProductResponse
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? CreatedDate { get; set; }
        public string? UpdatedDate { get; set; }

        // ID fields - int
        public int Brand { get; set; }
        public int Category { get; set; }
        public int UOM { get; set; }

        // Name fields - string
        public string? BrandName { get; set; }
        public string? CategoryName { get; set; }
        public string? UOMName { get; set; }

        public string? Size { get; set; }
        public string? Tag { get; set; }
        public decimal? Price { get; set; }
        public decimal? Taxes { get; set; }
        public int Quantity { get; set; }
        public int UpdatedBy { get; set; }
        public int IsActive { get; set; }
        public int IsDeleted { get; set; }
        public string? Image { get; set; }
    }
}