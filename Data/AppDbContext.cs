using Microsoft.EntityFrameworkCore;
using Variant8App.Models;

namespace Variant8App.Data;

public class AppDbContext : DbContext
{
    public DbSet<Subscription> Subscriptions => Set<Subscription>();

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        var folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Variant8App");
        Directory.CreateDirectory(folder);
        options.UseSqlite(new System.Data.Common.DbConnectionStringBuilder { ["Data Source"] = Path.Combine(folder, "subscriptions.db") }.ToString());
    }
}
