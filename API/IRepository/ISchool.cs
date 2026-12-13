using AllianceInventoryApi.Models;
namespace AllianceInventoryApi.IRepository
{
    public interface ISchool
    {
        public Task<List<SchoolModel>> GetAllSchools();
        public Task<SchoolModel> GetSchoolById(int id);
        public Task<bool> AddSchool(string name);
        Task<bool> UpdateSchool(int id, string name);
        Task<bool> DeleteSchool(int id);
    }
}
