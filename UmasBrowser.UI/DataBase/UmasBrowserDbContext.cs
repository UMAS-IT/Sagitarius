using Microsoft.EntityFrameworkCore;
using UmasBrowser.UI.Entities;

namespace UmasBrowser.UI.DataBase
{
    public class UmasBrowserDbContext : DbContext
    {
        public UmasBrowserDbContext(DbContextOptions<UmasBrowserDbContext> options) : base(options)
        {
            
        }

        public DbSet<CompanyApp> CompanyApps { get; set; }
    }
}
