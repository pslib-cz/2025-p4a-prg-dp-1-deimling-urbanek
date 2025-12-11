namespace SpravaUkolu.Commands;

/// <summary>
/// Rozhraní pro všechny příkazy.
/// Definuje metody pro provedení a zrušení operace.
/// </summary>
public interface ICommand
{
    /// <summary>
    /// Provede příkaz.
    /// </summary>
    void Execute();

    /// <summary>
    /// Vrátí provedený příkaz zpět.
    /// </summary>
    void Undo();
}
