using HerryWijayaPortfolio2026.Models.ToDoList;
using Microsoft.EntityFrameworkCore;

namespace HerryWijayaPortfolio2026.Data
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
