using E_commerce.DAL;
using E_commerce.Models.Product;
using System.Data;

namespace E_commerce.BAL
{
    public class ProductBAL
    {
        private readonly ProductDAL productDAL;
        public ProductBAL()
        {
            productDAL = new ProductDAL();
        }

        public CommonResponse<ProductResponse> GetAll()
        {
            CommonResponse<ProductResponse> response = new CommonResponse<ProductResponse>();
            try
            {
                DataTable dt = productDAL.GetAll();
                if (dt.Rows.Count > 0)
                {
                    List<ProductResponse> productList = new List<ProductResponse>();
                    foreach (DataRow dr in dt.Rows)
                    {
                        ProductResponse product = new ProductResponse
                        {
                            Id = Convert.ToInt32(dr["ID"]),
                            Name = dr["Name"].ToString(),
                            Description = dr["Description"].ToString() ?? "",
                            CreatedDate = dr["CreatedDate"].ToString() ?? "",
                            UpdatedDate = dr["UpdatedDate"].ToString() ?? "",
                            Brand = Convert.ToInt32(dr["Brand"]),
                            Category = Convert.ToInt32(dr["Category"]),
                            UOM = Convert.ToInt32(dr["UOM"]),
                            BrandName = dr["BrandName"].ToString() ?? "",
                            Image = dr["Image"].ToString() ?? "",
                            CategoryName = dr["CategoryName"].ToString() ?? "",
                            UOMName = dr["UOMName"].ToString() ?? "",
                            IsActive = Convert.ToInt32(dr["IsActive"]),
                            Price = Convert.ToDecimal(dr["Price"]),
                            Taxes = Convert.ToDecimal(dr["Taxes"]),
                        };
                        productList.Add(product);
                    }
                    response.Data = productList;
                    response.Message = "Product List Retrieved Successfully";
                    response.Status = true;
                    response.Code = 1;
                    return response;
                }
                else
                {
                    response.Message = "No Product Found";
                    response.Status = false;
                    response.Code = 0;
                    return response;
                }
            }
            catch (Exception ex)
            {
                response.Message = $"Error retrieving Product List: {ex.Message}";
                response.Status = false;
                response.Code = 0;
            }
            return response;
        }

        public CommonResponse<ProductResponse> GetProductById(int Id)
        {
            CommonResponse<ProductResponse> response = new CommonResponse<ProductResponse>();
            try
            {
                DataTable dt = productDAL.GetProductById(Id);
                if (dt.Rows.Count > 0)
                {
                    List<ProductResponse> productList = new List<ProductResponse>();
                    foreach (DataRow dr in dt.Rows)
                    {
                        ProductResponse product = new ProductResponse
                        {
                            Id = Convert.ToInt32(dr["ID"]),
                            Name = dr["Name"].ToString(),
                            Description = dr["Description"].ToString() ?? "",
                            CreatedDate = dr["CreatedDate"].ToString() ?? "",
                            UpdatedDate = dr["UpdatedDate"].ToString() ?? "",
                            IsActive = Convert.ToInt32(dr["IsActive"]),
                            Quantity = Convert.ToInt32(dr["Quantity"]),
                            Price = Convert.ToDecimal(dr["Price"]),
                            Taxes = Convert.ToDecimal(dr["Taxes"]),
                            Size = dr["Size"].ToString() ?? "",
                            Tag = dr["Tag"].ToString() ?? "",
                            Brand = Convert.ToInt32(dr["Brand"]),
                            Category = Convert.ToInt32(dr["Category"]),
                            UOM = Convert.ToInt32(dr["UOM"]),
                            BrandName = dr["BrandName"].ToString() ?? "",
                            CategoryName = dr["CategoryName"].ToString() ?? "",
                            UOMName = dr["UOMName"].ToString() ?? "",
                            Image = dr["Image"].ToString() ?? "",
                        };
                        productList.Add(product);
                    }
                    response.Data = productList;
                    response.Message = "Product Retrieved Successfully";
                    response.Status = true;
                    response.Code = 1;
                    return response;
                }
                else
                {
                    response.Message = "No Product Found";
                    response.Status = false;
                    response.Code = 0;
                    return response;
                }
            }
            catch (Exception ex)
            {
                response.Message = $"Error retrieving Product: {ex.Message}";
                response.Status = false;
                response.Code = 0;
            }
            return response;
        }

        public CommonResponse<ProductResponse> Delete(int Id)
        {
            CommonResponse<ProductResponse> response = new CommonResponse<ProductResponse>();
            try
            {
                bool result = productDAL.DeleteProduct(Id);
                if (result == true)
                {
                    response.Message = "Product Deleted Successfully";
                    response.Status = true;
                    response.Code = 1;
                    return response;
                }
                else
                {
                    response.Message = "Product Delete Failed";
                    response.Status = false;
                    response.Code = 0;
                    return response;
                }
            }
            catch (Exception ex)
            {
                response.Message = $"Error deleting Product: {ex.Message}";
                response.Status = false;
                response.Code = 0;
                return response;
            }
        }

        public CommonResponse<ProductResponse> AddUpdateProduct(AddUpdateProductRequest ProductRequest)
        {
            CommonResponse<ProductResponse> response = new CommonResponse<ProductResponse>();
            try
            {
                bool result = productDAL.AddUpdateProduct(ProductRequest);
                if (result == true)
                {
                    response.Message = "Product Saved Successfully";
                    response.Status = true;
                    response.Code = 1;
                    return response;
                }
                else
                {
                    response.Message = "Product Save Failed";
                    response.Status = false;
                    response.Code = 0;
                    return response;
                }
            }
            catch (Exception ex)
            {
                response.Message = $"Error saving Product: {ex.Message}";
                response.Status = false;
                response.Code = 0;
                return response;
            }
        }

        public CommonResponse<ProductResponse> Toggle(int Id)
        {
            CommonResponse<ProductResponse> response = new CommonResponse<ProductResponse>();
            try
            {
                bool result = productDAL.ToggleProduct(Id);
                if (result == true)
                {
                    response.Message = "Product Status Updated Successfully";
                    response.Status = true;
                    response.Code = 1;
                    return response;
                }
                else
                {
                    response.Message = "Product Status Update Failed";
                    response.Status = false;
                    response.Code = 0;
                    return response;
                }
            }
            catch (Exception ex)
            {
                response.Message = $"Error updating Product Status: {ex.Message}";
                response.Status = false;
                response.Code = 0;
                return response;
            }
        }

        public CommonResponse<ProductResponse> GetProductByCategoryId(int Id)
        {
            CommonResponse<ProductResponse> response = new CommonResponse<ProductResponse>();
            try
            {
                DataTable dt = productDAL.GetProductByCategoryId(Id);
                if (dt.Rows.Count > 0)
                {
                    List<ProductResponse> productList = new List<ProductResponse>();
                    foreach (DataRow dr in dt.Rows)
                    {
                        ProductResponse product = new ProductResponse
                        {
                            Id = Convert.ToInt32(dr["ID"]),
                            Name = dr["Name"].ToString(),
                            Description = dr["Description"].ToString() ?? "",
                            CreatedDate = dr["CreatedDate"].ToString() ?? "",
                            UpdatedDate = dr["UpdatedDate"].ToString() ?? "",
                            Quantity = Convert.ToInt32(dr["Quantity"]),
                            Price = Convert.ToDecimal(dr["Price"]),
                            Taxes = Convert.ToDecimal(dr["Taxes"]),
                            Size = dr["Size"].ToString() ?? "",
                            Tag = dr["Tag"].ToString() ?? "",
                            Brand = Convert.ToInt32(dr["Brand"]),
                            Category = Convert.ToInt32(dr["Category"]),
                            UOM = Convert.ToInt32(dr["UOM"]),
                            BrandName = dr["BrandName"].ToString() ?? "",
                            CategoryName = dr["CategoryName"].ToString() ?? "",
                            UOMName = dr["UOMName"].ToString() ?? "",
                            IsActive = Convert.ToInt32(dr["IsActive"]),
                        };
                        productList.Add(product);
                    }
                    response.Data = productList;
                    response.Message = "Product List Retrieved Successfully";
                    response.Status = true;
                    response.Code = 1;
                    return response;
                }
                else
                {
                    response.Message = "No Product Found";
                    response.Status = false;
                    response.Code = 0;
                    return response;
                }
            }
            catch (Exception ex)
            {
                response.Message = $"Error retrieving Product List: {ex.Message}";
                response.Status = false;
                response.Code = 0;
            }
            return response;
        }

        public CommonResponse<ProductResponse> GetProductByBrandId(int Id)
        {
            CommonResponse<ProductResponse> response = new CommonResponse<ProductResponse>();
            try
            {
                DataTable dt = productDAL.GetProductByBrandId(Id);
                if (dt.Rows.Count > 0)
                {
                    List<ProductResponse> productList = new List<ProductResponse>();
                    foreach (DataRow dr in dt.Rows)
                    {
                        ProductResponse product = new ProductResponse
                        {
                            Id = Convert.ToInt32(dr["ID"]),
                            Name = dr["Name"].ToString(),
                            Description = dr["Description"].ToString() ?? "",
                            CreatedDate = dr["CreatedDate"].ToString() ?? "",
                            UpdatedDate = dr["UpdatedDate"].ToString() ?? "",
                            Quantity = Convert.ToInt32(dr["Quantity"]),
                            Price = Convert.ToDecimal(dr["Price"]),
                            Taxes = Convert.ToDecimal(dr["Taxes"]),
                            Size = dr["Size"].ToString() ?? "",
                            Tag = dr["Tag"].ToString() ?? "",
                            Brand = Convert.ToInt32(dr["Brand"]),
                            Category = Convert.ToInt32(dr["Category"]),
                            UOM = Convert.ToInt32(dr["UOM"]),
                            BrandName = dr["BrandName"].ToString() ?? "",
                            CategoryName = dr["CategoryName"].ToString() ?? "",
                            UOMName = dr["UOMName"].ToString() ?? "",
                            IsActive = Convert.ToInt32(dr["IsActive"]),
                        };
                        productList.Add(product);
                    }
                    response.Data = productList;
                    response.Message = "Product List Retrieved Successfully";
                    response.Status = true;
                    response.Code = 1;
                    return response;
                }
                else
                {
                    response.Message = "No Product Found";
                    response.Status = false;
                    response.Code = 0;
                    return response;
                }
            }
            catch (Exception ex)
            {
                response.Message = $"Error retrieving Product List: {ex.Message}";
                response.Status = false;
                response.Code = 0;
            }
            return response;
        }

        public CommonResponse<ProductResponse> GetTrending()
        {
            CommonResponse<ProductResponse> response = new CommonResponse<ProductResponse>();
            try
            {
                DataTable dt = productDAL.GetTrending();
                if (dt.Rows.Count > 0)
                {
                    List<ProductResponse> productList = new List<ProductResponse>();
                    foreach (DataRow dr in dt.Rows)
                    {
                        ProductResponse product = new ProductResponse
                        {
                            Id = Convert.ToInt32(dr["Id"]),
                            Name = dr["Name"].ToString(),
                            Price = Convert.ToDecimal(dr["Price"]),
                            Image = dr["Image"].ToString() ?? "",
                            Taxes = Convert.ToDecimal(dr["Taxes"]),
                            Description = dr["Description"].ToString() ?? "",
                            BrandName = dr["BrandName"].ToString() ?? "",
                            CategoryName = dr["CategoryName"].ToString() ?? "",
                        };
                        productList.Add(product);
                    }
                    response.Data = productList;
                    response.Status = true;
                    response.Code = 1;
                    return response;
                }
                else
                {
                    response.Status = false;
                    response.Code = 0;
                    return response;
                }
            }
            catch (Exception ex)
            {
                response.Message = $"Error: {ex.Message}";
                response.Status = false;
                response.Code = 0;
            }
            return response;
        }
    }
}