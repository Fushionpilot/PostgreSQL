using System;
using System.Linq;

public class Program
{
    static void Main(string[] args)
    {
        try
        {
            using var sqlServer = new SqlServerContext();
            using var mySql = new MySqlContext();
            using var postgreSql = new PostgreSqlContext();

            sqlServer.Database.EnsureCreated();
            mySql.Database.EnsureCreated();
            postgreSql.Database.EnsureCreated();

            if (!postgreSql.Stats.Any())
            {
                postgreSql.Stats.Add(new Statistics { AddedCount = 0, DeletedCount = 0 });
                postgreSql.SaveChanges();
            }

            while (true)
            {
                Console.WriteLine("1 – Додати товар");
                Console.WriteLine("2 – Видалити товар");
                Console.WriteLine("3 – Вийти");
                Console.Write("Вибір: ");

                var choice = Console.ReadLine();

                if (choice == "1")
                {
                    Console.Write("Назва: ");
                    string name = Console.ReadLine();
                    Console.Write("Ціна: ");
                    decimal price = decimal.Parse(Console.ReadLine());

                    var p = new Product { Name = name, Price = price };
                    sqlServer.Products.Add(p);
                    sqlServer.SaveChanges();

                    mySql.Logs.Add(new ActionLog
                    {
                        ActionType = "ADD",
                        Description = $"Додано товар: {name} (ID: {p.Id})"
                    });
                    mySql.SaveChanges();

                    var s = postgreSql.Stats.First();
                    s.AddedCount++;
                    postgreSql.SaveChanges();

                    Console.WriteLine("Товар успішно додано всюди!");
                }
                else if (choice == "2")
                {
                    Console.Write("Введіть ID товару: ");
                    int id = int.Parse(Console.ReadLine());

                    var product = sqlServer.Products.Find(id);
                    if (product != null)
                    {
                        sqlServer.Products.Remove(product);
                        sqlServer.SaveChanges();

                        mySql.Logs.Add(new ActionLog
                        {
                            ActionType = "DELETE",
                            Description = $"Видалено товар з ID: {id}"
                        });
                        mySql.SaveChanges();

                        var s = postgreSql.Stats.First();
                        s.DeletedCount++;
                        postgreSql.SaveChanges();

                        Console.WriteLine("Товар видалено!");
                    }
                    else
                    {
                        Console.WriteLine("Товар не знайдено");
                    }
                }
                else if (choice == "3")
                    break;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Сталася помилка при запуску:");
            Console.WriteLine(ex.Message);
            Console.ReadLine();
        }
    }
}