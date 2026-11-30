// Старая версия Renderer: строка состояния и карта одним текстом.

public static class OldRenderer
{
    // Старая строка состояния.
    public static string Status(Game game)
    {
        Player player = game.Player;
        return "Здоровье: " + player.Health + ", золото: " + player.Gold + ", ход: " + game.Turn;
    }

    // Старая карта: все строки одним текстом и число стен внизу.
    public static string Map(Game game)
    {
        string text = "";
        string[] lines = Renderer.MapLines(game);
        for (int i = 0; i < lines.Length; i++)
            text += lines[i] + "\n";

        text += "Стен на карте: " + game.Map.CountWalls();
        return text;
    }
}
