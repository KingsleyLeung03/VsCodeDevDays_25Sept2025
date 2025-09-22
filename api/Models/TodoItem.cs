namespace api;

public class TodoItem
{
    public long Id { get; set; }
    public string? Name { get; set; }
    public DateTimeOffset? CompletedAt { get; set; }
}