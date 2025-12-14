using Microsoft.EntityFrameworkCore;
using FinalExam.Models;

namespace FinalExam.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<MataKuliah> MataKuliah { get; set; }
        public DbSet<Tugas> Tugas { get; set; }
        public DbSet<StatistikTugas> StatistikTugas { get; set; }
    }
}
