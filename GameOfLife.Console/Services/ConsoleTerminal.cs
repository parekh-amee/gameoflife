using GameOfLife.Console.Interfaces;
namespace GameOfLife.Console;

public class ConsoleTerminal : IConsoleTerminal
{
    public bool HasKeyAvailable()
    {
        return global::System.Console.KeyAvailable;
    }

    public ConsoleKey ReadKey()
    {
        return global::System.Console.ReadKey(intercept: true).Key;
    }

    public void ClearScreen()
    {
        global::System.Console.Clear();
        global::System.Console.SetCursorPosition(0, 0);
    }

    public void SetCursorVisible(bool visible)
    {
        global::System.Console.CursorVisible = visible;
    }
}
