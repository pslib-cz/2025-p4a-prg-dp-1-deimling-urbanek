using SpravaUkolu.Commands;

namespace SpravaUkolu;

/// <summary>
/// Invoker - spravuje a provádí příkazy.
/// Udržuje historii provedených příkazů pro funkci undo.
/// </summary>
public class CommandInvoker
{
    private readonly Stack<ICommand> _commandHistory = new();

    /// <summary>
    /// Provede příkaz a uloží ho do historie.
    /// </summary>
    /// <param name="command">Příkaz k provedení</param>
    public void ExecuteCommand(ICommand command)
    {
        command.Execute();
        _commandHistory.Push(command);
    }

    /// <summary>
    /// Vrátí poslední provedený příkaz zpět.
    /// </summary>
    public void Undo()
    {
        if (_commandHistory.Count == 0)
        {
            Console.WriteLine("Žádná operace k vrácení zpět.");
            return;
        }

        var command = _commandHistory.Pop();
        command.Undo();
    }

    /// <summary>
    /// Vrátí počet příkazů v historii.
    /// </summary>
    public int HistoryCount => _commandHistory.Count;
}
