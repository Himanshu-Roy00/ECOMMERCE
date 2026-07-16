using System.Data;
using E_commerce.DAL;
using E_commerce.Models.User;

namespace E_commerce.BAL
{
	public class UserBAL
	{

		private readonly UserDAL userDAL;
		public UserBAL(UserDAL userDAL)
		{
			this.userDAL = userDAL;
		}

		public CommonResponse<UserResponse> GetAll()
		{
			CommonResponse<UserResponse> response = new CommonResponse<UserResponse>();
			try
			{
				DataTable dt = userDAL.GetAll();
				if (dt.Rows.Count > 0)
				{
					List<UserResponse> userList = new List<UserResponse>();
					foreach (DataRow dr in dt.Rows)
					{
						UserResponse user = new UserResponse
						{
                            Id = Convert.ToInt32(dr["Id"]),
                            Name = dr["Name"].ToString(),
                            Email = dr["Email"].ToString(),
                            MobileNo = dr["MobileNo"].ToString(),
                            Address = dr["Address"].ToString(),
                            RoleID = Convert.ToInt32(dr["RoleID"]),  // ✅ NAYA ADD KIYA
                            RoleName = dr["RoleName"].ToString(),
                            IsActive = Convert.ToInt32(dr["IsActive"]),
                            CreatedDate = dr["CreatedDate"].ToString() ?? "",
                            UpdatedDate = dr["UpdatedDate"].ToString() ?? "",

                        };
						userList.Add(user);
					}
					response.Data = userList;
					response.Message = "User List Retrieved Successfully";
					response.Status = true;
					response.Code = 1;
					return response;
				}
				else
				{
					response.Message = "No User Found";
					response.Status = false;
					response.Code = 0;
					return response;
				}
			}
			catch (Exception ex)
			{
				response.Message = $"Error retrieving User List: {ex.Message}";
				response.Status = false;
				response.Code = 0;
			}
			return response;
		}

		public CommonResponse<UserResponse> GetUserById(int Id)
		{
			CommonResponse<UserResponse> response = new CommonResponse<UserResponse>();
			try
			{
				DataTable dt = userDAL.GetUserById(Id);
				if (dt.Rows.Count > 0)
				{
					List<UserResponse> userList = new List<UserResponse>();
					foreach (DataRow dr in dt.Rows)
					{
						UserResponse user = new UserResponse
						{
                            Id = Convert.ToInt32(dr["Id"]),
                            Name = dr["Name"].ToString(),
                            Email = dr["Email"].ToString(),
                            Password = dr["Password"].ToString(),
                            MobileNo = dr["MobileNo"].ToString(),
                            Address = dr["Address"].ToString(),
                            RoleID = Convert.ToInt32(dr["RoleID"]), 
                            RoleName = dr["RoleName"].ToString(),
                            IsActive = Convert.ToInt32(dr["IsActive"]),
                            CreatedDate = dr["CreatedDate"].ToString() ?? "",
                            UpdatedDate = dr["UpdatedDate"].ToString() ?? "",
                        };
						userList.Add(user);
					}
					response.Data = userList;
					response.Message = "User Retrieved Successfully";
					response.Status = true;
					response.Code = 1;
					return response;
				}
				else
				{
					response.Message = "No User Found";
					response.Status = false;
					response.Code = 0;
					return response;
				}
			}
			catch (Exception ex)
			{
				response.Message = $"Error retrieving UOM: {ex.Message}";
				response.Status = false;
				response.Code = 0;
			}
			return response;
		}

		public CommonResponse<UserResponse> Delete(int Id)
		{
			CommonResponse<UserResponse> response = new CommonResponse<UserResponse>();
			try
			{
				bool result = userDAL.DeleteUser(Id);
				if (result == true)
				{
					response.Message = "User Deleted Successfully";
					response.Status = true;
					response.Code = 1;
					return response;
				}
				else
				{
					response.Message = "User Delete Failed";
					response.Status = false;
					response.Code = 0;
					return response;
				}
			}
			catch (Exception ex)
			{
				response.Message = $"Error deleting UOM: {ex.Message}";
				response.Status = false;
				response.Code = 0;
				return response;
			}
		}

		public CommonResponse<UserResponse> AddUpdateUser(AddUpdateUserRequest UserRequest)
		{
			CommonResponse<UserResponse> response = new CommonResponse<UserResponse>();
			try
			{
				bool result = userDAL.AddUpdateUser(UserRequest);
				if (result == true)
				{
					response.Message = "User Saved Successfully";
					response.Status = true;
					response.Code = 1;
					return response;
				}
				else
				{
					response.Message = "User Save Failed";
					response.Status = false;
					response.Code = 0;
					return response;
				}
			}
			catch (Exception ex)
			{
				response.Message = $"Error saving User: {ex.Message}";
				response.Status = false;
				response.Code = 0;
				return response;
			}
		}

		public CommonResponse<UserResponse> Toggle(int Id)
		{
			CommonResponse<UserResponse> response = new CommonResponse<UserResponse>();
			try
			{
				bool result = userDAL.ToggleUser(Id);
				if (result == true)
				{
					response.Message = "User Status Updated Successfully";
					response.Status = true;
					response.Code = 1;
					return response;
				}
				else
				{
					response.Message = "User Status Update Failed";
					response.Status = false;
					response.Code = 0;
					return response;
				}
			}
			catch (Exception ex)
			{
				response.Message = $"Error updating User Status: {ex.Message}";
				response.Status = false;
				response.Code = 0;
				return response;
			}
		}

	}
}
