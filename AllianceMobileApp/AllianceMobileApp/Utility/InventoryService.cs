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
        private readonly HttpContext _context;
        private readonly IHttpClientFactory _factory;
        private readonly HttpClient _httpClient;
        private readonly JsonSerializerOptions _jsonSerializerOptions;

        public InventoryService(IHttpClientFactory factory, HttpClient httpClient)
        {
            _factory = factory;
            _httpClient = httpClient;
            _jsonSerializerOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = true
            };
        }
        private record ApiLoginResponse(bool Status, string? Message, string? AuthToken);
        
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
            var client = _factory.CreateClient("Api");
            
            HttpResponseMessage response;
            try
            {
                response = await client.PostAsJsonAsync("User/LoginUser", userModel);
            }
            catch (HttpRequestException)
            {
                await Shell.Current.DisplayAlertAsync("Whoops!", "Seems we can't reach the Server right now", "Close");
                return null;
            }
            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                await Shell.Current.DisplayAlertAsync("Whoops!", "Invalid Email or Password", "Close");
                return null;
            }
            response.EnsureSuccessStatusCode();

            var login = await response.Content.ReadFromJsonAsync<LoginResponseModel>();
            if (login == null || !login.Status || string.IsNullOrEmpty(login.AuthToken)) 
            {
                await Shell.Current.DisplayAlertAsync("Whoops!", "Invalid Email or Password", "Close");
                return null;
            }

            //Read Token User Details
            var jwt = new JwtSecurityTokenHandler().ReadJwtToken(login.AuthToken);
            var email = jwt.Claims.FirstOrDefault(c => c.Type == "email")?.Value;
            var role = jwt.Claims.FirstOrDefault(c => c.Type == "role")?.Value;

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(role))
            {
                await Shell.Current.DisplayAlertAsync("Whoops!", "The Login Token was Missing User details.", "Close");
                return null;
            }

            var claims = new List<Claim>
            {
                new(ClaimTypes.Name, email),
                new(ClaimTypes.Role, role)
            };
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            var properties = new AuthenticationProperties
            {
                ExpiresUtc = new DateTimeOffset(jwt.ValidTo)
            };
            properties.StoreTokens(new[]
            {
                new AuthenticationToken { Name = "access_token", Value = login.AuthToken}
            });

            //Line Trouble, Won't Build due to context.
            await _context.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity), properties);

            return login;

            //{
            //    var jsonContent = new StringContent(JsonSerializer.Serialize(userModel, _jsonSerializerOptions), Encoding.UTF8, "application/json");
            //    using var response = await _httpClient.PostAsync("User/LoginUser", jsonContent);
            //    await using var responseStream = await response.Content.ReadAsStreamAsync();
            //    var User = await JsonSerializer.DeserializeAsync<LoginResponseModel>(responseStream, _jsonSerializerOptions);
            //    if (User == null)
            //    {
            //        throw new Exception("Failed to deserialize");
            //    }
            //    return User;
            //}

        }
        #endregion
    }
}
