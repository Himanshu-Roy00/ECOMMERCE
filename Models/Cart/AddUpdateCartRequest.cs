namespace E_commerce.Models.Cart
{
    public class AddUpdateCartRequest
    {
        public int products_id { get; set; }
        public int Usermaster_Id { get; set; }
        public int Id { get; set; }
        public int Quantity { get; set; } = 1;
        public bool IsOrdered { get; set; }
    }
}
