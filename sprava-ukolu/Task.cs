namespace SpravaUkolu;

/// <summary>
/// Reprezentuje úkol v seznamu úkolů.
/// </summary>
public class Task
{
    public int Id { get; }
    public string Description { get; }
    public bool IsCompleted { get; set; }

    public Task(int id, string description, bool isCompleted = false)
    {
        Id = id;
        Description = description;
        IsCompleted = isCompleted;
    }

    public override string ToString()
    {
        string status = IsCompleted ? "[✓]" : "[ ]";
        return $"{Id}. {status} {Description}";
    }
}
