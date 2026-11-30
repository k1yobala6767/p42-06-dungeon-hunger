// Игрок: где стоит, сколько у него здоровья, сытости и золота, что в руках и в сумке.

public class Player
{
    public const int MaxHealth = 20;            // здоровье в начале игры и его максимум
    public const int BaseAttack = 3;            // атака без оружия
    public const int MaxHunger = 50;            // сытость в начале игры и её максимум

    public int X { get; private set; }
    public int Y { get; private set; }
    public int Health { get; private set; }
    public int Gold { get; private set; }
    public int Steps { get; private set; }      // сколько шагов сделал игрок
    public Item Weapon { get; private set; }    // оружие в руках; null — оружия нет
    public Item Shield { get; private set; }    // надетая броня; null — брони нет
    public bool GodMode { get; private set; }   // режим бога (для отладки): урон не проходит
    public Inventory Bag { get; }               // сумка с предметами
    public int Kills { get; private set; }      // сколько монстров убил игрок
    public int Hunger { get; private set; }     // сытость; 0 — игрок голодает

    public Player(int x, int y)
    {
        X = x;
        Y = y;
        Health = MaxHealth;
        Hunger = MaxHunger;
        Bag = new Inventory();
    }

    // Игрок жив, пока у него осталось здоровье.
    public bool IsAlive => Health > 0;

    // Атака игрока: своя атака плюс сила оружия в руках.
    public int Attack
    {
        get
        {
            if (Weapon == null)
                return BaseAttack;
            return BaseAttack + Weapon.Power;
        }
    }

    // Броня игрока: сила надетой брони, без брони 0.
    public int Armor
    {
        get
        {
            if (Shield == null)
                return 0;
            return Shield.Power;
        }
    }

    // Ставит игрока на клетку (x, y). Стены здесь не проверяются.
    public void MoveTo(int x, int y)
    {
        X = x;
        Y = y;
        Steps++;
    }

    // Игрок получает урон. Здоровье не опускается ниже 0.
    public void TakeDamage(int amount)
    {
        if (GodMode)
            return;

        Health -= amount;
        if (Health < 0)
            Health = 0;
    }

    // Игрок лечится. Здоровье не поднимается выше MaxHealth.
    public void Heal(int amount)
    {
        Health += amount;
        if (Health > MaxHealth)
            Health = MaxHealth;
    }

    public void AddGold(int amount)
    {
        Gold += amount;
    }

    // Игрок платит amount золота. Если золота не хватает — возвращает false и ничего не списывает.
    public bool SpendGold(int amount)
    {
        if (amount > Gold)
            return false;
        Gold -= amount;
        return true;
    }

    // Прошёл ход: сытость уменьшается на 1. Если сытости уже нет, игрок голодает и теряет 1 HP.
    public void GetHungry()
    {
        if (Hunger > 0)
            Hunger--;
        else
            TakeDamage(1);
    }

    // Игрок поел: сытость растёт, но не выше MaxHunger.
    public void Feed(int amount)
    {
        Hunger += amount;
        if (Hunger > MaxHunger)
            Hunger = MaxHunger;
    }

    // Игрок убил ещё одного монстра.
    public void AddKill()
    {
        Kills++;
    }

    // Включает и выключает режим бога.
    public void ToggleGodMode()
    {
        GodMode = !GodMode;
    }

    // Берёт оружие в руки.
    public void Equip(Item weapon)
    {
        Weapon = weapon;
    }

    // Надевает броню.
    public void Wear(Item armor)
    {
        Shield = armor;
    }
}
