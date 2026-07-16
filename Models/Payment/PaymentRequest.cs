namespace E_commerce.Models.Payment
{
    public class PaymentRequest
    {
        public int Id { get; set; }
        public int Usermaster_Id { get; set; }
        public int products_id { get; set; }
        public decimal TotalPayment { get; set; }
        public string? Method { get; set; }
        public bool IsActive { get; set; }
        public string? ProductName { get; set; }
        public string? PaymentMode { get; set; }
        public string?  Address { get; set; }
    }
}
