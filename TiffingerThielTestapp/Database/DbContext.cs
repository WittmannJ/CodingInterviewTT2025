using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TiffingerThielTestapp.Domain;
using Microsoft.EntityFrameworkCore;

namespace TiffingerThielTestapp.Database
{       

    public class ProductDbContext : DbContext
    {
        public ProductDbContext(DbContextOptions<ProductDbContext> options) : base(options) { }

        public DbSet<Product> Products { get; set; }
        public DbSet<ProductAttribute> ProductAttributes { get; set; }
    }


}
