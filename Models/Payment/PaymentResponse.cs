namespace E_commerce.Models.Payment
{
    public class PaymentResponse
    {
        public int Id { get; set; }
        public int Usermaster_Id { get; set; }
        public int products_id { get; set; }
        public decimal TotalPayment { get; set; }
        public string? Method { get; set; }
        public bool IsActive { get; set; }
        public bool IsDelete { get; set; }
        public string? CreatedDate { get; set; }
        public string? UpdatedDate { get; set; }
    }
}
