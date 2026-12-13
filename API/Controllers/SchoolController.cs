using AllianceInventoryApi.API.Data;
using AllianceInventoryApi.API.IRepository;
using AllianceInventoryApi.API.Models;
using AllianceInventoryApi.API.Repository;
using AllianceInventoryApi.IRepository;
using AllianceInventoryApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AllianceInventoryApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [AllowAnonymous]
    public class SchoolController : Controller
    {
        private readonly ISchool repository;
        private readonly InventoryDbContext context;
        private IConfiguration config;
        public SchoolController(ISchool repo, IConfiguration config)
        {
            repository = repo;
            this.config = config;
        }
        #region Get All Schools
        [HttpGet("GetAllSchools", Name = "GetAllSchools")]
        [AllowAnonymous]
        public async Task<GetAllSchoolResponseModel> GetAllSchools()
        {
            GetAllSchoolResponseModel response = new GetAllSchoolResponseModel();

            //set up a list to hold the list of schools we will get back from the database
            List<SchoolModel> schoolList = new List<SchoolModel>();
            try
            {
                schoolList = await repository.GetAllSchools();

                //check the list isn't empty
                if (schoolList.Count != 0)
                {
                    response.Status = true;
                    response.StatusCode = 200;
                    response.Schools = schoolList;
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

        #region get school by id
        [HttpGet("GetSchoolById", Name = "GetSchoolById")]
        [AllowAnonymous]
        public async Task<GetSchoolResponseModel> GetSchoolById(int schoolId)
        {
            GetSchoolResponseModel response = new GetSchoolResponseModel();
            try
            {
                var school = await repository.GetSchoolById(schoolId).ConfigureAwait(true);
                if (school != null)
                {
                    response.Status = true;
                    response.StatusCode = 200;
                    response.school = school;
                }
                else
                {
                    response.Status = false;
                    response.Message = "School not found";
                    response.StatusCode = 404;
                }
            }
            catch (Exception ex)
            {
                response.Status = false;
                response.Message = "Error retrieving school";
                response.StatusCode = 500;
                Console.WriteLine(ex.Message);
            }
            return response;
        }
        #endregion

        #region add school
        [Authorize(Roles = "Admin")]
        [HttpPost("AddSchool", Name = "AddSchool")]
        public async Task<IActionResult> AddSchool(string name)
        {
            if (!await repository.AddSchool(name))
                return BadRequest("Could not add school (empty name or it already exists).");

            return Ok();
        }
        #endregion

        #region EditSchool
        [Authorize(Roles = "Admin")]
        [HttpPost("UpdateSchool", Name = "UpdateSchool")]
        public async Task<IActionResult> UpdateSchool(int id, string name)
        {
            if (!await repository.UpdateSchool(id, name))
                return BadRequest("Could not update school (not found, empty name, or name already used).");

            return Ok();
        }
        #endregion

        #region
        [Authorize(Roles = "Admin")]
        [HttpPost("DeleteSchool", Name = "DeleteSchool")]
        public async Task<IActionResult> DeleteSchool(int id)
        {
            if (!await repository.DeleteSchool(id))
                return NotFound();

            return Ok();
        }
        #endregion
    }
}
