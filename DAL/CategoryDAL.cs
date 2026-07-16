using System.Data;
using System.Data.SqlClient;
using E_commerce.Models.Category;

namespace E_commerce.DAL
{
	public class CategoryDAL
	{   
		public bool AddUpdateCategory(AddUpdateCategoryRequest CategoryRequest)
		{
			SqlParameter[] parameters = new SqlParameter[]
			{
		      new SqlParameter("@Action", "Addupdate"),
		      new SqlParameter("@Id",CategoryRequest.Id),
		      new SqlParameter("@Name",CategoryRequest.Name),
		      new SqlParameter("@Discription", CategoryRequest.Discription),
              new SqlParameter("@Image", CategoryRequest.Image ?? "")
            };
			return DataHelper.ExecuteNonQuery("sp_category", CommandType.StoredProcedure, parameters);
		}

		public bool DeleteCategory(int Id)
		{
			SqlParameter[] parameters = new SqlParameter[]
			{
		new SqlParameter("@Action", "Delete"),
		new SqlParameter("@Id", Id)
			};

			return DataHelper.ExecuteNonQuery("sp_category", CommandType.StoredProcedure, parameters);
		}

		public DataTable GetCategoryAll()
		{
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Action", "GetAll")
			};

			return DataHelper.ExecuteParameterizedDataTableCommand("sp_category", CommandType.StoredProcedure, parameters);
		}

		public DataTable GetCategoryById(int Id)
		{
			SqlParameter[] parameters = new SqlParameter[]
			{
		new SqlParameter("@Action", "GetByID"),
		new SqlParameter("@Id", Id)
			};

			return DataHelper.ExecuteParameterizedDataTableCommand("sp_category", CommandType.StoredProcedure, parameters);
		}

		public bool ToggleCategory(int Id)
		{
			SqlParameter[] parameters = new SqlParameter[]
			{
		new SqlParameter("@Action", "Toggle"),
		new SqlParameter("@Id", Id)
			};

			return DataHelper.ExecuteNonQuery("sp_category", CommandType.StoredProcedure, parameters);
		}
	}
}


