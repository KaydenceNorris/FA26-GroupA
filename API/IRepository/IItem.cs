using AllianceInventoryApi.API.Models;
using AllianceInventoryApi.Models;
using AllianceInventoryApi.Repository;
using Microsoft.AspNetCore.Mvc;

namespace AllianceInventoryApi.API.IRepository
{
    public interface IItem
    {
        /// <summary>
        /// Returns a list of all items in the database
        /// </summary>
        /// <returns></returns>
        List<Item> GetAllItems();
        List<Item> RestockCheck();
        Task<Item> GetItemById(int Id);
        Task<GetItemResponseModel>AddItem(Item item);
        Task<ChangeStockResponseModel> AddSupplyStock(int itemId, int amountToAdd, string userEmail, int schoolId);
        Task<ChangeStockResponseModel> SubtractSupplyStock(int itemId, int amountToSubtract, string userEmail, int schoolId, string? reason);
        Task<GetItemResponseModel> UpdateItem(Item item, string userEmail);
        Task<bool>DeleteItem(int id);
        Task<Item> GetItemByItemId(int id);

    }
}
