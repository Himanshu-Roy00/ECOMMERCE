using System.Data;
using E_commerce.DAL;
using E_commerce.Models.UOM;

namespace E_commerce.BAL
{
	public class UOMBAL
	{
		private readonly UOMDAL uomDAL;
		public UOMBAL()
		{
			uomDAL = new UOMDAL();
		}

		public CommonResponse<UOMResponse> GetAll()
		{
			CommonResponse<UOMResponse> response = new CommonResponse<UOMResponse>();
			try
			{
				DataTable dt = uomDAL.GetAll();
				if (dt.Rows.Count > 0)
				{
					List<UOMResponse> uomList = new List<UOMResponse>();
					foreach (DataRow dr in dt.Rows)
					{
						UOMResponse uom = new UOMResponse
						{
							Id = Convert.ToInt32(dr["ID"]),
							Name = dr["Name"].ToString(),
							Discription = dr["Discription"].ToString() ?? "", // ✅ Yeh add karo
							CreatedDate = dr["CreatedDate"].ToString() ?? "",
							UpdatedDate = dr["UpdatedDate"].ToString() ?? "",
							IsActive = Convert.ToInt32(dr["IsActive"])

						};
						uomList.Add(uom);
					}
					response.Data = uomList;
					response.Message = "UOM List Retrieved Successfully";
					response.Status = true;
					response.Code = 1;
					return response;
				}
				else
				{
					response.Message = "No UOM Found";
					response.Status = false;
					response.Code = 0;
					return response;
				}
			}
			catch (Exception ex)
			{
				response.Message = $"Error retrieving UOM List: {ex.Message}";
				response.Status = false;
				response.Code = 0;
			}
			return response;
		}

		public CommonResponse<UOMResponse> GetUOMById(int Id)
		{
			CommonResponse<UOMResponse> response = new CommonResponse<UOMResponse>();
			try
			{
				DataTable dt = uomDAL.GetUOMById(Id);
				if (dt.Rows.Count > 0)
				{
					List<UOMResponse> uomList = new List<UOMResponse>();
					foreach (DataRow dr in dt.Rows)
					{
						UOMResponse uom = new UOMResponse
						{
							Id = Convert.ToInt32(dr["ID"]),
							Name = dr["Name"].ToString(),
							Discription = dr["Discription"].ToString() ?? "", // ✅ Yeh add karo
							CreatedDate = dr["CreatedDate"].ToString() ?? "",
							UpdatedDate = dr["UpdatedDate"].ToString() ?? "",
							IsActive = Convert.ToInt32(dr["IsActive"])

						};
						uomList.Add(uom);
					}
					response.Data = uomList;
					response.Message = "UOM Retrieved Successfully";
					response.Status = true;
					response.Code = 1;
					return response;
				}
				else
				{
					response.Message = "No UOM Found";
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

		public CommonResponse<UOMResponse> Delete(int Id)
		{
			CommonResponse<UOMResponse> response = new CommonResponse<UOMResponse>();
			try
			{
				bool result = uomDAL.DeleteUOM(Id);
				if (result == true)
				{
					response.Message = "UOM Deleted Successfully";
					response.Status = true;
					response.Code = 1;
					return response;
				}
				else
				{
					response.Message = "UOM Delete Failed";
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

		public CommonResponse<UOMResponse> AddUpdateUOM(AddUpdateUOMRequest UOMRequest)
		{
			CommonResponse<UOMResponse> response = new CommonResponse<UOMResponse>();
			try
			{
				bool result = uomDAL.AddUpdateUOM(UOMRequest);
				if (result == true)
				{
					response.Message = "UOM Saved Successfully";
					response.Status = true;
					response.Code = 1;
					return response;
				}
				else
				{
					response.Message = "UOM Save Failed";
					response.Status = false;
					response.Code = 0;
					return response;
				}
			}
			catch (Exception ex)
			{
				response.Message = $"Error saving UOM: {ex.Message}";
				response.Status = false;
				response.Code = 0;
				return response;
			}
		}

		public CommonResponse<UOMResponse> Toggle(int Id)
		{
			CommonResponse<UOMResponse> response = new CommonResponse<UOMResponse>();
			try
			{
				bool result = uomDAL.ToggleUOM(Id);
				if (result == true)
				{
					response.Message = "UOM Status Updated Successfully";
					response.Status = true;
					response.Code = 1;
					return response;
				}
				else
				{
					response.Message = "UOM Status Update Failed";
					response.Status = false;
					response.Code = 0;
					return response;
				}
			}
			catch (Exception ex)
			{
				response.Message = $"Error updating UOM Status: {ex.Message}";
				response.Status = false;
				response.Code = 0;
				return response;
			}
		}
	}
}