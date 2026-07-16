using System.Data;
using E_commerce.DAL;
using E_commerce.Models.Category;

namespace E_commerce.BAL
{
	public class CategoryBAL
	{
		private readonly CategoryDAL categoryDAL;
		public CategoryBAL()
		{
			categoryDAL = new CategoryDAL();
		}

		public CommonResponse<CategoryResponse> GetCategoryAll()
		{
			CommonResponse<CategoryResponse> response = new CommonResponse<CategoryResponse>();
			try
			{
				DataTable dt = categoryDAL.GetCategoryAll();
				if (dt.Rows.Count > 0)
				{
					List<CategoryResponse> categoryList = new List<CategoryResponse>();
					foreach (DataRow dr in dt.Rows)
					{
						CategoryResponse category = new CategoryResponse
						{

							Id = Convert.ToInt32(dr["ID"]),
							Name = dr["Name"].ToString(),
							Discription = dr["Discription"].ToString() ?? "", // ✅ Yeh add karo
							CreatedDate = dr["CreatedDate"].ToString() ?? "",
							UpdatedDate = dr["UpdatedDate"].ToString() ?? "",
							IsActive = Convert.ToInt32(dr["IsActive"]),
                            Image = dr["Image"].ToString() ?? ""

                        };
						categoryList.Add(category);
					}
					response.Data = categoryList;  // ✅ Add kiya
					response.Message = "Category List Retrieved Successfully";
					response.Status = true;
					response.Code = 1;
					return response;
				}
				else
				{
					response.Message = "No Category Found";
					response.Status = false;
					response.Code = 0;
					return response;
				}
			}
			catch (Exception ex)
			{
				response.Message = $"Error retrieving Category List: {ex.Message}";
				response.Status = false;
				response.Code = 0;
			}
			return response;
		}

		public CommonResponse<CategoryResponse> GetCategoryById(int Id)
		{
			CommonResponse<CategoryResponse> response = new CommonResponse<CategoryResponse>();
			try
			{
				DataTable dt = categoryDAL.GetCategoryById(Id);
				if (dt.Rows.Count > 0)
				{
					List<CategoryResponse> categoryList = new List<CategoryResponse>();
					foreach (DataRow dr in dt.Rows)
					{
						CategoryResponse category = new CategoryResponse
						{
							Id = Convert.ToInt32(dr["ID"]),
							Name = dr["Name"].ToString(),
							Discription = dr["Discription"].ToString() ?? "", // ✅ Yeh add karo
							CreatedDate = dr["CreatedDate"].ToString() ?? "",
							UpdatedDate = dr["UpdatedDate"].ToString() ?? "",
							IsActive = Convert.ToInt32(dr["IsActive"])

						};
						categoryList.Add(category);
					}
					response.Data = categoryList;  // ✅ Add kiya
					response.Message = "Category Retrieved Successfully";
					response.Status = true;
					response.Code = 1;
					return response;
				}
				else
				{
					response.Message = "No Category Found";
					response.Status = false;
					response.Code = 0;
					return response;
				}
			}
			catch (Exception ex)
			{
				response.Message = $"Error retrieving Category: {ex.Message}";
				response.Status = false;
				response.Code = 0;
			}
			return response;
		}

		public CommonResponse<CategoryResponse> Delete(int Id)
		{
			CommonResponse<CategoryResponse> response = new CommonResponse<CategoryResponse>();
			try
			{
				bool result = categoryDAL.DeleteCategory(Id);
				if (result == true)
				{
					response.Message = "Category Deleted Successfully";  // ✅ Fix kiya
					response.Status = true;
					response.Code = 1;
					return response;
				}
				else
				{
					response.Message = "Category Delete Failed";  // ✅ Fix kiya
					response.Status = false;
					response.Code = 0;
					return response;
				}
			}
			catch (Exception ex)
			{
				response.Message = $"Error deleting Category: {ex.Message}";  // ✅ Fix kiya
				response.Status = false;
				response.Code = 0;
				return response;
			}
		}

		public CommonResponse<CategoryResponse> AddUpdateCategory(AddUpdateCategoryRequest CategoryRequest)
		{
			CommonResponse<CategoryResponse> response = new CommonResponse<CategoryResponse>();
			try
			{
				bool result = categoryDAL.AddUpdateCategory(CategoryRequest);
				if (result == true)
				{
					response.Message = "Category Saved Successfully";  // ✅ Fix kiya
					response.Status = true;
					response.Code = 1;
					return response;
				}
				else
				{
					response.Message = "Category Save Failed";  // ✅ Fix kiya
					response.Status = false;
					response.Code = 0;
					return response;
				}
			}
			catch (Exception ex)
			{
				response.Message = $"Error saving Category: {ex.Message}";  // ✅ Fix kiya
				response.Status = false;
				response.Code = 0;
				return response;
			}
		}

		public CommonResponse<CategoryResponse> Toggle(int Id)
		{
			CommonResponse<CategoryResponse> response = new CommonResponse<CategoryResponse>();
			try
			{
				bool result = categoryDAL.ToggleCategory(Id);
				if (result == true)
				{
					response.Message = "Category Status Updated Successfully";  // ✅ Fix kiya
					response.Status = true;
					response.Code = 1;
					return response;
				}
				else
				{
					response.Message = "Category Status Update Failed";  // ✅ Fix kiya
					response.Status = false;
					response.Code = 0;
					return response;
				}
			}
			catch (Exception ex)
			{
				response.Message = $"Error updating Category Status: {ex.Message}";  // ✅ Fix kiya
				response.Status = false;
				response.Code = 0;
				return response;
			}
		}
	}
}