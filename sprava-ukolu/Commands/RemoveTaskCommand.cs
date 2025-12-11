namespace SpravaUkolu.Commands;

/// <summary>
/// Příkaz pro odstranění úkolu.
/// </summary>
public class RemoveTaskCommand : ICommand
{
    private readonly TaskList _taskList;
    private readonly int _taskId;
    private Task? _removedTask;

    public RemoveTaskCommand(TaskList taskList, int taskId)
    {
        _taskList = taskList;
        _taskId = taskId;
    }

    public void Execute()
    {
        _removedTask = _taskList.RemoveTask(_taskId);
    }

    public void Undo()
    {
        if (_removedTask != null)
        {
            _taskList.RestoreTask(_removedTask);
        }
    }
}
