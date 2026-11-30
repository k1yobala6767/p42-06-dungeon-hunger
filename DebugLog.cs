// Отладочный журнал: печатает, что происходит в игре. Был нужен, пока игру писали.

public static class DebugLog
{
    public static bool Enabled = false;         // true — сообщения журнала печатаются

    static int _count;                          // сколько сообщений напечатано

    // Печатает сообщение журнала, если журнал включён.
    public static void Write(string text)
    {
        if (!Enabled)
            return;

        _count++;
        Console.WriteLine("[DEBUG " + _count + "] " + text);
    }

    // Состояние игры одной строкой.
    public static string Dump(Game game)
    {
        return "игрок (" + game.Player.X + ", " + game.Player.Y + "), HP " + game.Player.Health +
               ", ход " + game.Turn + ", монстров " + game.Monsters.Length;
    }
}
