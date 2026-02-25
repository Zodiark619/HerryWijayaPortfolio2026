using HerryWijayaPortfolio2026API.Models.ToDoList;
using Microsoft.EntityFrameworkCore;

namespace HerryWijayaPortfolio2026API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<ToDo> ToDo { get; set; }
    }
}
