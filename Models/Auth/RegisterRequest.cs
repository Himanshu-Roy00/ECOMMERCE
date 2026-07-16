namespace E_commerce.Models.Auth
{
    public class RegisterRequest
    {
        public string? Name { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
        public string? MobileNo { get; set; }
        public string? Password { get; set; }
        public int RoleID { get; set; } = 2;

    }
}
