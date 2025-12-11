namespace SpravaUkolu;

/// <summary>
/// Receiver - spravuje seznam úkolů a poskytuje operace nad ním.
/// Tato třída obsahuje veškerou logiku pro manipulaci s úkoly.
/// </summary>
public class TaskList
{
    private readonly List<Task> _tasks = new();
    private int _nextId = 1;

    /// <summary>
    /// Přidá nový úkol do seznamu.
    /// </summary>
    /// <param name="description">Popis úkolu</param>
    /// <returns>ID přidaného úkolu</returns>
    public int AddTask(string description)
    {
        var task = new Task(_nextId++, description);
        _tasks.Add(task);
        Console.WriteLine($"Úkol přidán: {task}");
        return task.Id;
    }

    /// <summary>
    /// Odstraní úkol podle ID.
    /// </summary>
    /// <param name="taskId">ID úkolu k odstranění</param>
    /// <returns>Odstraněný úkol nebo null</returns>
    public Task? RemoveTask(int taskId)
    {
        var task = _tasks.FirstOrDefault(t => t.Id == taskId);
        if (task != null)
        {
            _tasks.Remove(task);
            Console.WriteLine($"Úkol odstraněn: {task}");
            return task;
        }
        Console.WriteLine($"Úkol s ID {taskId} nenalezen.");
        return null;
    }

    /// <summary>
    /// Přidá zpět dříve odstraněný úkol.
    /// </summary>
    /// <param name="task">Úkol k obnovení</param>
    public void RestoreTask(Task task)
    {
        _tasks.Add(task);
        _tasks.Sort((a, b) => a.Id.CompareTo(b.Id));
        Console.WriteLine($"Úkol obnoven: {task}");
    }

    /// <summary>
    /// Označí úkol jako splněný.
    /// </summary>
    /// <param name="taskId">ID úkolu</param>
    /// <returns>True pokud byl úkol nalezen a označen</returns>
    public bool CompleteTask(int taskId)
    {
        var task = _tasks.FirstOrDefault(t => t.Id == taskId);
        if (task != null)
        {
            task.IsCompleted = true;
            Console.WriteLine($"Úkol dokončen: {task}");
            return true;
        }
        Console.WriteLine($"Úkol s ID {taskId} nenalezen.");
        return false;
    }

    /// <summary>
    /// Označí úkol jako nesplněný.
    /// </summary>
    /// <param name="taskId">ID úkolu</param>
    /// <returns>True pokud byl úkol nalezen</returns>
    public bool UncompleteTask(int taskId)
    {
        var task = _tasks.FirstOrDefault(t => t.Id == taskId);
        if (task != null)
        {
            task.IsCompleted = false;
            Console.WriteLine($"Úkol označen jako nedokončený: {task}");
            return true;
        }
        return false;
    }

    /// <summary>
    /// Vrátí úkol podle ID.
    /// </summary>
    public Task? GetTask(int taskId) => _tasks.FirstOrDefault(t => t.Id == taskId);

    /// <summary>
    /// Zobrazí všechny úkoly.
    /// </summary>
    public void ShowAllTasks()
    {
        if (_tasks.Count == 0)
        {
            Console.WriteLine("Seznam úkolů je prázdný.");
            return;
        }

        Console.WriteLine("\n=== Seznam úkolů ===");
        foreach (var task in _tasks.OrderBy(t => t.Id))
        {
            Console.WriteLine(task);
        }
        Console.WriteLine("====================\n");
    }

    /// <summary>
    /// Odstraní poslední přidaný úkol podle ID.
    /// </summary>
    /// <param name="taskId">ID úkolu k odstranění (pro undo)</param>
    public void RemoveTaskById(int taskId)
    {
        var task = _tasks.FirstOrDefault(t => t.Id == taskId);
        if (task != null)
        {
            _tasks.Remove(task);
            Console.WriteLine($"Přidání úkolu vráceno zpět: {task}");
        }
    }
}
