using System.Data;
using AllianceInventoryApi.API.Data;
using AllianceInventoryApi.API.IRepository;
using AllianceInventoryApi.API.Models;
using AllianceInventoryApi.IRepository;
using AllianceInventoryApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace AllianceInventoryApi.Repository
{
    public class UserDAL : IUser
    {
        private readonly InventoryDbContext _context;
        private readonly IConfiguration _config;
        public UserDAL(InventoryDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        #region Login User
        public async Task<LoginResponseModel> LoginUser(UserModel tokenData)
        {
            LoginResponseModel response = new LoginResponseModel();
            try
            {
                if (tokenData != null && !string.IsNullOrEmpty(tokenData.User_Password))
                {
                    var dbUser = await _context.User
                        .FirstOrDefaultAsync(x => x.User_Email == tokenData.User_Email && x.isActive);

                    if (dbUser != null && PasswordHelper.Verify(dbUser, tokenData.User_Password))
                    {
                        response.Status = true;
                        response.StatusCode = 200;
                        response.Message = "Login Success";
                        response.User = dbUser;
                        return response;
                    }
                    else
                    {
                        response.Status = false;
                        response.StatusCode = 500;
                        response.Message = "Login Failed";
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("LoginUser --- " + ex.Message);
                response.Status = false;
                response.StatusCode = 500;
            }
            return response;
        }
        #endregion

        #region FindUserByEmail
        public async Task<UserModel> FindUserByEmail(string email)
        {
            UserModel? user = null;

            try
            {
                if (!string.IsNullOrWhiteSpace(email))
                {
                    user = await Task.Run(() =>
                    {
                        var query = _context.User
                        .Where(x => x.User_Email == email)
                        .FirstOrDefault<UserModel>();

                        if (query != null)
                        {
                            return new UserModel
                            {
                                User_id = query.User_id,
                                User_Email = query.User_Email,
                                User_Password = query.User_Password,
                                User_Role = query.User_Role
                            };
                        }
                        return null;
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("FindUserByEmail --- " + ex.Message);
            }

            return user ?? new UserModel();
        }
        #endregion

        #region FindUserByID
        public async Task<UserModel> FindUserByID(int id)
        {
            UserModel? user = null;

            try
            {
                if (id > 0)
                {
                    user = await Task.Run(() =>
                    {
                        var query = _context.User
                        .Where(x => x.User_id == id)
                        .FirstOrDefault<UserModel>();

                        if (query != null)
                        {
                            return new UserModel
                            {
                                User_id = query.User_id,
                                User_Email = query.User_Email,
                                User_Password = query.User_Password,
                                User_Role = query.User_Role
                            };
                        }
                        return null;
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("FindUserByEmail --- " + ex.Message);
            }

            return user ?? new UserModel();
        }
        #endregion

        #region Add User
        public async Task<AddUserResponseModel> AddUser(UserModel user)
        {
            AddUserResponseModel response = new AddUserResponseModel();
            try
            {
                if (user != null)
                {
                    user.User_Password = PasswordHelper.Hash(user, user.User_Password);
                    _context.User.Add(user);
                    await _context.SaveChangesAsync();
                    response.Status = true;
                    response.StatusCode = 200;
                    response.Message = "User Added Successfully";
                    response.User = user;
                }
                else
                {
                    response.Status = false;
                    response.StatusCode = 400;
                    response.Message = "Invalid User Data";
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("AddUser --- " + ex.Message);
                response.Status = false;
                response.StatusCode = 500;
                response.Message = "Error Adding User";
            }
            return response;
        }
        #endregion

        #region GetAllUsers
        public List<UserModel> GetAllUsers()
        {
            var userList = new List<UserModel>();

            try
            {
                //query the database to get all of the active user
                var users = _context.User.Where(u => u.isActive).ToList();

                foreach (UserModel user in users)
                {
                    //get all of the object data to send back
                    userList.Add(new UserModel()
                    {
                        User_id = user.User_id,
                        User_Email = user.User_Email,
                        User_Password = user.User_Password,
                        User_Role = user.User_Role
                    });
                }

                return userList;
            }
            catch (Exception ex)
            {
                Console.WriteLine("GetAllItems --- " + ex.Message);
                throw;
            }
        }
        #endregion

        #region EditUser
        [HttpPost]
        [AllowAnonymous]
        public async Task<GetUserResponseModel> EditUser(UserModel user)
        {
            // Set up instance of Response Object
            var response = new GetUserResponseModel();

            try
            {
                // Get the one user
                var result = await _context.User.SingleOrDefaultAsync(u => u.User_id == user.User_id);


                // Check if result is null
                if (result == null)
                {
                    Console.WriteLine($"UpdateUserRecord--- User Not Found");
                    response.Status = false;
                    response.StatusCode = 500;
                    response.Message = "Update failed";
                    return response;
                }

                // load object w/ data want to change
                if (!string.IsNullOrWhiteSpace(user.User_Email))
                    result.User_Email = user.User_Email;

                if (!string.IsNullOrWhiteSpace(user.User_Password))
                    result.User_Password = user.User_Password;

                if (user.User_Role == "Admin" || user.User_Role == "User")
                    result.User_Role = user.User_Role;

                // save it in database
                await _context.SaveChangesAsync();

                // Response is good
                response.StatusCode = 200;
                response.Message = "Update successful";
                response.Status = true;
                response.User = result;

                return response;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"UpdateUser--- {ex.Message}");
                response.Status = false;
                response.StatusCode = 500;
                response.Message = "Update failed";
                return response;
            }
        }
        #endregion

        #region DeleteUser
          public async Task<bool> DeleteUser(int id)
        {
            var user = await _context.User.FindAsync(id);
            if (user == null) return false;
            user.isActive = false;
            await _context.SaveChangesAsync();
            return true;
        }
        #endregion
    }
}
