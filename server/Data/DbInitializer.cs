using Microsoft.AspNetCore.Identity;
using PcMate.Api.Models;

namespace PcMate.Api.Data;
public static class DbInitializer
{
    public static void Initialize(AppDbContext context, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
    {
        // ensure roles
        if (!roleManager.RoleExistsAsync("Admin").Result)
        {
            roleManager.CreateAsync(new IdentityRole("Admin")).Wait();
        }

        if (!context.Products.Any())
        {
            var products = new Product[] {
                new Product{Sku="cpu-i7", Title="Intel Core i7 13700K", Subtitle="12 cores, 20 threads", Price=34900, Stock=10},
                new Product{Sku="gpu-rtx4070", Title="NVIDIA RTX 4070", Subtitle="12GB GDDR6X", Price=59900, Stock=5},
                new Product{Sku="ram-32gb", Title="Corsair Vengeance 32GB", Subtitle="DDR5 5600MHz", Price=9999, Stock=25},
                new Product{Sku="ssd-1tb", Title="Samsung NVMe 1TB", Subtitle="Gen4 NVMe SSD", Price=7999, Stock=50}
            };
            context.Products.AddRange(products);
            context.SaveChanges();
        }
    }
}
