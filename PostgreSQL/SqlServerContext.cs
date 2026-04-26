using Microsoft.EntityFrameworkCore;

class SqlServerContext : DbContext
{
    public DbSet<Product> Products { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Server=localhost,1433; Database=ShopDb; User Id=sa; Password=YourStrong!Pass123; TrustServerCertificate=True;");
    }
}