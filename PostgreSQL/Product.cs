
public class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}

public class ActionLog
{
    public int Id { get; set; }
    public string ActionType { get; set; }
    public string Description { get; set; }
    public DateTime ExecutedAt { get; set; } = DateTime.Now;
}

public class Statistics
{
    public int Id { get; set; }
    public int AddedCount { get; set; }
    public int DeletedCount { get; set; }
}