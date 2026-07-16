using E_commerce.Models.Payment;
using System.Data;
using System.Data.SqlClient;

namespace E_commerce.DAL
{
    public class PaymentDAL
    {
        public bool AddUpdate(PaymentRequest paymentRequest)
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Action",        "Addupdate"),
                new SqlParameter("@Id",            paymentRequest.Id),
                new SqlParameter("@Usermaster_Id", paymentRequest.Usermaster_Id),
                new SqlParameter("@products_id",   paymentRequest.products_id),
                new SqlParameter("@TotalPayment",  paymentRequest.TotalPayment),
                new SqlParameter("@Method",        paymentRequest.Method        ?? (object)DBNull.Value),
                new SqlParameter("@IsActive",      paymentRequest.IsActive),
            };
            return DataHelper.ExecuteNonQuery("Sp_Payment", CommandType.StoredProcedure, parameters);
        }

        public bool Delete(int Id)
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Action", "Delete"),
                new SqlParameter("@Id",     Id)
            };
            return DataHelper.ExecuteNonQuery("Sp_Payment", CommandType.StoredProcedure, parameters);
        }

        public DataTable GetAll(int Usermaster_Id)
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Action",        "GetAll"),
                new SqlParameter("@Usermaster_Id", Usermaster_Id)
            };
            return DataHelper.ExecuteParameterizedDataTableCommand("Sp_Payment", CommandType.StoredProcedure, parameters);
        }

        public DataTable GetByID(int Id)
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Action", "GetByID"),
                new SqlParameter("@Id",     Id)
            };
            return DataHelper.ExecuteParameterizedDataTableCommand("Sp_Payment", CommandType.StoredProcedure, parameters);
        }
    }
}