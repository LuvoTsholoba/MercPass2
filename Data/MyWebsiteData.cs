using MercPass.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace MercPass2.Data

{
    public class MyWebsiteData:IdentityDbContext
    {
        public MyWebsiteData(DbContextOptions<MyWebsiteData> options) : base(options)
        {

        }
        public DbSet<Merchandiser> Merchandisers { get; set; }
        public DbSet<PassOut> passOuts { get; set; }
        public DbSet<Manager> managers { get; set; }
    }
}
