using System.Text.Json.Serialization;
using Alliance_Webapp.Models;
using Alliance_Webapp.Pages;
using Alliance_Webapp.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SkiaSharp;
using ZXing;
using ZXing.SkiaSharp;

namespace Alliance_Webapp.Controllers
{
    public class ItemController : Controller
    {
        private record StockResponse(bool Status, int StatusCode, string? Message);
        private readonly IHttpClientFactory _httpClientFactory;
        private record ApiItemResponse(bool Status, int StatusCode, string? Message);
        public IConfiguration _configuration;
        public ItemController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }
        public async Task<IActionResult> Index()
        {
            GetAllItemsResponseModel ResponseModel = null;
            try
            {
                var strSerializedData = string.Empty;
                ServiceHelper objService = new ServiceHelper();
                string response = await objService.GetRequest(strSerializedData, ConstantValues.GetAllItems, false, string.Empty).ConfigureAwait(true);
                ResponseModel = JsonConvert.DeserializeObject<GetAllItemsResponseModel>(response);
            }
            catch (Exception ex)
            {
                Console.WriteLine("GetAllItems API " + ex.Message);
            }
            return View(ResponseModel);
        }
        #region Item Detail
        [HttpGet]
        public async Task<IActionResult> ItemDetail(int id)
        {
            GetItemResponseModel ResponseModel = null;
            try
            {
                var strSerializedData = string.Empty;
                ServiceHelper objService = new ServiceHelper();
                string response = await objService.GetRequest(strSerializedData, ConstantValues.GetItemById + "?Id=" + id, false, string.Empty).ConfigureAwait(true);
                ResponseModel = JsonConvert.DeserializeObject<GetItemResponseModel>(response);
                // Get all schools for the dropdown
                string schoolsJson = await objService.GetRequest(string.Empty, ConstantValues.GetAllSchools, false, string.Empty).ConfigureAwait(true);
                var schools = JsonConvert.DeserializeObject<GetAllSchoolsResponseModel>(schoolsJson);
                ViewBag.Schools = schools?.Schools ?? new List<SchoolModel>();
            }
            catch (Exception ex)
            {
                Console.WriteLine("GetItem API" + ex.Message);
            }
            return View(ResponseModel);
        }
        #endregion

        #region change stock
        // Theese three methods are used to add or subtract stock from an item. They call the ChangeStock method, which handles the actual API request and error handling.

        [HttpPost]
        [ValidateAntiForgeryToken]
        public Task<IActionResult> AddStock(int itemId, int amount, int schoolId) =>
            ChangeStock("Item/AddSupplyStock", "amountToAdd", itemId, amount, schoolId, "Added");

        [HttpPost]
        [ValidateAntiForgeryToken]
        public Task<IActionResult> SubtractStock(int itemId, int amount, int schoolId, string reason) =>
            ChangeStock("Item/SubtractSupplyStock", "amountToSubtract", itemId, amount, schoolId, "Removed", reason);

        private async Task<IActionResult> ChangeStock(string route, string amountName, int itemId, int amount, int schoolId, string verb, string? reason = null)
        {
            if (amount <= 0)
            {
                TempData["Error"] = "Enter a number greater than 0.";
                return RedirectToAction("Details", new { id = itemId });
            }

            var client = _httpClientFactory.CreateClient("Api");
            try
            {
                var url = $"{route}?itemId={itemId}&{amountName}={amount}&schoolId={schoolId}";

                if (!string.IsNullOrWhiteSpace(reason))
                    url += "&reason=" + Uri.EscapeDataString(reason);

                var response = await client.PostAsync(url, null);
                // the numbers go in the URL, with no request body

                if (!response.IsSuccessStatusCode)
                {
                    Console.WriteLine("Stock API error: " + (int)response.StatusCode + " "
                        + await response.Content.ReadAsStringAsync());
                    TempData["Error"] = "Could not update the stock.";
                }
                else
                {
                    var result = await response.Content.ReadFromJsonAsync<StockResponse>();
                    if (result != null && result.Status)
                        TempData["Message"] = $"{verb} {amount}.";
                    else
                        TempData["Error"] = result?.Message ?? "Could not update the stock.";
                }
            }
            catch (HttpRequestException)
            {
                TempData["Error"] = "Could not reach the server. Please try again.";
            }

            return RedirectToAction("ItemDetail", new { id = itemId });
        }
        #endregion

        #region add item
        public IActionResult AddItem() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddItem([Bind("Item_Name,Item_Desc,Item_Notes,Item_Unit_Amount,Item_Low_ALert_Number,Item_Purchase_Date,Item_Service_Date,Item_Serial_Number")] Item item, IFormFile? imageFile)
        {
            if (!ModelState.IsValid) return View(item);

            if (imageFile != null && imageFile.Length > 0)
            {
                if (!imageFile.ContentType.StartsWith("image/"))
                {
                    ViewBag.ErrorMessage = "Please choose an image file.";
                    return View(item);
                }
                if (imageFile.Length > 5 * 1024 * 1024)   // 5 MB
                {
                    ViewBag.ErrorMessage = "The image must be under 5 MB.";
                    return View(item);
                }

                using var ms = new MemoryStream();
                await imageFile.CopyToAsync(ms);
                item.Item_Image = ms.ToArray();

            }
            var client = _httpClientFactory.CreateClient("Api");

            HttpResponseMessage message;
            try
            {
                message = await client.PostAsJsonAsync("Item/AddItem", item);   // must match the API's route
            }
            catch (HttpRequestException)
            {
                ViewBag.ErrorMessage = "Could not reach the server. Please try again.";
                return View(item);
            }

            if (!message.IsSuccessStatusCode)
            {
                Console.WriteLine("AddItem API error: " + (int)message.StatusCode + " "
                    + await message.Content.ReadAsStringAsync());
                ViewBag.ErrorMessage = "Could not create the item. Please try again.";
                return View(item);
            }

            var result = await message.Content.ReadFromJsonAsync<ApiItemResponse>();

            if (result == null || !result.Status || result.StatusCode != 200)
            {
                ViewBag.ErrorMessage = result?.Message ?? "Could not create the item.";
                return View(item);
            }

            TempData["Message"] = $"Added {item.Item_Name}.";
            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region edit item
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> EditItem(int id)
        {
            var client = _httpClientFactory.CreateClient("Api");
            var response = await client.GetFromJsonAsync<GetItemResponseModel>($"Item/GetItemByItemId?Id={id}");

            Item? item = response?.Item;
            if (item == null) return NotFound();
            return View(item);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> EditItem(Item model, IFormFile? imageFile)
        {
            // Only send an image if a new one was chosen; null means "keep the old one"
            model.Item_Image = null;
            if (imageFile != null && imageFile.Length > 0)
            {
                using var ms = new MemoryStream();
                await imageFile.CopyToAsync(ms);
                model.Item_Image = ms.ToArray();
            }

            var client = _httpClientFactory.CreateClient("Api");
            var result = await client.PostAsJsonAsync("Item/UpdateItem", model);

            if (!result.IsSuccessStatusCode)
            {
                TempData["Error"] = "Could not save changes.";
                return View(model);
            }

            TempData["Message"] = "Item updated.";
            return RedirectToAction("ItemDetail", new { id = model.Item_ID });
        }
        #endregion

        #region barcode
        [HttpGet]
        public ActionResult Barcode(int id, int serialnumber)
        {
            // error handling: if the serial number is 0, return an error message and redirect to the index page
            if (serialnumber == 0)
            {
                TempData["Error"] = "Cannot Make Barcode. Does the item have a serial number?";
                return RedirectToAction("ItemDetail", new { id = id });
            }

            string text = serialnumber.ToString();

            var writer = new BarcodeWriter
            {
                Format = BarcodeFormat.CODABAR,
                Options = new ZXing.Common.EncodingOptions { Width = 400, Height = 150, Margin = 10 }
            };

            using var bitmap = writer.Write(text);
            using var image = SKImage.FromBitmap(bitmap);
            using var data = image.Encode(SKEncodedImageFormat.Png, 100);

            return File(data.ToArray(), "image/png", $"barcode-{text}.png");
        }
        #endregion

        #region DeleteItem
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteItem(int id)
        {
            var client = _httpClientFactory.CreateClient("Api");   // same as your EditItem POST
            var resp = await client.PostAsync($"Item/DeleteItem?id={id}", null);

            TempData[resp.IsSuccessStatusCode ? "Message" : "Error"] =
                resp.IsSuccessStatusCode ? "Item deleted." : "Could not delete the item.";
            return RedirectToAction("Index");
        }
        #endregion 
    }

}

