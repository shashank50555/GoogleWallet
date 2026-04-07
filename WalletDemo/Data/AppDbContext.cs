using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using WalletDemo.Models;

namespace WalletDemo.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<UserStamp> UserStamps { get; set; }
    }
}