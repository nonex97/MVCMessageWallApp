using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

public class MVCMessageWallContext(DbContextOptions<MVCMessageWallContext> options) : IdentityDbContext<MVCMessageWall.Data.ApplicationUser>(options)
{
}
