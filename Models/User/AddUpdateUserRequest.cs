using System.Security;

namespace E_commerce.Models.User
{
    public class AddUpdateUserRequest
    {
        public int Id { get; set; }
        public int RoleID { get; set; }
        public string? Name { get; set; }
        public string? Email { get; set; }
        public string? Password { get; set; }
        public string? Address { get; set; }
        public string? MobileNo { get; set; }
        public string? CreatedDate { get; set; }
        public string? UpdatedDate { get; set; }

    }
}
