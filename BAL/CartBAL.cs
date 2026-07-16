using System.Data;
using E_commerce.DAL;
using E_commerce.Models.Cart;

namespace E_commerce.BAL
{
    public class CartBAL
    {
        private readonly CartDAL cartDAL;
        public CartBAL()
        {
            cartDAL = new CartDAL();
        }

        public CommonResponse<CartResponse> GetCartAll(int Usermaster_Id)
        {
            CommonResponse<CartResponse> response = new CommonResponse<CartResponse>();
            try
            {
                DataTable dt = cartDAL.GetCartAll(Usermaster_Id);
                if (dt.Rows.Count > 0)
                {
                    List<CartResponse> cartList = new List<CartResponse>();
                    foreach (DataRow dr in dt.Rows)
                    {
                        CartResponse cart = new CartResponse
                        {
                            Id = Convert.ToInt32(dr["id"]),
                            products_id = Convert.ToInt32(dr["products_id"]),
                            Usermaster_Id = Convert.ToInt32(dr["Usermaster_Id"]),
                            Quantity = Convert.ToInt32(dr["Quantity"]),
                            IsOrdered = Convert.ToBoolean(dr["IsOrdered"]),
                            IsActive = Convert.ToBoolean(dr["IsActive"]),
                            IsDelete = Convert.ToBoolean(dr["IsDelete"]),
                            CreatedDate = dr["CreatedDate"].ToString() ?? "",
                            UpdatedDate = dr["UpdatedDate"].ToString() ?? "",
                            Name = dr["Name"].ToString() ?? "",
                            Price = Convert.ToDecimal(dr["Price"]),
                            Description = dr["Description"].ToString() ?? "",
                            Stock = Convert.ToInt32(dr["Stock"]),
                            Image = dr["Image"].ToString() ?? ""    
                        };
                        cartList.Add(cart);
                    }
                    response.Data = cartList;
                    response.Message = "Cart List Retrieved Successfully";
                    response.Status = true;
                    response.Code = 1;
                    return response;
                }
                else
                {
                    response.Message = "No Cart Found";
                    response.Status = false;
                    response.Code = 0;
                    return response;
                }
            }
            catch (Exception ex)
            {
                response.Message = $"Error retrieving Cart List: {ex.Message}";
                response.Status = false;
                response.Code = 0;
            }
            return response;
        }

        public CommonResponse<CartResponse> GetCartById(int Id)
        {
            CommonResponse<CartResponse> response = new CommonResponse<CartResponse>();
            try
            {
                DataTable dt = cartDAL.GetCartById(Id);
                if (dt.Rows.Count > 0)
                {
                    List<CartResponse> cartList = new List<CartResponse>();
                    foreach (DataRow dr in dt.Rows)
                    {
                        CartResponse cart = new CartResponse
                        {
                            Id = Convert.ToInt32(dr["id"]),
                            products_id = Convert.ToInt32(dr["products_id"]),
                            Usermaster_Id = Convert.ToInt32(dr["Usermaster_Id"]),
                            Quantity = Convert.ToInt32(dr["Quantity"]),
                            IsOrdered = Convert.ToBoolean(dr["IsOrdered"]),
                            IsActive = Convert.ToBoolean(dr["IsActive"]),
                            IsDelete = Convert.ToBoolean(dr["IsDelete"]),
                            CreatedDate = dr["CreatedDate"].ToString() ?? "",
                            UpdatedDate = dr["UpdatedDate"].ToString() ?? "",
                            Name = dr["Name"].ToString() ?? "",
                            Price = Convert.ToDecimal(dr["Price"]),
                            Description = dr["Description"].ToString() ?? ""
                        };
                        cartList.Add(cart);
                    }
                    response.Data = cartList;
                    response.Message = "Cart Retrieved Successfully";
                    response.Status = true;
                    response.Code = 1;
                    return response;
                }
                else
                {
                    response.Message = "No Cart Found";
                    response.Status = false;
                    response.Code = 0;
                    return response;
                }
            }
            catch (Exception ex)
            {
                response.Message = $"Error retrieving Cart: {ex.Message}";
                response.Status = false;
                response.Code = 0;
            }
            return response;
        }

        public CommonResponse<CartResponse> AddUpdateCart(AddUpdateCartRequest cartRequest)
        {
            CommonResponse<CartResponse> response = new CommonResponse<CartResponse>();
            try
            {
                bool result = cartDAL.AddUpdateCart(cartRequest);
                if (result == true)
                {
                    response.Message = "Cart Saved Successfully";
                    response.Status = true;
                    response.Code = 1;
                    return response;
                }
                else
                {
                    response.Message = "Cart Save Failed";
                    response.Status = false;
                    response.Code = 0;
                    return response;
                }
            }
            catch (Exception ex)
            {
                response.Message = $"Error saving Cart: {ex.Message}";
                response.Status = false;
                response.Code = 0;
                return response;
            }
        }

        public CommonResponse<CartResponse> Delete(int Id)
        {
            CommonResponse<CartResponse> response = new CommonResponse<CartResponse>();
            try
            {
                bool result = cartDAL.DeleteCart(Id);
                if (result == true)
                {
                    response.Message = "Cart Deleted Successfully";
                    response.Status = true;
                    response.Code = 1;
                    return response;
                }
                else
                {
                    response.Message = "Cart Delete Failed";
                    response.Status = false;
                    response.Code = 0;
                    return response;
                }
            }
            catch (Exception ex)
            {
                response.Message = $"Error deleting Cart: {ex.Message}";
                response.Status = false;
                response.Code = 0;
                return response;
            }
        }

        public CommonResponse<CartResponse> Toggle(int Id)
        {
            CommonResponse<CartResponse> response = new CommonResponse<CartResponse>();
            try
            {
                bool result = cartDAL.ToggleCart(Id);
                if (result == true)
                {
                    response.Message = "Cart Status Updated Successfully";
                    response.Status = true;
                    response.Code = 1;
                    return response;
                }
                else
                {
                    response.Message = "Cart Status Update Failed";
                    response.Status = false;
                    response.Code = 0;
                    return response;
                }
            }
            catch (Exception ex)
            {
                response.Message = $"Error updating Cart Status: {ex.Message}";
                response.Status = false;
                response.Code = 0;
                return response;
            }
        }
    }
}