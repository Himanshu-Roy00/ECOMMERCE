using System.Data;
using System.Data.SqlClient;
using E_commerce.Models.UOM;

namespace E_commerce.DAL
{
	public class UOMDAL
	{
		public bool AddUpdateUOM(AddUpdateUOMRequest UOMRequest)
		{
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Action", "Addupdate"),
				new SqlParameter("@Id", UOMRequest.Id),
				new SqlParameter("@Name", UOMRequest.Name),
				new SqlParameter("@Discription", UOMRequest.Discription),
			};
			return DataHelper.ExecuteNonQuery("sp_uom", CommandType.StoredProcedure, parameters);
		}

		public bool DeleteUOM(int Id)
		{
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Action", "Delete"),
				new SqlParameter("@Id", Id)
			};
			return DataHelper.ExecuteNonQuery("sp_uom", CommandType.StoredProcedure, parameters);
		}

		public DataTable GetAll()
		{
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Action", "GetAll")
			};
			return DataHelper.ExecuteParameterizedDataTableCommand("sp_uom", CommandType.StoredProcedure, parameters);
		}

		public DataTable GetUOMById(int Id)
		{
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Action", "GetByID"),
				new SqlParameter("@Id", Id)
			};
			return DataHelper.ExecuteParameterizedDataTableCommand("sp_uom", CommandType.StoredProcedure, parameters);
		}

		public bool ToggleUOM(int Id)
		{
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Action", "Toggle"),
				new SqlParameter("@Id", Id)
			};
			return DataHelper.ExecuteNonQuery("sp_uom", CommandType.StoredProcedure, parameters);
		}
	}
}