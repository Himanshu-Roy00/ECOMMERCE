namespace E_commerce.Models.User
{
    public class UserResponse
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Email { get; set; }
        public string? Password { get; set; }   
        public string? MobileNo { get; set; }
        public string? Address { get; set; }
        public int RoleID { get; set; }         
        public string? RoleName { get; set; }
        public string? CreatedDate { get; set; }
        public string? UpdatedDate { get; set; }
        public int IsActive { get; set; }
    }
}