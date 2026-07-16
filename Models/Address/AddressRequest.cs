namespace E_commerce.Models.Address
{
    public class AddressRequest
    {
        public int Usermaster_Id { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? Phone { get; set; }
        public string? Landmark { get; set; }
        public string? Pincode { get; set; }
        public string? State { get; set; }
        public int Id { get; set; }
        public string? CreatedDate { get; set; }
        public string? UpdatedDate { get; set; }
        public bool IsActive { get; set; }
        public bool IsDelete { get; set; }
        public int products_id { get; set; }
        public decimal TotalPayment { get; set; }
        public string? Name { get; set; }
        public string? ProductName { get; set; }
    }
}
