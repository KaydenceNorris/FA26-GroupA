using System.Data;
using AllianceInventoryApi.API.Data;
using AllianceInventoryApi.API.Models;
using AllianceInventoryApi.IRepository;
using AllianceInventoryApi.Models;
using AllianceInventoryApi.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;


namespace AllianceInventoryApi.Repository
{
    public class SchoolDAL : ISchool
    {
        private readonly InventoryDbContext _context;

        private readonly IConfiguration _config;

        public SchoolDAL(InventoryDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }
        #region Get All Schools
        public async Task<List<SchoolModel>> GetAllSchools()
        {
            List<SchoolModel> schoolList = new List<SchoolModel>();
           try 
            {
                var schools = _context.School.Where(s => s.isActive).OrderBy(s => s.School_Name).ToList(); ;

                foreach (SchoolModel s in schools)
                {
                    //get all of the object data to send back
                    schoolList.Add(new SchoolModel()
                    {
                        School_Id = s.School_Id,
                        School_Name = s.School_Name,
                    });
                }

                return schoolList;
            }
            catch (Exception ex)
            {
                Console.WriteLine("GetAllSchools --- " + ex.Message);
                throw;
            }
        }
        #endregion

        #region Get School By Id
        public async Task<SchoolModel> GetSchoolById(int id)
        {
            SchoolModel? RequestedItem = null;

            try
            {
                if (id > 0)
                {
                    RequestedItem = await Task.Run(() =>
                    {
                        var query = _context.School.SingleOrDefault(x => x.School_Id == id);

                        if (query != null)
                        {
                            return new SchoolModel
                            {
                                School_Id = query.School_Id,
                                School_Name = query.School_Name,
                            };
                        }
                        return new SchoolModel();
                    });

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            return RequestedItem ?? new SchoolModel();
        }
        #endregion

        #region Add school
        public async Task<bool> AddSchool(string name)
        {
            name = name.Trim();
            if (string.IsNullOrEmpty(name)) return false;

            // don't allow the same school twice
            bool exists = await _context.School.AnyAsync(s => s.School_Name == name);
            if (exists) return false;

            _context.School.Add(new SchoolModel { School_Name = name });
            await _context.SaveChangesAsync();
            return true;
        }
        #endregion

        #region Edit School
        public async Task<bool> UpdateSchool(int id, string name)
        {
            name = name?.Trim() ?? "";
            if (name == "") return false;

            var school = await _context.School.FindAsync(id);
            if (school == null) return false;

            // another school already using this name?
            bool taken = await _context.School.AnyAsync(s => s.School_Name == name && s.School_Id != id);
            if (taken) return false;

            school.School_Name = name;
            await _context.SaveChangesAsync();
            return true;
        }
        #endregion

        #region Delete School
        public async Task<bool> DeleteSchool(int id)
        {
            var school = await _context.School.FindAsync(id);
            if (school == null) return false;

            school.isActive = false;
            await _context.SaveChangesAsync();
            return true;
        }
        #endregion
    }
}
