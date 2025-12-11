namespace SpravaUkolu.Commands;

/// <summary>
/// Příkaz pro označení úkolu jako splněného.
/// </summary>
public class CompleteTaskCommand : ICommand
{
    private readonly TaskList _taskList;
    private readonly int _taskId;
    private bool _wasCompleted;

    public CompleteTaskCommand(TaskList taskList, int taskId)
    {
        _taskList = taskList;
        _taskId = taskId;
    }

    public void Execute()
    {
        var task = _taskList.GetTask(_taskId);
        if (task != null)
        {
            _wasCompleted = task.IsCompleted;
            _taskList.CompleteTask(_taskId);
        }
    }

    public void Undo()
    {
        if (!_wasCompleted)
        {
            _taskList.UncompleteTask(_taskId);
        }
    }
}
