using AemEnersolSync.Models;
using Microsoft.EntityFrameworkCore;

namespace AemEnersolSync.Data;

public class AppDbContext : DbContext
{
    public DbSet<Platform> Platforms { get; set; }
    public DbSet<Well> Wells { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        options.UseSqlServer(
            @"Server=(localdb)\mssqllocaldb;Database=AemEnersolDb;Trusted_Connection=True;MultipleActiveResultSets=true");
    }
}