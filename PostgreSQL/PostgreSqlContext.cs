using Microsoft.EntityFrameworkCore;

class PostgreSqlContext : DbContext
{
    public DbSet<Statistics> Stats { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseNpgsql("Host=localhost; Port=5432; Database=ShopDb; Username=postgres; Password=postgres123;");
    }
}