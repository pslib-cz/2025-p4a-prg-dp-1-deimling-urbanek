using SpravaUkolu;
using SpravaUkolu.Commands;

Console.OutputEncoding = System.Text.Encoding.UTF8;

// Inicializace komponent
var taskList = new TaskList();
var invoker = new CommandInvoker();

Console.WriteLine("=================================");
Console.WriteLine("   Správa osobního seznamu úkolů");
Console.WriteLine("=================================\n");

ShowHelp();

// Hlavní smyčka programu - čte příkazy od uživatele
while (true)
{
    Console.Write("\n> ");
    var input = Console.ReadLine()?.Trim();

    if (string.IsNullOrEmpty(input))
        continue;

    var parts = input.Split(' ', 2);
    var command = parts[0].ToLower();
    var argument = parts.Length > 1 ? parts[1] : string.Empty;

    // Zpracování příkazů - pouze parsování vstupu
    // Logika změn seznamu je delegována na příkazy
    switch (command)
    {
        case "pridat":
        case "add":
            if (string.IsNullOrWhiteSpace(argument))
            {
                Console.WriteLine("Použití: pridat <popis úkolu>");
                break;
            }
            invoker.ExecuteCommand(new AddTaskCommand(taskList, argument));
            break;

        case "odstranit":
        case "remove":
            if (!int.TryParse(argument, out int removeId))
            {
                Console.WriteLine("Použití: odstranit <ID úkolu>");
                break;
            }
            invoker.ExecuteCommand(new RemoveTaskCommand(taskList, removeId));
            break;

        case "splneno":
        case "complete":
            if (!int.TryParse(argument, out int completeId))
            {
                Console.WriteLine("Použití: splneno <ID úkolu>");
                break;
            }
            invoker.ExecuteCommand(new CompleteTaskCommand(taskList, completeId));
            break;

        case "seznam":
        case "list":
            taskList.ShowAllTasks();
            break;

        case "zpet":
        case "undo":
            invoker.Undo();
            break;

        case "napoveda":
        case "help":
            ShowHelp();
            break;

        case "konec":
        case "exit":
            Console.WriteLine("Nashledanou!");
            return;

        default:
            Console.WriteLine($"Neznámý příkaz: {command}");
            Console.WriteLine("Napište 'napoveda' pro zobrazení dostupných příkazů.");
            break;
    }
}

void ShowHelp()
{
    Console.WriteLine("Dostupné příkazy:");
    Console.WriteLine("  pridat <popis>    - Přidá nový úkol");
    Console.WriteLine("  odstranit <ID>    - Odstraní úkol podle ID");
    Console.WriteLine("  splneno <ID>      - Označí úkol jako splněný");
    Console.WriteLine("  seznam            - Zobrazí všechny úkoly");
    Console.WriteLine("  zpet              - Vrátí poslední operaci zpět");
    Console.WriteLine("  napoveda          - Zobrazí tuto nápovědu");
    Console.WriteLine("  konec             - Ukončí program");
}