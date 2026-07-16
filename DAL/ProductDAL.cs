using E_commerce.BAL;
using E_commerce.Models.Product;
using System.Data;
using System.Data.SqlClient;

namespace E_commerce.DAL
{
    public class ProductDAL
    {
        public bool AddUpdateProduct(AddUpdateProductRequest ProductRequest)
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
              new SqlParameter("@Action", "Addupdate"),
              new SqlParameter("@Id", ProductRequest.Id),
              new SqlParameter("@Name", ProductRequest.Name),
              new SqlParameter("@Description", ProductRequest.Description),
              new SqlParameter("@Quantity", ProductRequest.Quantity ?? 0),
              new SqlParameter("@Price", ProductRequest.Price ?? 0),
              new SqlParameter("@Taxes", ProductRequest.Taxes ?? 0),
              new SqlParameter("@Size", ProductRequest.Size ?? (object)DBNull.Value),
              new SqlParameter("@Tag", ProductRequest.Tag ?? (object)DBNull.Value),
              new SqlParameter("@Category", ProductRequest.Category),
              new SqlParameter("@Brand", ProductRequest.Brand),
              new SqlParameter("@UOM", ProductRequest.UOM),
              new SqlParameter("@Image", ProductRequest.Image ?? (object)DBNull.Value),
            };
            return DataHelper.ExecuteNonQuery("SP_Products", CommandType.StoredProcedure, parameters);
        }

        public bool DeleteProduct(int Id)
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Action", "Delete"),
                new SqlParameter("@Id", Id)
            };
            return DataHelper.ExecuteNonQuery("SP_Products", CommandType.StoredProcedure, parameters);
        }

        public DataTable GetAll()
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Action", "GetAll")
            };
            return DataHelper.ExecuteParameterizedDataTableCommand("SP_Products", CommandType.StoredProcedure, parameters);
        }

        public DataTable GetProductById(int Id)
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Action", "GetByID"),
                new SqlParameter("@Id", Id)
            };
            return DataHelper.ExecuteParameterizedDataTableCommand("SP_Products", CommandType.StoredProcedure, parameters);
        }

        public bool ToggleProduct(int Id)
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Action", "Toggle"),
                new SqlParameter("@Id", Id)
            };
            return DataHelper.ExecuteNonQuery("SP_Products", CommandType.StoredProcedure, parameters);
        }

        public DataTable GetProductByCategoryId(int Id)
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Action", "GetProductByCategoryId"),
                new SqlParameter("@Category",  Id),
            };
            return DataHelper.ExecuteParameterizedDataTableCommand("SP_Products", CommandType.StoredProcedure, parameters);
        }

        public DataTable GetProductByBrandId(int Id)
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Action", "GetProductByBrandId"),
                new SqlParameter("@Brand",  Id),
            };
            return DataHelper.ExecuteParameterizedDataTableCommand("SP_Products", CommandType.StoredProcedure, parameters);
        }

        public DataTable GetTrending()
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
             new SqlParameter("@Action", "GetTrending")
            };
            return DataHelper.ExecuteParameterizedDataTableCommand("SP_Products", CommandType.StoredProcedure, parameters);
        }
    }
}


