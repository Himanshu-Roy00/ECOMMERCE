using System.Data;
using E_commerce.DAL;
using E_commerce.Models.Address;

namespace E_commerce.BAL
{
    public class AddressBAL
    {
        private readonly AddressDAL addressDAL;
        public AddressBAL()
        {
            addressDAL = new AddressDAL();
        }

        public CommonResponse<AdressRespose> GetAll(int Usermaster_Id)
        {
            CommonResponse<AdressRespose> response = new CommonResponse<AdressRespose>();
            try
            {
                DataTable dt = addressDAL.GetAll(Usermaster_Id);
                if (dt.Rows.Count > 0)
                {
                    List<AdressRespose> addressList = new List<AdressRespose>();
                    foreach (DataRow dr in dt.Rows)
                    {
                        AdressRespose address = new AdressRespose
                        {
                            Id = Convert.ToInt32(dr["id"]),
                            Usermaster_Id = Convert.ToInt32(dr["Usermaster_Id"]), // ✅ Fix
                            Address = dr["address"].ToString() ?? "",
                            City = dr["city"].ToString() ?? "",
                            State = dr["state"].ToString() ?? "",
                            Phone = dr["phone"].ToString() ?? "",
                            Landmark = dr["landmark"].ToString() ?? "",
                            Pincode = dr["pincode"].ToString() ?? "",
                            IsActive = Convert.ToBoolean(dr["IsActive"]),    // ✅ Fix
                        };
                        addressList.Add(address);
                    }
                    response.Data = addressList;
                    response.Message = "Address List Retrieved Successfully";
                    response.Status = true;
                    response.Code = 1;
                    return response;
                }
                else
                {
                    response.Message = "No Address Found";
                    response.Status = false;
                    response.Code = 0;
                    return response;
                }
            }
            catch (Exception ex)
            {
                response.Message = $"Error retrieving Address List: {ex.Message}";
                response.Status = false;
                response.Code = 0;
            }
            return response;
        }

        public CommonResponse<AdressRespose> GetByID(int Id)
        {
            CommonResponse<AdressRespose> response = new CommonResponse<AdressRespose>();
            try
            {
                DataTable dt = addressDAL.GetByID(Id);
                if (dt.Rows.Count > 0)
                {
                    List<AdressRespose> addressList = new List<AdressRespose>();
                    foreach (DataRow dr in dt.Rows)
                    {
                        AdressRespose address = new AdressRespose
                        {
                            Id = Convert.ToInt32(dr["id"]),
                            Usermaster_Id = Convert.ToInt32(dr["Usermaster_Id"]), // ✅ Fix
                            Address = dr["address"].ToString() ?? "",
                            City = dr["city"].ToString() ?? "",
                            State = dr["state"].ToString() ?? "",
                            Phone = dr["phone"].ToString() ?? "",
                            Landmark = dr["landmark"].ToString() ?? "",
                            Pincode = dr["pincode"].ToString() ?? "",
                            IsActive = Convert.ToBoolean(dr["IsActive"]),    // ✅ Fix
                        };
                        addressList.Add(address);
                    }
                    response.Data = addressList;
                    response.Message = "Address Retrieved Successfully";
                    response.Status = true;
                    response.Code = 1;
                    return response;
                }
                else
                {
                    response.Message = "No Address Found";
                    response.Status = false;
                    response.Code = 0;
                    return response;
                }
            }
            catch (Exception ex)
            {
                response.Message = $"Error retrieving Address: {ex.Message}";
                response.Status = false;
                response.Code = 0;
            }
            return response;
        }

        public CommonResponse<AdressRespose> AddUpdate(AddressRequest addressRequest)
        {
            CommonResponse<AdressRespose> response = new CommonResponse<AdressRespose>();
            try
            {
                bool result = addressDAL.AddUpdate(addressRequest);
                if (result == true)
                {
                    response.Message = "Address Saved Successfully";
                    response.Status = true;
                    response.Code = 1;
                    return response;
                }
                else
                {
                    response.Message = "Address Save Failed";
                    response.Status = false;
                    response.Code = 0;
                    return response;
                }
            }
            catch (Exception ex)
            {
                response.Message = $"Error saving Address: {ex.Message}";
                response.Status = false;
                response.Code = 0;
                return response;
            }
        }

        public CommonResponse<AdressRespose> Delete(int Id)
        {
            CommonResponse<AdressRespose> response = new CommonResponse<AdressRespose>();
            try
            {
                bool result = addressDAL.Delete(Id);
                if (result == true)
                {
                    response.Message = "Address Deleted Successfully";
                    response.Status = true;
                    response.Code = 1;
                    return response;
                }
                else
                {
                    response.Message = "Address Delete Failed";
                    response.Status = false;
                    response.Code = 0;
                    return response;
                }
            }
            catch (Exception ex)
            {
                response.Message = $"Error deleting Address: {ex.Message}";
                response.Status = false;
                response.Code = 0;
                return response;
            }
        }
    }
}