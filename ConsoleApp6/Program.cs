using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

// ============================================================
//  ТЕКСТОВЫЙ РОГАЛИК (практическая работа №6)
//  Читы (вводятся в любой момент, когда игра ждёт ввод):
//    6467    - Зеркальная броня (отражает весь урон врагу)
//    Зеркало - Молоточек (9999 урона сквозь защиту)
//  Секретный босс: на 64 ходу введите  Мневники
// ============================================================

// ---------- Генератор случайных чисел ----------
static class Dice
{
    public static Random Rnd = new Random();

    // true с вероятностью chance (от 0.0 до 1.0)
    public static bool Chance(double chance)
    {
        return Rnd.NextDouble() < chance;
    }

    // случайное целое от min до max (включительно)
    public static int Next(int min, int max)
    {
        return Rnd.Next(min, max + 1);
    }
}

// ---------- Предметы ----------
abstract class Item
{
    public string Name { get; protected set; }

    public abstract string Describe();
}

class Weapon : Item
{
    public int Damage { get; private set; }

    public Weapon(string name, int damage)
    {
        Name = name;
        Damage = damage;
    }

    public override string Describe()
    {
        return "Оружие \"" + Name + "\" (урон: " + Damage + ")";
    }
}

class Armor : Item
{
    public int Defense { get; private set; }

    public Armor(string name, int defense)
    {
        Name = name;
        Defense = defense;
    }

    public override string Describe()
    {
        return "Доспех \"" + Name + "\" (защита: " + Defense + ")";
    }
}

// Фабрика, которая создаёт случайные предметы
static class ItemFactory
{
    private static string[] weaponNames = { "Ржавый меч", "Топор", "Булава", "Копьё", "Кинжал", "Секира", "Клеймор" };
    private static string[] armorNames = { "Кольчуга", "Латы", "Кожаный жилет", "Щит и шлем", "Мифриловая броня", "Чешуйчатый доспех" };

    public static Weapon CreateWeapon()
    {
        string name = weaponNames.OrderBy(x => Dice.Rnd.Next()).First();
        return new Weapon(name, Dice.Next(6, 20));
    }

    public static Armor CreateArmor()
    {
        string name = armorNames.OrderBy(x => Dice.Rnd.Next()).First();
        return new Armor(name, Dice.Next(2, 10));
    }
}

// ---------- Игрок ----------
class Player
{
    public int Hp { get; private set; }
    public int MaxHp { get; private set; }
    public Weapon Weapon { get; set; }
    public Armor Armor { get; set; }

    public bool IsFrozen { get; set; }      // пропускает следующий ход
    public bool IsDefending { get; set; }   // выбрал защиту в этом ходу
    public bool HasMirror { get; set; }     // зеркальная броня (чит)
    public bool HasHammer { get; set; }     // молоточек (чит)
    public int MedKits { get; set; }        // аптечки (только в секретном бою)

    public bool IsAlive
    {
        get { return Hp > 0; }
    }

    public Player()
    {
        MaxHp = 100;
        Hp = MaxHp;
        Weapon = new Weapon("Деревянный меч", 10);
        Armor = new Armor("Кожаная куртка", 4);
    }

    public void TakeDamage(int damage)
    {
        Hp -= damage;
        if (Hp < 0) Hp = 0;
    }

    public void Heal(int amount)
    {
        Hp += amount;
        if (Hp > MaxHp) Hp = MaxHp;
    }

    public void FullHeal()
    {
        Hp = MaxHp;
    }

    // Сколько урона игрок наносит врагу
    public int GetAttackDamage(Enemy enemy)
    {
        if (HasHammer)
        {
            return 9999; // молоточек бьёт сквозь любую защиту
        }
        int damage = Weapon.Damage - enemy.Defense;
        if (damage < 1) damage = 1;
        return damage;
    }
}

// ---------- Враги ----------
abstract class Enemy
{
    public string Name { get; protected set; }
    public int Hp { get; protected set; }
    public int MaxHp { get; protected set; }
    public int Attack { get; protected set; }
    public int Defense { get; protected set; }

    public bool IsAlive
    {
        get { return Hp > 0; }
    }

    protected Enemy(string name, int hp, int attack, int defense)
    {
        Name = name;
        Hp = hp;
        MaxHp = hp;
        Attack = attack;
        Defense = defense;
    }

    public void TakeDamage(int damage)
    {
        Hp -= damage;
        if (Hp < 0) Hp = 0;
    }

    // Считает урон атаки. note - пояснение (крит и т.п.)
    public virtual int RollDamage(out string note)
    {
        note = "";
        return Attack;
    }

    // Игнорирует ли эта атака защиту игрока
    public virtual bool IgnoresArmor()
    {
        return false;
    }

    // Шанс заморозки игрока
    public virtual double FreezeChance
    {
        get { return 0; }
    }
}

// Гоблин: может нанести критический удар
class Goblin : Enemy
{
    public const double BaseCritChance = 0.20;
    protected double critChance;

    public Goblin() : this("Гоблин", 1.0, 1.0, 1.0, 0.0)
    {
    }

    protected Goblin(string name, double hpMul, double atkMul, double defMul, double critBonus)
        : base(name, (int)Math.Round(40 * hpMul), (int)Math.Round(10 * atkMul), (int)Math.Round(3 * defMul))
    {
        critChance = BaseCritChance + critBonus;
    }

    public override int RollDamage(out string note)
    {
        note = "";
        if (Dice.Chance(critChance))
        {
            note = " КРИТИЧЕСКИЙ УДАР!";
            return Attack * 2;
        }
        return Attack;
    }
}

// Скелет: игнорирует защиту игрока
class Skeleton : Enemy
{
    protected double freezeChance;

    public Skeleton() : this("Скелет", 1.0, 1.0, 1.0, 0.0)
    {
    }

    protected Skeleton(string name, double hpMul, double atkMul, double defMul, double freeze)
        : base(name, (int)Math.Round(50 * hpMul), (int)Math.Round(9 * atkMul), (int)Math.Round(4 * defMul))
    {
        freezeChance = freeze;
    }

    public override bool IgnoresArmor()
    {
        return true;
    }

    public override double FreezeChance
    {
        get { return freezeChance; }
    }
}

// Маг: может заморозить игрока
class Mage : Enemy
{
    public const double BaseFreezeChance = 0.25;
    protected double freezeChance;

    public Mage() : this("Маг", 1.0, 1.0, 1.0, 0.0)
    {
    }

    protected Mage(string name, double hpMul, double atkMul, double defMul, double freezeBonus)
        : base(name, (int)Math.Round(35 * hpMul), (int)Math.Round(11 * atkMul), (int)Math.Round(2 * defMul))
    {
        freezeChance = BaseFreezeChance + freezeBonus;
    }

    public override double FreezeChance
    {
        get { return freezeChance; }
    }
}

// ---------- Боссы ----------
class VVG : Goblin
{
    public VVG() : base("ВВГ", 2.0, 1.5, 1.2, 0.10)
    {
    }
}

class Kovalsky : Skeleton
{
    public Kovalsky() : base("Ковальский", 2.5, 1.3, 1.4, 0.0)
    {
    }
}

class ArchMageCpp : Mage
{
    public ArchMageCpp() : base("Архимаг C++", 1.8, 1.6, 1.1, 0.10)
    {
    }
}

// Пестов - скелет (игнорирует защиту), но заморозка как у мага +15%
class Pestov : Skeleton
{
    public Pestov() : base("Пестов С--", 1.3, 1.8, 0.6, Mage.BaseFreezeChance + 0.15)
    {
    }
}

// ---------- Секретный босс ----------
class Roman : Enemy
{
    private int attackCount = 0;

    public Roman() : base("РОМАН", 150, 15, 3)
    {
    }

    private bool IsEnraged
    {
        get { return Hp < MaxHp / 2; }
    }

    public override int RollDamage(out string note)
    {
        attackCount++;
        note = "";
        double damage = Attack;

        if (IsEnraged)
        {
            damage *= 1.4;
            note += " [ЯРОСТЬ]";
        }
        if (attackCount % 5 == 0)
        {
            damage *= 1.8;
            note += " [МОЩНЫЙ УДАР]";
        }
        if (Dice.Chance(0.20))
        {
            damage *= 2;
            note += " КРИТИЧЕСКИЙ УДАР!";
        }
        return (int)Math.Round(damage);
    }

    public override bool IgnoresArmor()
    {
        return Dice.Chance(0.30);
    }

    public override double FreezeChance
    {
        get { return IsEnraged ? 0.25 : 0.10; }
    }
}

// ---------- Игра ----------
class Game
{
    // Роман глушит читы. Поставьте false, чтобы читы работали и против него.
    private const bool RomanBlocksCheats = true;

    private Player player = new Player();
    private bool cheatsBlocked = false;

    // Читает строку. Читы работают в любой момент ввода.
    private string Ask(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string line = Console.ReadLine();
            if (line == null)
            {
                Environment.Exit(0); // ввод закрыт
            }
            line = line.Trim();

            if (line == "6467")
            {
                if (cheatsBlocked)
                {
                    Console.WriteLine("Роман гасит магию зеркала. Оно не появилось!");
                }
                else
                {
                    player.HasMirror = true;
                    Console.WriteLine(">>> Вы получили ЗЕРКАЛЬНУЮ БРОНЮ! Весь урон теперь отражается во врага.");
                }
                continue;
            }
            if (line.Equals("Mirror", StringComparison.OrdinalIgnoreCase))
            {
                if (cheatsBlocked)
                {
                    Console.WriteLine("Роман ломает всё, что блестит. Молоточек не появился!");
                }
                else
                {
                    player.HasHammer = true;
                    Console.WriteLine(">>> Вы получили МОЛОТОЧЕК! 9999 урона сквозь броню и сопротивления.");
                }
                continue;
            }
            return line;
        }
    }

    // Просит ввести один из допустимых вариантов
    private string AskChoice(string prompt, params string[] allowed)
    {
        while (true)
        {
            string answer = Ask(prompt);
            if (allowed.Contains(answer))
            {
                return answer;
            }
            Console.WriteLine("Неверный ввод. Допустимо: " + string.Join(", ", allowed));
        }
    }

    public void Run()
    {
        Console.WriteLine("=== ТЕКСТОВЫЙ РОГАЛИК ===");
        Console.WriteLine("Каждый ход - сундук или враг. Каждый 10-й ход - босс.");
        Console.WriteLine("В бою: 1 - Атака, 2 - Защита.");
        Console.WriteLine();

        int turn = 1;
        while (player.IsAlive)
        {
            Console.WriteLine();
            Console.WriteLine("=============== ХОД " + turn + " ===============");
            Console.WriteLine("Ваше здоровье: " + player.Hp + "/" + player.MaxHp);
            Console.WriteLine("Оружие: " + player.Weapon.Describe());
            Console.WriteLine("Доспех: " + player.Armor.Describe());

            if (turn == 64)
            {
                Console.WriteLine("Воздух странно дрожит... Что-то ждёт вас здесь.");
                string word = Ask("Введите слово или нажмите Enter: ");
                if (word.Equals("Mnevniki", StringComparison.OrdinalIgnoreCase))
                {
                    SecretFight();
                    return; // после секретного боя игра заканчивается
                }
            }
            else
            {
                Ask("Нажмите Enter, чтобы сделать ход...");
            }

            if (turn % 10 == 0)
            {
                Enemy boss = CreateRandomBoss();
                Console.WriteLine();
                Console.WriteLine("!!! НА ВАШЕМ ПУТИ БОСС: " + boss.Name + " !!!");
                Fight(boss, false);
            }
            else if (Dice.Chance(0.5))
            {
                OpenChest();
            }
            else
            {
                Enemy enemy = CreateRandomEnemy();
                Console.WriteLine();
                Console.WriteLine("Вас атакует: " + enemy.Name + "!");
                Fight(enemy, false);
            }

            turn++;
        }

        Console.WriteLine();
        Console.WriteLine("=== ВЫ ПОГИБЛИ. ИГРА ОКОНЧЕНА ===");
        Console.WriteLine("Вы продержались ходов: " + (turn));
    }

    private Enemy CreateRandomEnemy()
    {
        int type = Dice.Next(1, 3);
        if (type == 1) return new Goblin();
        if (type == 2) return new Skeleton();
        return new Mage();
    }

    private Enemy CreateRandomBoss()
    {
        List<Enemy> bosses = new List<Enemy>
        {
            new VVG(),
            new Kovalsky(),
            new ArchMageCpp(),
            new Pestov()
        };
        return bosses[Dice.Next(0, bosses.Count - 1)];
    }

    // ---------- Сундук ----------
    private void OpenChest()
    {
        Console.WriteLine();
        Console.WriteLine("Вы нашли сундук и открываете его...");
        int roll = Dice.Next(1, 3);

        if (roll == 1)
        {
            player.FullHeal();
            Console.WriteLine("Внутри лечебное зелье! Здоровье полностью восстановлено: " + player.Hp + "/" + player.MaxHp);
        }
        else if (roll == 2)
        {
            Weapon newWeapon = ItemFactory.CreateWeapon();
            Console.WriteLine("Внутри новое оружие!");
            Console.WriteLine("  Новое:   " + newWeapon.Describe());
            Console.WriteLine("  Текущее: " + player.Weapon.Describe());
            string choice = AskChoice("1 - взять новое, 2 - выбросить: ", "1", "2");
            if (choice == "1")
            {
                player.Weapon = newWeapon;
                Console.WriteLine("Вы взяли: " + newWeapon.Name);
            }
            else
            {
                Console.WriteLine("Вы выбросили находку.");
            }
        }
        else
        {
            Armor newArmor = ItemFactory.CreateArmor();
            Console.WriteLine("Внутри новый доспех!");
            Console.WriteLine("  Новый:   " + newArmor.Describe());
            Console.WriteLine("  Текущий: " + player.Armor.Describe());
            string choice = AskChoice("1 - надеть новый, 2 - выбросить: ", "1", "2");
            if (choice == "1")
            {
                player.Armor = newArmor;
                Console.WriteLine("Вы надели: " + newArmor.Name);
            }
            else
            {
                Console.WriteLine("Вы выбросили находку.");
            }
        }
    }

    // ---------- Секретный бой ----------
    private void SecretFight()
    {
        Console.WriteLine();
        Console.WriteLine("########################################");
        Console.WriteLine("#   СЕКРЕТНЫЙ БОССФАЙТ: РОМАН          #");
        Console.WriteLine("########################################");
        Console.WriteLine("Слово сказано. Тьма сгущается, и из неё выходит Роман.");
        player.FullHeal();
        player.MedKits = 3;
        Console.WriteLine("Вас полностью исцелили: " + player.Hp + "/" + player.MaxHp);
        Console.WriteLine("Вам выдали 3 аптечки Мневников (в бою: 3 - лечение на 30 HP, тратит ход).");

        // Роман глушит читы
        bool oldMirror = player.HasMirror;
        bool oldHammer = player.HasHammer;
        if (RomanBlocksCheats)
        {
            player.HasMirror = false;
            player.HasHammer = false;
            cheatsBlocked = true;
            Console.WriteLine("Роман подавляет магию: зеркальная броня и молоточек не работают!");
        }

        Enemy roman = new Roman();
        Fight(roman, true);

        cheatsBlocked = false;
        player.HasMirror = oldMirror;
        player.HasHammer = oldHammer;

        Console.WriteLine();
        if (player.IsAlive)
        {
            Console.WriteLine("*** ПОБЕДА! Вы победили Романа и прошли игру! ***");
        }
        else
        {
            Console.WriteLine("=== Роман оказался сильнее. ИГРА ОКОНЧЕНА ===");
        }
    }

    // ---------- Бой ----------
    private void Fight(Enemy enemy, bool secret)
    {
        player.IsFrozen = false;
        player.IsDefending = false;

        while (player.IsAlive && enemy.IsAlive)
        {
            Console.WriteLine();
            Console.WriteLine("--- " + enemy.Name + ": " + enemy.Hp + "/" + enemy.MaxHp
                + " HP (атака " + enemy.Attack + ", защита " + enemy.Defense + ")");
            Console.WriteLine("--- Вы: " + player.Hp + "/" + player.MaxHp + " HP");

            // ----- Ход игрока (всегда первый) -----
            if (player.IsFrozen)
            {
                Console.WriteLine("Вы заморожены и пропускаете ход!");
                player.IsFrozen = false;
                player.IsDefending = false;
            }
            else
            {
                PlayerTurn(enemy, secret);
            }

            if (!enemy.IsAlive)
            {
                break;
            }

            // ----- Ход врага -----
            EnemyTurn(enemy);
        }

        if (player.IsAlive && enemy.IsAlive == false)
        {
            Console.WriteLine();
            Console.WriteLine("Враг побеждён: " + enemy.Name + "!");
        }
    }

    private void PlayerTurn(Enemy enemy, bool secret)
    {
        string menu = "Ваш ход: 1 - Атака, 2 - Защита";
        string[] options = { "1", "2" };
        if (secret && player.MedKits > 0)
        {
            menu += ", 3 - Аптечка (осталось " + player.MedKits + ")";
            options = new string[] { "1", "2", "3" };
        }

        string choice = AskChoice(menu + ": ", options);
        player.IsDefending = false;

        if (choice == "1")
        {
            int damage = player.GetAttackDamage(enemy);
            enemy.TakeDamage(damage);
            Console.WriteLine("Вы атакуете и наносите " + damage + " урона!");
        }
        else if (choice == "2")
        {
            player.IsDefending = true;
            Console.WriteLine("Вы встаёте в защитную стойку (40% шанс уклониться).");
        }
        else
        {
            player.MedKits--;
            player.Heal(30);
            Console.WriteLine("Вы использовали аптечку: +30 HP. Здоровье: " + player.Hp + "/" + player.MaxHp);
        }
    }

    private void EnemyTurn(Enemy enemy)
    {
        string note;
        int damage = enemy.RollDamage(out note);
        Console.WriteLine(enemy.Name + " атакует!" + note);

        // Зеркальная броня отражает урон полностью
        if (player.HasMirror)
        {
            enemy.TakeDamage(damage);
            Console.WriteLine("Зеркальная броня отражает " + damage + " урона обратно во врага!");
            player.IsDefending = false;
            return;
        }

        // Уклонение (только при защите)
        if (player.IsDefending && Dice.Chance(0.4))
        {
            Console.WriteLine("Вы ловко уклонились от атаки! Урона нет.");
            player.IsDefending = false;
            return;
        }

        // Блок (только при защите)
        if (player.IsDefending)
        {
            if (enemy.IgnoresArmor())
            {
                Console.WriteLine("Атака игнорирует вашу защиту!");
            }
            else
            {
                double factor = 0.7 + Dice.Rnd.NextDouble() * 0.3; // 70-100%
                int block = (int)Math.Round(player.Armor.Defense * factor);
                damage -= block;
                if (damage < 1) damage = 1;
                Console.WriteLine("Блок доспеха поглощает " + block + " урона.");
            }
        }
        else if (enemy.IgnoresArmor())
        {
            Console.WriteLine("Атака игнорирует вашу защиту!");
        }

        player.TakeDamage(damage);
        Console.WriteLine("Вы получаете " + damage + " урона. Здоровье: " + player.Hp + "/" + player.MaxHp);

        // Заморозка
        if (player.IsAlive && Dice.Chance(enemy.FreezeChance))
        {
            player.IsFrozen = true;
            Console.WriteLine("Вы заморожены! Следующий ход будет пропущен.");
        }

        player.IsDefending = false;
    }
}

class Program
{
    static void Main()
    {
        try
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
        }
        catch (Exception)
        {
            // если консоль не поддерживает смену кодировки - играем как есть
        }

        try
        {
            Game game = new Game();
            game.Run();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Произошла ошибка: " + ex.Message);
        }

        Console.WriteLine();
        Console.WriteLine("Нажмите Enter для выхода...");
        Console.ReadLine();
    }
}