using Microsoft.EntityFrameworkCore;
using ShoppingCartApi.Models;

namespace ShoppingCartApi.Data
{
public class ApplicationDbContext : DbContext
{
public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options): base(options)
{
}

public DbSet<User> Users { get; set; }

public DbSet<Product> Products { get; set; }

public DbSet<CartItem> CartItems { get; set; }
}
}
