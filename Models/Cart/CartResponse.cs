namespace E_commerce.Models.Cart
{
    public class CartResponse
    {
        public int Id { get; set; }
        public int products_id { get; set; }
        public int Usermaster_Id { get; set; }
        public  bool IsActive { get; set; }
        public bool  IsDelete { get; set; }
        public string CreatedDate { get; set; }
        public string UpdatedDate { get; set; }
        public  int Quantity  { get; set; }
        public bool IsOrdered { get; set; }
        public string? Name { get; set; }
        public decimal? Price { get; set; }
        public string? Description { get; set; }
        public int Stock { get; set; }
        public string? Image { get; set; }
    }
}
