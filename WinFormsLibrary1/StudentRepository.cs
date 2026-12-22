using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL
{
    public class StudentRepository
    {
        public async Task<List<Students>> LayDanhSachAsync()
        {
            using (var context = new QLSVDbContext())
            {
                return await context.Students.ToListAsync();
            }
        }

        public async Task ThemAsync(Students sv)
        {
            using (var context= new QLSVDbContext())
            {
                context.Students.Add(sv);
                await context.SaveChangesAsync();
            }
        }

        public async Task SuaAsync(Students sv)
        {
            using (var context= new QLSVDbContext())
            {
                context.Students.Update(sv);
                await context.SaveChangesAsync();
            }
        }

        public async Task XoaAsync(int id)
        {
            using (var context = new QLSVDbContext())
            {
                var sv = await context.Students.FindAsync(id);
                if (sv != null)
                {
                    context.Students.Remove(sv);
                    await context.SaveChangesAsync();
                }
            }
        }

    }
}