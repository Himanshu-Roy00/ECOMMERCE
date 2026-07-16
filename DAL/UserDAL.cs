using System.Data;
using System.Data.SqlClient;
using E_commerce.Models.User;

namespace E_commerce.DAL
{
    public class UserDAL
    {
        public bool AddUpdateUser(AddUpdateUserRequest UserRequest)
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Action", "Addupdate"),
                new SqlParameter("@Id", UserRequest.Id),
                new SqlParameter("@RoleID", UserRequest.RoleID),
                new SqlParameter("@Name", UserRequest.Name),
                new SqlParameter("@Email", UserRequest.Email),
                new SqlParameter("@Password", UserRequest.Password),
                new SqlParameter("@Address", UserRequest.Address),
                new SqlParameter("@MobileNo", UserRequest.MobileNo),
                new SqlParameter("@CreatedDate", 0),
                new SqlParameter("@UpdatedDate", 0),
            };
            return DataHelper.ExecuteNonQuery("usp_User", CommandType.StoredProcedure, parameters);
        }

        public bool DeleteUser(int Id)
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Action", "Delete"),
                new SqlParameter("@Id", Id)
            };
            return DataHelper.ExecuteNonQuery("usp_User", CommandType.StoredProcedure, parameters);
        }

        public DataTable GetAll()
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Action", "GetAll")
            };
            return DataHelper.ExecuteParameterizedDataTableCommand("usp_User", CommandType.StoredProcedure, parameters);
        }

        public DataTable GetUserById(int Id)
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Action", "GetByID"),
                new SqlParameter("@Id", Id)
            };
            return DataHelper.ExecuteParameterizedDataTableCommand("usp_User", CommandType.StoredProcedure, parameters);
        }

        public bool ToggleUser(int Id)
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Action", "Toggle"),
                new SqlParameter("@Id", Id)
            };
            return DataHelper.ExecuteNonQuery("usp_User", CommandType.StoredProcedure, parameters);
        }
    }
}