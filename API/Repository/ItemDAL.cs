using System.Data;
using AllianceInventoryApi.API.Data;
using AllianceInventoryApi.API.IRepository;
using AllianceInventoryApi.API.Models;
using AllianceInventoryApi.IRepository;
using AllianceInventoryApi.Models;
using AllianceInventoryApi.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace AllianceInventoryApi.API.Repository
{
    public class ItemDAL : IItem
    {
        private readonly InventoryDbContext _context;

        private readonly IConfiguration _config;

        public ItemDAL(InventoryDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }
        #region GetAllItem
        public List<Item> GetAllItems()
        {
            var itemList = new List<Item>();

            try
            {
                //query the database to get all of the active Items
                var items = _context.Item.Where(i => i.isActive).ToList();

                foreach (Item item in items)
                {
                    //get all of the object data to send back
                    itemList.Add(new Item()
                    {
                        Item_ID = item.Item_ID,
                        Item_Desc = item.Item_Desc,
                        Item_Name = item.Item_Name,
                        Item_Low_ALert_Number = item.Item_Low_ALert_Number,
                        Item_Notes = item.Item_Notes,
                        Item_Purchase_Date = item.Item_Purchase_Date,
                        Item_Serial_Number = item.Item_Serial_Number,
                        Item_Service_Date = item.Item_Service_Date,
                        Item_Unit_Amount = item.Item_Unit_Amount,
                    });
                }

                return itemList;
            }
            catch (Exception ex)
            {
                Console.WriteLine("GetAllItems --- " + ex.Message);
                throw;
            }
        }
        #endregion

        #region Get Item
        public async Task<Item> GetItemById(int Id)
        {
            Item? RequestedItem = null;

            try
            {
                if (Id > 0)
                {
                    RequestedItem = await Task.Run(() =>
                    {
                        var query = _context.Item.SingleOrDefault(x => x.Item_Serial_Number == Id);

                        if (query != null)
                        {
                            return new Item
                            {
                                Item_ID = query.Item_ID,
                                Item_Serial_Number = query.Item_Serial_Number,
                                Item_Name = query.Item_Name,
                                Item_Desc = query.Item_Desc,
                                Item_Notes = query.Item_Notes,
                                Item_Image = query.Item_Image,
                                Item_Unit_Amount = query.Item_Unit_Amount,
                                Item_Low_ALert_Number = query.Item_Low_ALert_Number,
                                Item_Purchase_Date = query.Item_Purchase_Date,
                                Item_Service_Date = query.Item_Service_Date
                            };
                        }
                        return new Item();
                    });

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            return RequestedItem ?? new Item();
        }

        public async Task<Item> GetItemByItemId(int id)
        {
            var item = await _context.Item.FirstOrDefaultAsync(x => x.Item_ID == id);
            return item ?? new Item();
        }
        #endregion

        #region Create item
        public async Task<GetItemResponseModel> AddItem(Item item)
        {
            GetItemResponseModel response = new GetItemResponseModel();
            try
            {
                // Very basic check. Most of the verification should be done on the front end, but we should still check for nulls here.
                if (item == null)
                {
                    response.Status = false;
                    response.StatusCode = 400;
                    response.Message = "Item name is required.";
                    return response;
                }

                // Basic duplicate check.
                var name = item.Item_Name.Trim();
                var exists = await _context.Item
                    .AnyAsync(i => i.Item_Name.ToLower() == name.ToLower());
                if (exists)
                {
                    response.Status = false;
                    response.StatusCode = 409;
                    response.Message = "An item with that name already exists.";
                    return response;
                }

                // build a fresh item from the checked values
                Item newItem = new Item
                {
                    Item_Name = item.Item_Name,
                    Item_Unit_Amount = item.Item_Unit_Amount,
                    Item_Image = item.Item_Image,
                    Item_Desc = item.Item_Desc,
                    Item_Purchase_Date = item.Item_Purchase_Date,
                    Item_Low_ALert_Number = item.Item_Low_ALert_Number,
                    Item_Service_Date = item.Item_Service_Date,
                    Item_Serial_Number = item.Item_Serial_Number,
                    Item_Notes = item.Item_Notes
                };

                _context.Item.Add(newItem);
                await _context.SaveChangesAsync();

                response.Status = true;
                response.StatusCode = 200;
                response.Message = "Item created.";
                return response;
            }
            catch (Exception ex)
            {
                Console.WriteLine("CreateItem --- " + ex.Message);
                response.Status = false;
                response.StatusCode = 500;
                response.Message = "Could not create the item.";
                response.Item = null;
                return response;
            }
        }



        #endregion

        #region Restock Email
public List<Item> RestockCheck()
        {
            List<Item>? itemList = GetAllItems();
            List<Item>? RestockList = new List<Item>();
            try
            {
                foreach (Item item in itemList)
                {
                    if (item.Item_Unit_Amount <= item.Item_Low_ALert_Number)
                    {
                        RestockList.Add(item);
                    }
                }
                return RestockList;
            }
            catch (Exception ex)
            { //Should Only fail if GetAll Items does first, but good to call it out anyway.
                Console.Write("RestockCheck --- " + ex.Message);
                RestockList = null;
                throw;
            }
        }
        #endregion

        #region AddSuplyStock
        public async Task<ChangeStockResponseModel> AddSupplyStock(int itemId, int amountToAdd, string userEmail, int schoolId  )
        {
            var item = await _context.Item.FindAsync(itemId);
            if (item == null)
            {
                return new ChangeStockResponseModel
                {
                    Status = false,
                    StatusCode = 404,
                    Message = "Item not found."
                };
            }

            int oldAmount = item.Item_Unit_Amount ?? 0;
            item.Item_Unit_Amount = oldAmount + amountToAdd;

            if (!await AddStockRecord(item, userEmail, oldAmount, item.Item_Unit_Amount.Value, schoolId))
            {
                return new ChangeStockResponseModel
                {
                    Status = false,
                    StatusCode = 401,
                    Message = "User not found."
                };
            }

            await _context.SaveChangesAsync();   // saves the new amount and the record together

            return new ChangeStockResponseModel
            {
                Status = true,
                StatusCode = 200,
                Message = "Supply stock added.",
                Item = item
            };
        }
        #endregion

        #region SubtractSupplyStock 
        public async Task<ChangeStockResponseModel> SubtractSupplyStock(int itemId, int amountToSubtract, string userEmail, int schoolId, string? reason)
        {
            var item = await _context.Item.FindAsync(itemId);
            if (item == null)
            {
                return new ChangeStockResponseModel
                {
                    Status = false,
                    StatusCode = 404,
                    Message = "Item not found."
                };
            }

            int oldAmount = item.Item_Unit_Amount ?? 0;
            if (oldAmount < amountToSubtract)
            {
                return new ChangeStockResponseModel
                {
                    Status = false,
                    StatusCode = 400,
                    Message = "Not enough stock to subtract the requested amount."
                };
            }

            item.Item_Unit_Amount = oldAmount - amountToSubtract;

            if (!await AddStockRecord(item, userEmail, oldAmount, item.Item_Unit_Amount.Value, schoolId, reason))
            {
                return new ChangeStockResponseModel
                {
                    Status = false,
                    StatusCode = 401,
                    Message = "User not found."
                };
            }

            await _context.SaveChangesAsync();

            return new ChangeStockResponseModel
            {
                Status = true,
                StatusCode = 200,
                Message = "Supply stock subtracted.",
                Item = item
            };
        }
        #endregion

        #region AddStockRecord
        public async Task<bool> AddStockRecord(Item item, string userEmail, int oldAmount, int newAmount, int schoolId, string? reason = null)
        {
            // finding user id by email
            var user = await _context.User.FirstOrDefaultAsync(u => u.User_Email == userEmail);
            if (user == null) return false;

            var school = await _context.School.FindAsync(schoolId); 
            string schoolName = school?.School_Name ?? $"School #{schoolId}";

            // finding change in stock amount
            int change = newAmount - oldAmount;

            // adding a new transaction record to the database
            _context.Edits.Add(new TransactionModel
            {
                Item_Id = item.Item_ID,
                User_Id = user.User_id,
                Transaction_Type = schoolName,
                Transaction_Date = DateTime.UtcNow,
                Change_Desc = change > 0 ? $"Added {change} to stock" : $"Removed {-change} from stock",
                Old_Value = oldAmount.ToString(),
                New_Value = newAmount.ToString(),
                Reason = reason
            });
            return true;
        }

        public async Task<bool> AddEditRecord(int itemId, string userEmail, string field, string? oldVal, string? newVal)
        {
            var user = await _context.User.FirstOrDefaultAsync(u => u.User_Email == userEmail);
            if (user == null) return false;

            _context.Edits.Add(new TransactionModel
            {
                Item_Id = itemId,
                User_Id = user.User_id,
                Transaction_Type = "Item Edit",            // not a school, so a plain label
                Transaction_Date = DateTime.UtcNow,
                Change_Desc = $"Changed {field}",          // must NOT end in "to stock"/"from stock"
                Old_Value = oldVal ?? "",
                New_Value = newVal ?? "",
            });
            return true;
        }
        #endregion

        #region Edit Item
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<GetItemResponseModel> UpdateItem(Item item, string userEmail)
        {
            var response = new GetItemResponseModel();

            try
            {
                var result = await _context.Item.SingleOrDefaultAsync(i => i.Item_ID == item.Item_ID);

                if (result == null)
                {
                    Console.WriteLine("UpdateItem--- Item Not Found");
                    response.Status = false;
                    response.StatusCode = 500;
                    response.Message = "Update failed";
                    return response;
                }

                // Log one row for each field that changed. This must run BEFORE
                // the new values are copied onto `result`, or the old values are gone.
                async Task Log(string field, object? oldVal, object? newVal)
                {
                    var o = oldVal?.ToString() ?? "";
                    var n = newVal?.ToString() ?? "";
                    if (o != n)
                        await AddEditRecord(result.Item_ID, userEmail, field, o, n);
                }

                await Log("name", result.Item_Name, item.Item_Name);
                await Log("description", result.Item_Desc, item.Item_Desc);
                await Log("notes", result.Item_Notes, item.Item_Notes);
                await Log("serial number", result.Item_Serial_Number, item.Item_Serial_Number);
                await Log("low alert amount", result.Item_Low_ALert_Number, item.Item_Low_ALert_Number);
                await Log("purchase date", result.Item_Purchase_Date, item.Item_Purchase_Date);
                await Log("service date", result.Item_Service_Date, item.Item_Service_Date);

                // load object w/ data want to change
                result.Item_Name = item.Item_Name;
                result.Item_Desc = item.Item_Desc;
                result.Item_Low_ALert_Number = item.Item_Low_ALert_Number;
                result.Item_Notes = item.Item_Notes;
                result.Item_Purchase_Date = item.Item_Purchase_Date;
                result.Item_Service_Date = item.Item_Service_Date;
                result.Item_Serial_Number = item.Item_Serial_Number;

                if (item.Item_Image != null && item.Item_Image.Length > 0)
                    result.Item_Image = item.Item_Image;

                // saves the item changes AND the log rows in one go
                await _context.SaveChangesAsync();

                response.StatusCode = 200;
                response.Message = "Update successful";
                response.Status = true;
                response.Item = result;
                return response;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"UpdateItem--- {ex.Message}");
                response.Status = false;
                response.StatusCode = 500;
                response.Message = "Update failed";
                return response;
            }
        }
        #endregion

        #region DeleteItem
        public async Task<bool> DeleteItem(int id)
        {
            var item = await _context.Item.FindAsync(id);
            if (item == null) return false;
            item.isActive = false;
            await _context.SaveChangesAsync();
            return true;
        }
        #endregion
    }
}
