using AbcWmsApi.Model;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AbcWmsApi.EF;

public class AbcDbContext : IdentityDbContext<ApplicationUser>
{
    public AbcDbContext(DbContextOptions<AbcDbContext> options) : base(options)
    {
    }

    public DbSet<WarehouseItem> WarehouseItems => Set<WarehouseItem>();
}
