using Alliance_Webapp.Models;
using Alliance_Webapp.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Alliance_Webapp.Controllers
{
    [Authorize(Roles = "Admin")]
    public class SchoolController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public SchoolController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        #region add school
        [HttpGet]
        public IActionResult AddSchool()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> AddSchool(string schoolName)
        {
            if (string.IsNullOrWhiteSpace(schoolName))
            {
                ViewBag.ErrorMessage = "Please enter a school name.";
                return View();
            }

            try
            {
                var client = _httpClientFactory.CreateClient("Api");
                var resp = await client.PostAsync(
                    $"School/AddSchool?name={Uri.EscapeDataString(schoolName)}", null);
                Console.WriteLine($"AddSchool API response: {(int)resp.StatusCode} {resp.StatusCode}");

                if (resp.IsSuccessStatusCode)
                {
                    TempData["Message"] = "School added.";
                    return RedirectToAction("AddSchool");
                }

                ViewBag.ErrorMessage = "Could not add the school. Is the name already in the list?";
                return View();
            }
            catch (Exception ex)
            {
                Console.WriteLine("AddSchool --- " + ex.Message);
                ViewBag.ErrorMessage = "Something went wrong. Please try again.";
                return View();
            }
        }
        #endregion

        #region ViewSchools
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var schools = new GetAllSchoolsResponseModel();
            try
            {
                var objService = new ServiceHelper();
                string json = await objService.GetRequest(string.Empty, ConstantValues.GetAllSchools, false, string.Empty).ConfigureAwait(true);
                Console.WriteLine("Schools JSON: " + json);
                schools = JsonConvert.DeserializeObject<GetAllSchoolsResponseModel>(json);
            }
            catch (Exception ex)
            {
                Console.WriteLine("School Index --- " + ex.Message);
            }

            return View(schools);
        }
        #endregion

        #region Edit School
        [HttpGet]
        public async Task<IActionResult> EditSchool(int id)
        {
            GetSchoolResponseModel? school = new GetSchoolResponseModel();
            try
            {
                var objService = new ServiceHelper();
                string json = await objService.GetRequest(string.Empty, ConstantValues.GetSchoolByID + "?schoolId=" + id, false, string.Empty).ConfigureAwait(true);
                school = JsonConvert.DeserializeObject<GetSchoolResponseModel>(json);
                //school = result?.Schools?.FirstOrDefault(s => s.School_ID == id);
            }
            catch (Exception ex)
            {
                Console.WriteLine("EditSchool GET --- " + ex.Message);
            }

            if (school == null)
            {
                TempData["Error"] = "School not found.";
                return RedirectToAction("Index");
            }

            return View(school);
        }

        [HttpPost]
        public async Task<IActionResult> EditSchool(int id, string schoolName)
        {
            var client = _httpClientFactory.CreateClient("Api");
            var resp = await client.PostAsync(
                $"School/UpdateSchool?id={id}&name={Uri.EscapeDataString(schoolName ?? "")}", null);

            if (resp.IsSuccessStatusCode)
            {
                TempData["Message"] = "School updated.";
                return RedirectToAction("Index");
            }

            TempData["Error"] = "Could not update the school. Is the name empty or already used?";
            return RedirectToAction("EditSchool", new { id });
        }
        #endregion

        #region
        [HttpPost]
        public async Task<IActionResult> DeleteSchool(int id)
        {
            var client = _httpClientFactory.CreateClient("Api");
            var resp = await client.PostAsync($"School/DeleteSchool?id={id}", null);

            TempData[resp.IsSuccessStatusCode ? "Message" : "Error"] =
                resp.IsSuccessStatusCode ? "School deleted." : "Could not delete the school.";
            return RedirectToAction("Index");
        }
        #endregion
    }
}