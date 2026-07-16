using System.Data;
using System.Data.SqlClient;
using E_commerce.Models.Cart;

namespace E_commerce.DAL
{
    public class CartDAL
    {
        public bool AddUpdateCart(AddUpdateCartRequest cartRequest)
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Action",       "Addupdate"),
                new SqlParameter("@Id",           cartRequest.Id),           // ✅ Add kiya
                new SqlParameter("@products_id",  cartRequest.products_id),
                new SqlParameter("@Usermaster_Id",cartRequest.Usermaster_Id),
                new SqlParameter("@Quantity",     cartRequest.Quantity),     // ✅ Add kiya
                new SqlParameter("@IsOrdered",    cartRequest.IsOrdered),    // ✅ Add kiya
            };
            return DataHelper.ExecuteNonQuery("Sp_Cart", CommandType.StoredProcedure, parameters);
        }

        public bool DeleteCart(int Id)
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Action", "Delete"),
                new SqlParameter("@Id", Id)
            };
            return DataHelper.ExecuteNonQuery("Sp_Cart", CommandType.StoredProcedure, parameters);
        }

        public DataTable GetCartAll(int Usermaster_Id)
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Action",        "GetAll"),
                new SqlParameter("@Usermaster_Id", Usermaster_Id)
            };
            return DataHelper.ExecuteParameterizedDataTableCommand("Sp_Cart", CommandType.StoredProcedure, parameters);
        }

        public DataTable GetCartById(int Id)
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Action", "GetByID"),
                new SqlParameter("@Id",     Id)
            };
            return DataHelper.ExecuteParameterizedDataTableCommand("Sp_Cart", CommandType.StoredProcedure, parameters);
        }

        public bool ToggleCart(int Id)
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Action", "Toggle"),
                new SqlParameter("@Id",     Id)
            };
            return DataHelper.ExecuteNonQuery("Sp_Cart", CommandType.StoredProcedure, parameters);
        }
    }
}