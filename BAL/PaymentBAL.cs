using System.Data;
using E_commerce.DAL;
using E_commerce.Models.Payment;

namespace E_commerce.BAL
{
    public class PaymentBAL
    {
        private readonly PaymentDAL paymentDAL;
        public PaymentBAL()
        {
            paymentDAL = new PaymentDAL();
        }

        public CommonResponse<PaymentResponse> AddUpdate(PaymentRequest paymentRequest)
        {
            CommonResponse<PaymentResponse> response = new CommonResponse<PaymentResponse>();
            try
            {
                bool result = paymentDAL.AddUpdate(paymentRequest);
                if (result == true)
                {
                    response.Message = "Payment Saved Successfully";
                    response.Status = true;
                    response.Code = 1;
                    return response;
                }
                else
                {
                    response.Message = "Payment Save Failed";
                    response.Status = false;
                    response.Code = 0;
                    return response;
                }
            }
            catch (Exception ex)
            {
                response.Message = $"Error saving Payment: {ex.Message}";
                response.Status = false;
                response.Code = 0;
                return response;
            }
        }

        public CommonResponse<PaymentResponse> GetAll(int Usermaster_Id)
        {
            CommonResponse<PaymentResponse> response = new CommonResponse<PaymentResponse>();
            try
            {
                DataTable dt = paymentDAL.GetAll(Usermaster_Id);
                if (dt.Rows.Count > 0)
                {
                    List<PaymentResponse> paymentList = new List<PaymentResponse>();
                    foreach (DataRow dr in dt.Rows)
                    {
                        PaymentResponse payment = new PaymentResponse
                        {
                            Id = Convert.ToInt32(dr["Id"]),
                            Usermaster_Id = Convert.ToInt32(dr["Usermaster_Id"]),
                            products_id = Convert.ToInt32(dr["products_id"]),
                            TotalPayment = Convert.ToDecimal(dr["TotalPayment"]),
                            Method = dr["Method"].ToString() ?? "",
                            IsActive = Convert.ToBoolean(dr["IsActive"]),
                            IsDelete = Convert.ToBoolean(dr["IsDelete"]),
                            CreatedDate = dr["CreatedDate"].ToString() ?? "",
                            UpdatedDate = dr["UpdatedDate"].ToString() ?? ""
                        };
                        paymentList.Add(payment);
                    }
                    response.Data = paymentList;
                    response.Message = "Payment List Retrieved Successfully";
                    response.Status = true;
                    response.Code = 1;
                    return response;
                }
                else
                {
                    response.Message = "No Payment Found";
                    response.Status = false;
                    response.Code = 0;
                    return response;
                }
            }
            catch (Exception ex)
            {
                response.Message = $"Error retrieving Payment List: {ex.Message}";
                response.Status = false;
                response.Code = 0;
            }
            return response;
        }

        public CommonResponse<PaymentResponse> GetByID(int Id)
        {
            CommonResponse<PaymentResponse> response = new CommonResponse<PaymentResponse>();
            try
            {
                DataTable dt = paymentDAL.GetByID(Id);
                if (dt.Rows.Count > 0)
                {
                    List<PaymentResponse> paymentList = new List<PaymentResponse>();
                    foreach (DataRow dr in dt.Rows)
                    {
                        PaymentResponse payment = new PaymentResponse
                        {
                            Id = Convert.ToInt32(dr["Id"]),
                            Usermaster_Id = Convert.ToInt32(dr["Usermaster_Id"]),
                            products_id = Convert.ToInt32(dr["products_id"]),
                            TotalPayment = Convert.ToDecimal(dr["TotalPayment"]),
                            Method = dr["Method"].ToString() ?? "",
                            IsActive = Convert.ToBoolean(dr["IsActive"]),
                            IsDelete = Convert.ToBoolean(dr["IsDelete"]),
                            CreatedDate = dr["CreatedDate"].ToString() ?? "",
                            UpdatedDate = dr["UpdatedDate"].ToString() ?? ""
                        };
                        paymentList.Add(payment);
                    }
                    response.Data = paymentList;
                    response.Message = "Payment Retrieved Successfully";
                    response.Status = true;
                    response.Code = 1;
                    return response;
                }
                else
                {
                    response.Message = "No Payment Found";
                    response.Status = false;
                    response.Code = 0;
                    return response;
                }
            }
            catch (Exception ex)
            {
                response.Message = $"Error retrieving Payment: {ex.Message}";
                response.Status = false;
                response.Code = 0;
            }
            return response;
        }

        public CommonResponse<PaymentResponse> Delete(int Id)
        {
            CommonResponse<PaymentResponse> response = new CommonResponse<PaymentResponse>();
            try
            {
                bool result = paymentDAL.Delete(Id);
                if (result == true)
                {
                    response.Message = "Payment Deleted Successfully";
                    response.Status = true;
                    response.Code = 1;
                    return response;
                }
                else
                {
                    response.Message = "Payment Delete Failed";
                    response.Status = false;
                    response.Code = 0;
                    return response;
                }
            }
            catch (Exception ex)
            {
                response.Message = $"Error deleting Payment: {ex.Message}";
                response.Status = false;
                response.Code = 0;
                return response;
            }
        }
    }
}