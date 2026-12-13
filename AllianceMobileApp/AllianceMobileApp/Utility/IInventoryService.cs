using AllianceMobileApp.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace AllianceMobileApp.Utility
{
    public interface IInventoryService
    {
        
        Task<GetAllItemsResponseModel> GetItemsAsync();

        Task<GetItemResponseModel> GetItem(int Id);

        Task<LoginResponseModel> Login(UserModel userModel);
        
        
        Task<ChangeStockResponseModel> AddSupplyStock(int item_Id, int amountToAdd);

        Task<ChangeStockResponseModel> RemoveSupplyStock(int item_Id, int amountToAdd);
        
    }
}
