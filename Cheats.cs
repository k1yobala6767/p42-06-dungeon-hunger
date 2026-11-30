// Читы для отладки: чтобы проверять игру, не проходя её целиком.

public static class Cheats
{
    public const int GoldAmount = 100;          // сколько золота даёт команда gold

    // Команда gold: игрок получает GoldAmount золота.
    public static string GiveGold(Game game)
    {
        game.Player.AddGold(GoldAmount);
        return "Чит: +" + GoldAmount + " зол.";
    }

    // Команда tp XY: игрок переносится на клетку (X, Y). Например, tp 68 — на клетку (6, 8).
    public static string Teleport(Game game, int number)
    {
        int x = number / 10;
        int y = number % 10;
        if (game.Map.IsWall(x, y))
            return "Чит: там стена.";

        game.Player.MoveTo(x, y);
        return "Чит: вы на клетке (" + x + ", " + y + ").";
    }
}
