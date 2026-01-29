using DemoMongo.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace DemoMongo.Data
{
    public class MyContext(DbContextOptions options): DbContext(options)
    {
        public DbSet<Movie> movies { get; set; }
    }
}
