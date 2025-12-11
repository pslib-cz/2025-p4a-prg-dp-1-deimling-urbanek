namespace SpravaUkolu.Commands;

/// <summary>
/// Příkaz pro přidání nového úkolu.
/// </summary>
public class AddTaskCommand : ICommand
{
    private readonly TaskList _taskList;
    private readonly string _description;
    private int _addedTaskId;

    public AddTaskCommand(TaskList taskList, string description)
    {
        _taskList = taskList;
        _description = description;
    }

    public void Execute()
    {
        _addedTaskId = _taskList.AddTask(_description);
    }

    public void Undo()
    {
        _taskList.RemoveTaskById(_addedTaskId);
    }
}
