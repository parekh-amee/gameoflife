using GameOfLife.Console.Interfaces;

namespace GameOfLife.Tests.Fakes;

public class FakeConsoleTerminal : IConsoleTerminal
{
    public bool KeyAvailable { get; set; }
    public ConsoleKey Key { get; set; }
    public bool ScreenCleared { get; private set; }
    public bool HasKeyAvailable()
    {
        return KeyAvailable;
    }
    public ConsoleKey ReadKey()
    {
        return Key;
    }
    public void ClearScreen()
    {
        ScreenCleared = true;
    }
}
