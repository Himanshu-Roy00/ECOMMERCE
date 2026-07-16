using System.Data;
using System.Data.SqlClient;
using E_commerce.Models.Auth;

namespace E_commerce.DAL
{
	public class AuthDAl
	{
		public DataTable Login(LoginRequest login)
		{
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter ("@Action" , "Login"),
				new SqlParameter ("@Email" , login.Email),
				new SqlParameter ("@Password" , login.Password),
			};

			return DataHelper.ExecuteParameterizedDataTableCommand("SP_Auth", CommandType.StoredProcedure, parameters);
		}

        public DataTable Register(RegisterRequest register)
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Name", register.Name),
                new SqlParameter("@Email", register.Email),
                new SqlParameter("@Address", register.Address),
                new SqlParameter("@MobileNo", register.MobileNo),
                new SqlParameter("@Password", register.Password),
                new SqlParameter("@RoleID", register.RoleID),
            };

            return DataHelper.ExecuteParameterizedDataTableCommand("SP_Register", CommandType.StoredProcedure, parameters);
        }
    }
}
