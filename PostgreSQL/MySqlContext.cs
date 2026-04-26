using Microsoft.EntityFrameworkCore;

class MySqlContext : DbContext
{
    public DbSet<ActionLog> Logs { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        var connectionString = "server=localhost; port=3306; database=ShopDb; user=root; password=root123;";
        optionsBuilder.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
    }
}