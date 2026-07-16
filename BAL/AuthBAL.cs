using System.Data;
using E_commerce.DAL;
using E_commerce.Models.Auth;

namespace E_commerce.BAL
{
	public class AuthBAL
	{
		private readonly AuthDAl authDAL;
		public AuthBAL()
		{
			authDAL = new AuthDAl();
		}
		CommonResponse<LoginResponse> response = new CommonResponse<LoginResponse>();

		public CommonResponse<LoginResponse> Login(LoginRequest login)
		{
			try
			{
				if (string.IsNullOrWhiteSpace(login.Email))
				{
					response.Code = 0;
					response.Status = false;
					response.Message = "Email is required.";
					return response;
				}
				else if (string.IsNullOrWhiteSpace(login.Password))
				{
					response.Code = 0;
					response.Status = false;
					response.Message = "Password is required.";
					return response;
				}
				else
				{
					DataTable dt = authDAL.Login(login);
					if (dt.Rows.Count > 0)
					{
						List<LoginResponse> loginResponses = new List<LoginResponse>();
						foreach (DataRow row in dt.Rows)
						{
							LoginResponse loginResponse = new LoginResponse
							{
								Id = Convert.ToInt32(row["ID"]),
								Name = row["Name"].ToString(),
								Email = row["Email"].ToString(),
                                RoleID = Convert.ToInt32(row["RoleId"]),
                                MobileNo = row["MobileNo"].ToString(),
                            };
							loginResponses.Add(loginResponse);
						}
						response.Code = 1;
						response.Status = true;
						response.Message = "Login successful.";
						response.Data = loginResponses;
					}
					else
					{
						response.Code = 0;
						response.Status = false;
						response.Message = "Invalid email or password.";
					}
				}
			}
			catch (Exception ex)
			{
				response.Message = ex.Message.ToString();
			}
			return response;
		}

        public CommonResponse<RegisterResponse> Register(RegisterRequest register)
        {
            CommonResponse<RegisterResponse> response = new CommonResponse<RegisterResponse>();
            try
            {
                if (string.IsNullOrWhiteSpace(register.Name))
                {
                    response.Code = 0;
                    response.Status = false;
                    response.Message = "Name is required.";
                    return response;
                }
                else if (string.IsNullOrWhiteSpace(register.Email))
                {
                    response.Code = 0;
                    response.Status = false;
                    response.Message = "Email is required.";
                    return response;
                }
                else if (string.IsNullOrWhiteSpace(register.Password))
                {
                    response.Code = 0;
                    response.Status = false;
                    response.Message = "Password is required.";
                    return response;
                }
                else
                {
                    DataTable dt = authDAL.Register(register); // DAL call
                    if (dt.Rows.Count > 0)
                    {
                        string msg = dt.Rows[0]["MSG"].ToString();
                        if (msg == "Registration Successful !")
                        {
                            response.Code = 1;
                            response.Status = true;
                            response.Message = msg;
                        }
                        else
                        {
                            response.Code = 0;
                            response.Status = false;
                            response.Message = msg; // "Email already exists!"
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                response.Code = 0;
                response.Status = false;
                response.Message = ex.Message;
            }
            return response;
        }

    }
}
