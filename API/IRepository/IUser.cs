using AllianceInventoryApi.API.Data;
using AllianceInventoryApi.API.Models;
using AllianceInventoryApi.Models;

namespace AllianceInventoryApi.IRepository
{
    public interface IUser
    {
        Task<LoginResponseModel> LoginUser(UserModel tokenData);
        Task<UserModel> FindUserByEmail(string email);
        Task<UserModel> FindUserByID(int id);
        Task<AddUserResponseModel> AddUser(UserModel user);
        List<UserModel> GetAllUsers();
        Task<GetUserResponseModel> EditUser(UserModel user);
        Task<bool> DeleteUser(int id);

    }
}
