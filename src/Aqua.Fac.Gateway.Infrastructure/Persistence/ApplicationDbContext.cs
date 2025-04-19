using Aqua.Fac.Gateway.SharedKernel.Entities;
using Microsoft.EntityFrameworkCore;

namespace Aqua.Fac.Gateway.Infrastructure.Persistence
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
        {
        }
        public DbSet<tbl_user_info> tbl_User_Infos { get; set; }
        public DbSet<tbl_user_attendance> tbl_User_Attendances { get; set; }
        public DbSet<tbl_configuration> tbl_Configurations { get; set; }
    }
}
