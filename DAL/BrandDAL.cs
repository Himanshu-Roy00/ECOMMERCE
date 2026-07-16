using System.Data;
using System.Data.SqlClient;
using E_commerce.Models.Brand;

namespace E_commerce.DAL
{
	public class BrandDAL
	{
		public bool AddUpdateBrand(AddUpdateBrandRequest BrandRequest)
		{
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Action", "Addupdate"),
				new SqlParameter("@Id", BrandRequest.Id),
				new SqlParameter("@Name", BrandRequest.Name),
				new SqlParameter("@Discription", BrandRequest.Discription),
			};
			return DataHelper.ExecuteNonQuery("sp_brand", CommandType.StoredProcedure, parameters);
		}

		public bool DeleteBrand(int Id)
		{
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Action", "Delete"),
				new SqlParameter("@Id", Id)
			};
			return DataHelper.ExecuteNonQuery("sp_brand", CommandType.StoredProcedure, parameters);
		}

		public DataTable GetBrandAll()
		{
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Action", "GetAll")
			};
			return DataHelper.ExecuteParameterizedDataTableCommand("sp_brand", CommandType.StoredProcedure, parameters);
		}

		public DataTable GetBrandById(int Id)
		{
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Action", "GetByID"),
				new SqlParameter("@Id", Id)
			};
			return DataHelper.ExecuteParameterizedDataTableCommand("sp_brand", CommandType.StoredProcedure, parameters);
		}

		public bool ToggleBrand(int Id)
		{
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Action", "Toggle"),
				new SqlParameter("@Id", Id)
			};
			return DataHelper.ExecuteNonQuery("sp_brand", CommandType.StoredProcedure, parameters);
		}
	}
}