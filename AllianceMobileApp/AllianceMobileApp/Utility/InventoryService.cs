using AllianceMobileApp.Model;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using System.IdentityModel.Tokens.Jwt;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text;
using System.Text.Json;

namespace AllianceMobileApp.Utility
{
    public class InventoryService : IInventoryService
    {
        private readonly HttpClient _httpClient;
        private readonly JsonSerializerOptions _jsonSerializerOptions;

        public InventoryService(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _jsonSerializerOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = true
            };
        }
        
        #region Add Supply Stock
        public async Task<ChangeStockResponseModel> AddSupplyStock(int item_Id, int amountToAdd)
        {
            SupplyStockModel pram = new SupplyStockModel(item_Id, amountToAdd);
            var jsonContent = new StringContent(JsonSerializer.Serialize(pram, _jsonSerializerOptions), Encoding.UTF8, "application/json");
            using var response = await _httpClient.PostAsync($"Item/AddSupplyStock?itemId={item_Id}&amountToAdd={amountToAdd}", jsonContent);
            await using var responseStream = await response.Content.ReadAsStreamAsync();
            var Stock = await JsonSerializer.DeserializeAsync<ChangeStockResponseModel>(responseStream, _jsonSerializerOptions);
            if (Stock == null)
            {
                throw new Exception("Failed to deserialize");
            }
            return Stock;
        }
#endregion

        #region Remove Supply Stock
        public async Task<ChangeStockResponseModel> RemoveSupplyStock(int item_Id, int amountToRemove)
        {
            SupplyStockModel pram = new SupplyStockModel(item_Id, amountToRemove);
            var jsonContent = new StringContent(JsonSerializer.Serialize(pram, _jsonSerializerOptions), Encoding.UTF8, "application/json");
            using var response = await _httpClient.PostAsync($"Item/SubtractSupplyStock?itemId={item_Id}&amountToSubtract={amountToRemove}", jsonContent);
            await using var responseStream = await response.Content.ReadAsStreamAsync();
            var Stock = await JsonSerializer.DeserializeAsync<ChangeStockResponseModel>(responseStream, _jsonSerializerOptions);
            if (Stock == null)
            {
                throw new Exception("Failed to deserialize");
            }
            return Stock;
        }
#endregion

        #region Get Item by Serial
        public async Task<GetItemResponseModel> GetItem(int Id)
        {
            //var JsonContent = new StringContent(JsonSerializer.Serialize(Id, _jsonSerializerOptions), Encoding.UTF8, "application/json");
            using var response = await _httpClient.GetAsync($"Item/GetItem?={Id}");
            if(response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                return null;
            }
            response.EnsureSuccessStatusCode();
            await using var responseStream = await response.Content.ReadAsStreamAsync();
            var Item = await JsonSerializer.DeserializeAsync<GetItemResponseModel>(responseStream, _jsonSerializerOptions);
            if (Item == null)
            {
                throw new Exception("Failed to deserialize");
            }
            return Item;
        }
        #endregion

        #region Get Items
        public async Task<GetAllItemsResponseModel> GetItemsAsync()
        {
            using var response = await _httpClient.GetAsync("Item/GetAllItems");
            response.EnsureSuccessStatusCode();
            using var responseStream = await response.Content.ReadAsStreamAsync();
            var Items = await JsonSerializer.DeserializeAsync<GetAllItemsResponseModel>(responseStream, _jsonSerializerOptions);
            if (Items == null)
            {
                throw new Exception("Failed to deserialize");
            }
            return Items;
        }
        #endregion

        #region Login
        public async Task<LoginResponseModel?> Login(UserModel userModel)
        {
            try
            {
                
                var jsonContent = new StringContent(JsonSerializer.Serialize(userModel, _jsonSerializerOptions), Encoding.UTF8, "application/json");
                using var response = await _httpClient.PostAsync("User/LoginUser", jsonContent);
                await using var responseStream = await response.Content.ReadAsStreamAsync();
                var User = await JsonSerializer.DeserializeAsync<LoginResponseModel>(responseStream, _jsonSerializerOptions);
                if (User.StatusCode != 200 || User.User == null)
                {
                    await Shell.Current.DisplayAlertAsync("Error", "Invalid Username And Password", "Close");
                }
                return User;
            }
            catch (HttpRequestException)
            {
                await Shell.Current.DisplayAlertAsync("Error", "Server Not Connected!", "Close");
                return null;
            }

        }
        #endregion
    }
}
