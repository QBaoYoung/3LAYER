using DAL;
using DAL.Models;

namespace BLL
{
    public class StudentService
    {
        private readonly StudentRepository _repo;

        public StudentService(StudentRepository repo)
        {
            _repo = repo;
        }

        public Task<List<Students>> LayDanhSachAsync() => _repo.LayDanhSachAsync();

        public async Task ThemAsync(string fullName, double grade)
        {
            
            await _repo.ThemAsync(new Students { FullName = fullName.Trim(), Grade = grade });
        }

        public async Task SuaAsync(int id, string fullName, double grade)
        {
            await _repo.SuaAsync(new Students { Id = id, FullName = fullName.Trim(), Grade = grade });
        }

        public Task XoaAsync(int id) => _repo.XoaAsync(id);

      
    }
}