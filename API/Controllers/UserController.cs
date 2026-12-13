using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AllianceInventoryApi.API.Data;
using AllianceInventoryApi.API.IRepository;
using AllianceInventoryApi.API.Models;
using AllianceInventoryApi.IRepository;
using AllianceInventoryApi.Models;
using AllianceInventoryApi.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace AllianceInventoryApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class UserController : ControllerBase
    {
        // private readonly IUser repository;
        private readonly IUser repository;

        //context for the database connection
        private readonly InventoryDbContext context;

        //variable for holding the configuration data for login authentication
        private IConfiguration config;

        public UserController(IConfiguration Config)
        {
            config = Config;
            context = new InventoryDbContext(config);
            repository = new UserDAL(context, config);
        }

        [HttpPost("LoginUser", Name = "LoginUser")]
        [AllowAnonymous]
        public async Task<LoginResponseModel> LoginUser(UserModel tokenData)
        {
            LoginResponseModel response = new LoginResponseModel();
            try
            {
                if (tokenData != null && !string.IsNullOrWhiteSpace(tokenData.User_Email))
                {
                    var loginResult = await repository.LoginUser(tokenData).ConfigureAwait(true);

                    if (loginResult.StatusCode == 200)
                    {
                        var user = await repository.FindUserByEmail(tokenData.User_Email).ConfigureAwait(true);
                        if (user != null)
                        {
                            var tokenString = GenerateJwtToken(user);

                            response.StatusCode = 200;
                            response.Status = true;
                            response.Message = "Login Successful";
                            response.AuthToken = tokenString;
                            response.User = new UserModel
                            {
                                User_id = user.User_id,
                                User_Email = user.User_Email,
                                User_Role = user.User_Role
                            };

                            return response;
                        }

                    }
                    else
                    {
                        response.StatusCode = 500;
                        response.Status = false;
                        response.Message = "Login Failed";
                    }
                }
                else
                {
                    response.StatusCode = 400;
                    response.Status = false;
                    response.Message = "Invalid Username";
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("LoginUser --- " + ex.Message);
                response.StatusCode = 500;
                response.Status = false;
                response.Message = "Login Failed";
            }

            return response;
        }
        private string GenerateJwtToken(UserModel user)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            // collapse the many roles in the data down to two
            var role = string.Equals(user.User_Role?.Trim(), "Admin", StringComparison.OrdinalIgnoreCase)
                ? "Admin" : "User";

            var claims = new[]
            {
            new Claim(JwtRegisteredClaimNames.Sub, user.User_id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.User_Email),
            new Claim("role", role),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var token = new JwtSecurityToken(
                issuer: config["Jwt:Issuer"],
                audience: config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddDays(15),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        #region Add User
        [HttpPost("AddUser", Name = "AddUser")]
        public async Task<AddUserResponseModel> AddUser(UserModel user)
        {
            AddUserResponseModel response = new AddUserResponseModel();
            try
            {
                if (user != null)
                {
                    response = await repository.AddUser(user).ConfigureAwait(true);
                }
                else
                {
                    response.Status = false;
                    response.Message = "Create Failed";
                    response.StatusCode = 0;
                }
            }
            catch (Exception ex)
            {
                response.Status = false;
                response.Message = "Create Failed";
                response.StatusCode = 0;
                Console.WriteLine(ex.Message);
            }
            return response;
        }

        #endregion

        #region Get All Users
        [HttpGet("GetAllUsers", Name = "GetAllUsers")]
        [AllowAnonymous]
        public async Task<GetAllUsersResponsemodel> GetAllUsers()
        {
            GetAllUsersResponsemodel response = new GetAllUsersResponsemodel();

            //set up a list to hold the list of trips we will get back from the database
            List<UserModel> userList = new List<UserModel>();
            try
            {
                userList = repository.GetAllUsers();

                //check the list isn't empty
                if (userList.Count != 0)
                {
                    response.Status = true;
                    response.StatusCode = 200;
                    response.UserList = userList;
                }
                else
                {
                    //there has been an error
                    response.Status = false;
                    response.Message = "Get Failed";
                    response.StatusCode = 0;
                }

            }
            catch (Exception ex)
            {
                response.Status = false;
                response.Message = "Get Failed";
                response.StatusCode = 0;
                //there has been an error
                // Just keep during testing/building
                Console.WriteLine(ex.Message);
            }
            return response;
        }
        #endregion

        #region Get User By Email
        [HttpGet("GetUserByEmail", Name = "GetUserByEmail")]
        [AllowAnonymous]
        public async Task<GetUserResponseModel> GetUserByEmail(string email)
        {
            GetUserResponseModel response = new GetUserResponseModel();
            try
            {
                if (!string.IsNullOrWhiteSpace(email))
                {
                    UserModel RequestedUser = await repository.FindUserByEmail(email).ConfigureAwait(true);

                    if (RequestedUser != null)
                    {
                        response.Status = true;
                        response.StatusCode = 200;
                        response.User = RequestedUser;
                    }
                    else
                    {
                        response.Status = false;
                        response.Message = "Get Failed";
                        response.StatusCode = 0;
                    }
                }
                else
                {
                    response.Status = false;
                    response.Message = "Email invalid";
                    response.StatusCode = 0;
                }
            }
            catch (Exception ex)
            {
                response.Status = false;
                response.Message = "Get Failed";
                response.StatusCode = 0;
                Console.WriteLine(ex.Message);
            }
            return response;
        }
        #endregion

        #region Get User By ID
        [HttpGet("GetUserByID", Name = "GetUserByID")]
        [AllowAnonymous]
        public async Task<GetUserResponseModel> GetUserByID(int id)
        {
            GetUserResponseModel response = new GetUserResponseModel();
            try
            {
                if (id > 0)
                {
                    UserModel RequestedUser = await repository.FindUserByID(id).ConfigureAwait(true);

                    if (RequestedUser != null)
                    {
                        response.Status = true;
                        response.StatusCode = 200;
                        response.User = RequestedUser;
                    }
                    else
                    {
                        response.Status = false;
                        response.Message = "Get Failed";
                        response.StatusCode = 0;
                    }
                }
                else
                {
                    response.Status = false;
                    response.Message = "Id Invalid";
                    response.StatusCode = 0;
                }
            }
            catch (Exception ex)
            {
                response.Status = false;
                response.Message = "Get Failed";
                response.StatusCode = 0;
                Console.WriteLine(ex.Message);
            }
            return response;
        }
        #endregion

        #region Edit User
        [AllowAnonymous]
        [HttpPost("UpdateUser", Name = "UpdateUser")]
        public async Task<GetUserResponseModel> UpdateUser(UserModel user)
        {
            GetUserResponseModel response = new GetUserResponseModel();
            try
            {
                if (user != null)
                {
                    if (!string.IsNullOrWhiteSpace(user.User_Password)) 
                    { 
                        user.User_Password = PasswordHelper.Hash(user, user.User_Password);
                    }
                    response = await repository.EditUser(user).ConfigureAwait(true);
                }
                else
                {
                    response.Status = false;
                    response.Message = "Update Failed";
                    response.StatusCode = 0;
                }
            }
            catch (Exception ex)
            {
                response.Status = false;
                response.Message = "Update Failed";
                response.StatusCode = 0;
                Console.WriteLine(ex.Message);
            }
            return response;
        }

        #endregion

        #region Delete User
        [Authorize(Roles = "Admin")]
        [HttpPost("DeleteUser", Name = "DeleteUser")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            if (User.FindFirst("sub")?.Value == id.ToString())
                return BadRequest("You can't delete your own account.");

            var ok = await repository.DeleteUser(id);
            return ok ? Ok() : NotFound();
        }
        #endregion
    }
}
