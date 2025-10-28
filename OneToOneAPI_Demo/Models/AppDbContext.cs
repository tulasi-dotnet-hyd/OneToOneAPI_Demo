using Microsoft.EntityFrameworkCore;

namespace OneToOneAPI_Demo.Models
{
    public class AppDbContext:DbContext
    {

        
            public AppDbContext(DbContextOptions<AppDbContext> options)
                : base(options)
            {
            }

            public DbSet<Person> Persons { get; set; }
            public DbSet<Passport> Passports { get; set; }
        }

    }

