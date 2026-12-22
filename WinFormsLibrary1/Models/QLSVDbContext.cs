using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Models
{
    public class QLSVDbContext : DbContext
    {
        public DbSet<Students> Students { get; set; }
            protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=QBAO\SQLEXPRESS;Database=QuanLySinhVien3LayerDB;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }
}
