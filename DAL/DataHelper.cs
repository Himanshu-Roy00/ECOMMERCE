using System.Data;
using System.Data.SqlClient;

namespace E_commerce.DAL
{
	public class DataHelper
	{
        static string connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=ECOMMERCE;Integrated Security=True;Connect Timeout=30;TrustServerCertificate=True;";

        public static DataTable ExecuteCommand(string Command, CommandType commandType)
		{
			DataTable table = null;
			using (SqlConnection con = new SqlConnection(connectionString))
			{
				using (SqlCommand cmd = con.CreateCommand())
				{
					cmd.CommandTimeout = 999;
					cmd.CommandType = commandType;
					cmd.CommandText = Command;
					try
					{
						if (con.State != ConnectionState.Open)
						{
							con.Open();
						}
						using (SqlDataAdapter da = new SqlDataAdapter(cmd))
						{
							table = new DataTable();
							da.Fill(table);
						}
					}
					catch
					{
						throw;
					}
				}
			}
			return table;
		}

		public static DataTable ExecuteParameterizedDataTableCommand(string command, CommandType commandType, SqlParameter[] parameters)
		{
			DataTable table = new DataTable();
			using (SqlConnection con = new SqlConnection(connectionString))
			{
				using (SqlCommand cmd = con.CreateCommand())
				{
					cmd.CommandTimeout = 999;
					cmd.CommandText = command;
					cmd.CommandType = commandType;
					cmd.Parameters.AddRange(parameters);
					try
					{
						if (con.State != ConnectionState.Open)
						{
							con.Open();
						}
						using (SqlDataAdapter da = new SqlDataAdapter(cmd))
						{
							da.Fill(table);
						}
					}
					catch
					{
						throw; // ✅ Fix kiya
					}
				}
			}
			return table;
		}

		public static bool ExecuteNonQuery(string command, CommandType commandType, SqlParameter[] parameters)
		{
			int result = 0;
			SqlTransaction trans;
			using (SqlConnection con = new SqlConnection(connectionString))
			{
				if (con.State != ConnectionState.Open)
				{
					con.Open();
				}
				trans = con.BeginTransaction();
				using (SqlCommand cmd = con.CreateCommand())
				{
					cmd.Transaction = trans;
					cmd.CommandText = command;
					cmd.CommandType = commandType;
					cmd.Parameters.AddRange(parameters);
					try
					{
						result = cmd.ExecuteNonQuery();
						trans.Commit();
					}
					catch (Exception ex)
					{
						trans.Rollback();
						throw ex; // ✅ Fix kiya
					}
					finally
					{
						trans.Dispose();
						con.Close();
					}
				}
			}
			return (result > 0);
		}

		public static DataSet ExecuteParamerizedSelectCommands(string CommandName, CommandType cmdType, SqlParameter[] param)
		{
			DataSet ds = new DataSet();
			using (SqlConnection con = new SqlConnection(connectionString))
			{
				using (SqlCommand cmd = con.CreateCommand())
				{
					cmd.CommandTimeout = 999;
					cmd.CommandType = cmdType;
					cmd.CommandText = CommandName;
					cmd.Parameters.AddRange(param);
					try
					{
						if (con.State != ConnectionState.Open)
						{
							con.Open();
						}
						using (SqlDataAdapter da = new SqlDataAdapter(cmd))
						{
							da.Fill(ds);
						}
					}
					catch
					{
						throw;
					}
				}
			}
			return ds;
		}
	}
}