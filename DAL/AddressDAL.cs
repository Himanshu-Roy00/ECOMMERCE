using E_commerce.Models.Address;
using E_commerce.Models.Cart;
using System.Data;
using System.Data.SqlClient;

namespace E_commerce.DAL
{
    public class AddressDAL
    {
        public bool AddUpdate(AddressRequest addressRequest)
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
               new SqlParameter("@Action",       "Addupdate"),
               new SqlParameter("@Id",           addressRequest.Id),
               new SqlParameter("@Usermaster_Id", addressRequest.Usermaster_Id),
               new SqlParameter("@address",      addressRequest.Address),
               new SqlParameter("@city",         addressRequest.City),
               new SqlParameter("@state",        addressRequest.State),
               new SqlParameter("@phone",        addressRequest.Phone),
               new SqlParameter("@landmark",     addressRequest.Landmark),
               new SqlParameter("@pincode",      addressRequest.Pincode),
               new SqlParameter("@IsActive",     addressRequest.IsActive),
            };
            return DataHelper.ExecuteNonQuery("Sp_Address", CommandType.StoredProcedure, parameters);
        }

        public bool Delete(int Id)
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Action", "Delete"),
                new SqlParameter("@Id", Id)
            };
            return DataHelper.ExecuteNonQuery("Sp_Address", CommandType.StoredProcedure, parameters);
        }

        public DataTable GetAll(int Usermaster_Id)
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Action", "GetAll"),
                new SqlParameter("@Usermaster_Id", Usermaster_Id)
            };
            return DataHelper.ExecuteParameterizedDataTableCommand("Sp_Address", CommandType.StoredProcedure, parameters);
        }


        public DataTable GetByID(int Id)
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Action", "GetByID"),
                new SqlParameter("@Id", Id)
            };
            return DataHelper.ExecuteParameterizedDataTableCommand("Sp_Address", CommandType.StoredProcedure, parameters);
        }
    }
}
