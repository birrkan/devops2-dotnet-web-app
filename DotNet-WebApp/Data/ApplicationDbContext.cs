/* to Create the Database Context, define the context for EF Core*/

using Microsoft.EntityFrameworkCore;
using DotNet_WebApp.Models;

namespace DotNet_WebApp.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Note> Notes { get; set; }
    }
}
