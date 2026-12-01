
namespace GameOfLife.Console.Interfaces;

public interface IConsoleTerminal
{
    bool HasKeyAvailable();
    ConsoleKey ReadKey();
    void ClearScreen();

}
