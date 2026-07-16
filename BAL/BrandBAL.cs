using System.Data;
using E_commerce.DAL;
using E_commerce.Models.Brand;

namespace E_commerce.BAL
{
	public class BrandBAL
	{
		private readonly BrandDAL brandDAL;
		public BrandBAL()
		{
			brandDAL = new BrandDAL();
		}

		public CommonResponse<BrandResponse> GetBrandAll()
		{
			CommonResponse<BrandResponse> response = new CommonResponse<BrandResponse>();
			try
			{
				DataTable dt = brandDAL.GetBrandAll();
				if (dt.Rows.Count > 0)
				{
					List<BrandResponse> brandList = new List<BrandResponse>();
					foreach (DataRow dr in dt.Rows)
					{
						BrandResponse brand = new BrandResponse
						{
							Id = Convert.ToInt32(dr["ID"]),
							Name = dr["Name"].ToString(),
							Discription = dr["Discription"].ToString() ?? "", // ✅ Yeh add karo
							CreatedDate = dr["CreatedDate"].ToString() ?? "",
							UpdatedDate = dr["UpdatedDate"].ToString() ?? "",
							IsActive = Convert.ToInt32(dr["IsActive"])

						};
						brandList.Add(brand);
					}
					response.Data = brandList;
					response.Message = "Brand List Retrieved Successfully";
					response.Status = true;
					response.Code = 1;
					return response;
				}
				else
				{
					response.Message = "No Brand Found";
					response.Status = false;
					response.Code = 0;
					return response;
				}
			}
			catch (Exception ex)
			{
				response.Message = $"Error retrieving Brand List: {ex.Message}";
				response.Status = false;
				response.Code = 0;
			}
			return response;
		}

		public CommonResponse<BrandResponse> GetBrandById(int Id)
		{
			CommonResponse<BrandResponse> response = new CommonResponse<BrandResponse>();
			try
			{
				DataTable dt = brandDAL.GetBrandById(Id);
				if (dt.Rows.Count > 0)
				{
					List<BrandResponse> brandList = new List<BrandResponse>();
					foreach (DataRow dr in dt.Rows)
					{
						BrandResponse brand = new BrandResponse
						{
							Id = Convert.ToInt32(dr["ID"]),
							Name = dr["Name"].ToString(),
							Discription = dr["Discription"].ToString() ?? "", // ✅ Yeh add karo
							CreatedDate = dr["CreatedDate"].ToString() ?? "",
							UpdatedDate = dr["UpdatedDate"].ToString() ?? "",
							IsActive = Convert.ToInt32(dr["IsActive"])

						};
						brandList.Add(brand);
					}
					response.Data = brandList;
					response.Message = "Brand Retrieved Successfully";
					response.Status = true;
					response.Code = 1;
					return response;
				}
				else
				{
					response.Message = "No Brand Found";
					response.Status = false;
					response.Code = 0;
					return response;
				}
			}
			catch (Exception ex)
			{
				response.Message = $"Error retrieving Brand: {ex.Message}";
				response.Status = false;
				response.Code = 0;
			}
			return response;
		}

		public CommonResponse<BrandResponse> Delete(int Id)
		{
			CommonResponse<BrandResponse> response = new CommonResponse<BrandResponse>();
			try
			{
				bool result = brandDAL.DeleteBrand(Id);
				if (result == true)
				{
					response.Message = "Brand Deleted Successfully";
					response.Status = true;
					response.Code = 1;
					return response;
				}
				else
				{
					response.Message = "Brand Delete Failed";
					response.Status = false;
					response.Code = 0;
					return response;
				}
			}
			catch (Exception ex)
			{
				response.Message = $"Error deleting Brand: {ex.Message}";
				response.Status = false;
				response.Code = 0;
				return response;
			}
		}

		public CommonResponse<BrandResponse> AddUpdateBrand(AddUpdateBrandRequest BrandRequest)
		{
			CommonResponse<BrandResponse> response = new CommonResponse<BrandResponse>();
			try
			{
				bool result = brandDAL.AddUpdateBrand(BrandRequest);
				if (result == true)
				{
					response.Message = "Brand Saved Successfully";
					response.Status = true;
					response.Code = 1;
					return response;
				}
				else
				{
					response.Message = "Brand Save Failed";
					response.Status = false;
					response.Code = 0;
					return response;
				}
			}
			catch (Exception ex)
			{
				response.Message = $"Error saving Brand: {ex.Message}";
				response.Status = false;
				response.Code = 0;
				return response;
			}
		}

		public CommonResponse<BrandResponse> Toggle(int Id)
		{
			CommonResponse<BrandResponse> response = new CommonResponse<BrandResponse>();
			try
			{
				bool result = brandDAL.ToggleBrand(Id);
				if (result == true)
				{
					response.Message = "Brand Status Updated Successfully";
					response.Status = true;
					response.Code = 1;
					return response;
				}
				else
				{
					response.Message = "Brand Status Update Failed";
					response.Status = false;
					response.Code = 0;
					return response;
				}
			}
			catch (Exception ex)
			{
				response.Message = $"Error updating Brand Status: {ex.Message}";
				response.Status = false;
				response.Code = 0;
				return response;
			}
		}
	}
}