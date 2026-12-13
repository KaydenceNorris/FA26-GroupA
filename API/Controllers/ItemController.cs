using AllianceInventoryApi.API.Data;
using AllianceInventoryApi.API.IRepository;
using AllianceInventoryApi.API.Models;
using AllianceInventoryApi.API.Repository;
using AllianceInventoryApi.Models;
using AllianceInventoryApi.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace AllianceInventoryApi.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [AllowAnonymous]
    public class ItemController : Controller
    {
        // private readonly IUser repository;
        private readonly IItem repository;

        //context for the database connection
        private readonly InventoryDbContext context;

        //variable for holding the configuration data for login authentication
        private IConfiguration config;

        public ItemController(IItem repo, IConfiguration config)
        {
            repository = repo;
            this.config = config;
        }


        #region Get All Items
        /// <summary>
        /// Method to return all items from the database
        /// </summary>
        /// <returns></returns>
        [HttpGet("GetAllItems", Name = "GetAllItems")]
        [AllowAnonymous]
        public async Task<GetAllItemResponseModel> GetAllItems()
        {
            GetAllItemResponseModel response = new GetAllItemResponseModel();

            //set up a list to hold the list of trips we will get back from the database
            List<Item> itemList = new List<Item>();
            try
            {
                itemList = repository.GetAllItems();

                //check the list isn't empty
                if (itemList.Count != 0)
                {
                    response.Status = true;
                    response.StatusCode = 200;
                    response.ItemList = itemList;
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

        #region Restock Email
        [HttpGet("RestockEmail", Name = "RestockEmail")]
        [AllowAnonymous]
        public async Task<RestockEmailResponseModel> RestockEmail()
        {
            RestockEmailResponseModel response = new RestockEmailResponseModel();
            List<Item> RestockList = new List<Item>();
            RestockFormat RestockEmail = new RestockFormat();
            try
            {
                RestockList = repository.RestockCheck();

                if (RestockList.Count != 0)
                {
                    RestockEmail.EmailText = RestockEmail.Beggining;
                    foreach (Item restock in RestockList)
                    {
                        RestockEmail.EmailText += $"{restock.Item_Name} | ID: {restock.Item_Serial_Number} | {restock.Item_Unit_Amount}/{restock.Item_Low_ALert_Number}\n";
                    }
                    RestockEmail.EmailText += RestockEmail.End;

                    //Find how to send email, it goes here

                    /*if (Email sends right)
                    response.Status = True;
                    response.StatusCode = 200;
                    response.Message = "Check Success, Email Sent With Restockables"
                    response.Email = RestockEmail.EmailText
                    
                     else 
                    { 
                     response.Status = False;
                     response.Status Code = 0;
                     response.Message = "Check Success, Email Send Failed."
                     }
                     */
                }
                else
                {
                    response.Status = true;
                    response.StatusCode = 200;
                    response.Message = "Check Success, No Restockables found";
                    response.Email = "";
                }
            }
            catch (Exception ex)
            {
                response.Status = false;
                response.StatusCode = 0;
                response.Message = "Check Failure, Unable to Send";
                response.Email = null;
            }
            return response;
        }
        #endregion

        #region Get Item

        [HttpGet("GetItem", Name = "GetItem")]
        [AllowAnonymous]
        public async Task<GetItemResponseModel> GetItemById(int Id)
        {
            GetItemResponseModel response = new GetItemResponseModel();
            try
            {
                if (Id > 0)
                {
                    Item RequestedItem = await repository.GetItemById(Id).ConfigureAwait(true);

                    if (RequestedItem != null)
                    {
                        response.Status = true;
                        response.StatusCode = 200;
                        response.Item = RequestedItem;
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
                    response.Message = "Serial # Invalid";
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


        [HttpGet("GetItemByItemId", Name = "GetItemByItemId")]
        [AllowAnonymous]
        public async Task<GetItemResponseModel> GetItemByItemId(int Id)
        {
            GetItemResponseModel response = new GetItemResponseModel();
            try
            {
                if (Id > 0)
                {
                    Item RequestedItem = await repository.GetItemByItemId(Id).ConfigureAwait(true);

                    if (RequestedItem != null)
                    {
                        response.Status = true;
                        response.StatusCode = 200;
                        response.Item = RequestedItem;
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
                    response.Message = "Item id invalid";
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

        #region Create Item
        [HttpPost("AddItem", Name = "AddItem")]
        public async Task<GetItemResponseModel> AddItem(Item item)
        {
            GetItemResponseModel response = new GetItemResponseModel();
            try
            {
                if (item != null)
                {
                    response = await repository.AddItem(item).ConfigureAwait(true);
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

        #region Add Supply Stock
        [HttpPost("AddSupplyStock", Name = "AddSupplyStock")]
        public async Task<ChangeStockResponseModel> AddSupplyStock(int itemId, int amountToAdd, int schoolId)
        {
            ChangeStockResponseModel response = new ChangeStockResponseModel();
            try
            {
                if (itemId > 0 && amountToAdd > 0)
                {
                    string userEmail = User.FindFirst("email")!.Value;

                    response = await repository.AddSupplyStock(itemId, amountToAdd, userEmail, schoolId).ConfigureAwait(true);
                }
                else
                {
                    response.Status = false;
                    response.Message = "Add Supply Stock Failed";
                    response.StatusCode = 0;
                }
            }
            catch (Exception ex)
            {
                response.Status = false;
                response.Message = "Add Supply Stock Failed";
                response.StatusCode = 0;
                Console.WriteLine(ex.Message);
            }
            return response;
        }
        #endregion

        #region Subtract Supply Stock
        [HttpPost("SubtractSupplyStock", Name = "SubtractSupplyStock")]
        public async Task<ChangeStockResponseModel> SubtractSupplyStock(int itemId, int amountToSubtract, int schoolId, string? reason)
{
    ChangeStockResponseModel response = new ChangeStockResponseModel();
    try
    {
        // a check-out must have one of the two allowed reasons
        if (reason != "Lab Day" && reason != "Practice")
        {
            response.Status = false;
            response.Message = "Please choose a reason.";
            response.StatusCode = 0;
            return response;
        }

        if (itemId > 0 && amountToSubtract > 0)
        {
            string userEmail = User.FindFirst("email")!.Value;

            response = await repository.SubtractSupplyStock(itemId, amountToSubtract, userEmail, schoolId, reason).ConfigureAwait(true);
        }
        else
        {
            response.Status = false;
            response.Message = "Subtract Supply Stock Failed";
            response.StatusCode = 0;
        }
    }
    catch (Exception ex)
    {
        response.Status = false;
        response.Message = "Subtract Supply Stock Failed";
        response.StatusCode = 0;
        Console.WriteLine(ex.Message);
    }
    return response;
}
        #endregion

        #region Edit Item
        [Authorize(Roles = "Admin")]
        [HttpPost("UpdateItem", Name = "UpdateItem")]
        public async Task<GetItemResponseModel> UpdateItem(Item item)
        {
            // set up response object
            var response = new GetItemResponseModel();

            // check for null user object
            if (item == null)
            {
                response.Status = false;
                response.StatusCode = 500;
                response.Message = "invalid request";
                return response;
            }

            try
            {
                var userEmail = User.FindFirst("email")?.Value ?? "";
                var updateResult = await repository.UpdateItem(item, userEmail).ConfigureAwait(true);

                // Check status
                if (updateResult == null || updateResult.StatusCode == 500)
                {
                    response.Status = false;
                    response.StatusCode = 500;
                    response.Message = "invalid request";
                    return response;
                }

                // Prep response object
                response.Status = true;
                response.StatusCode = 200;
                response.Message = "Update Successful";


                response.Item = updateResult.Item;


                //return
                return response;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"UpdateItem -- {ex.Message}");
                response.Status = false;
                response.StatusCode = 500;
                response.Message = "invalid request";
                return response;
            }
        }
        #endregion

        #region DeleteItem
        [Authorize(Roles = "Admin")]
        [HttpPost("DeleteItem", Name = "DeleteItem")]
        public async Task<IActionResult> DeleteItem(int id)
        {
            var ok = await repository.DeleteItem(id);
            return ok ? Ok() : NotFound();
        }
        #endregion
    }
}
