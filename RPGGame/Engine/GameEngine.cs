using RPGGame.Models;

namespace RPGGame.Engine;

public class GameEngine
{
    private readonly Random _rng = new();

    public float DifficultyMultiplier { get; set; } = 1.0f;
    public float ExpMultiplier { get; set; } = 1.0f;

    private record struct Template(string NameKey, int HP, int ATK, int DEF, int EXP, int Gold, string Symbol, Color Color);

    private static readonly Template[][] Tiers =
    [
        [
            new("m_slime", 35, 6, 2, 15, 5, "🟢", Color.LimeGreen),
            new("m_rat", 25, 8, 1, 12, 4, "🐀", Color.Gray),
            new("m_bat", 22, 9, 1, 14, 4, "🦇", Color.DarkGray),
            new("m_goblin", 45, 10, 4, 20, 8, "👺", Color.Green),
        ],
        [
            new("m_wolf", 60, 14, 6, 30, 12, "🐺", Color.Silver),
            new("m_skeleton", 55, 16, 5, 35, 15, "💀", Color.WhiteSmoke),
            new("m_orc", 80, 18, 8, 40, 18, "👹", Color.DarkOliveGreen),
            new("m_spider", 50, 20, 4, 35, 14, "🕷", Color.Purple),
        ],
        [
            new("m_dknight", 120, 25, 15, 60, 30, "⚔", Color.SlateGray),
            new("m_troll", 150, 22, 12, 55, 25, "👾", Color.OliveDrab),
            new("m_firemage", 80, 35, 8, 65, 35, "🔥", Color.OrangeRed),
            new("m_wyvern", 110, 30, 18, 70, 40, "🐲", Color.Teal),
        ],
        [
            new("m_dragon", 250, 40, 25, 120, 80, "🐉", Color.Crimson),
            new("m_demon", 300, 45, 20, 150, 100, "😈", Color.DarkRed),
            new("m_lich", 220, 50, 15, 140, 90, "☠", Color.MediumPurple),
            new("m_darkgod", 400, 55, 30, 200, 150, "👑", Color.Gold),
        ],
    ];

    public Monster CreateMonster(int playerLevel)
    {
        int tier = playerLevel switch { <= 3 => 0, <= 7 => 1, <= 12 => 2, _ => 3 };
        var templates = Tiers[tier];
        var t = templates[_rng.Next(templates.Length)];
        int monsterLevel = Math.Max(1, playerLevel + _rng.Next(-1, 2));
        float mult = 1f + (monsterLevel - 1) * 0.12f;
        float dm = DifficultyMultiplier;
        float em = ExpMultiplier;
        return new Monster
        {
            Name = Lang.Get(t.NameKey), Level = monsterLevel, Symbol = t.Symbol, Color = t.Color,
            HP = (int)(t.HP * mult * dm), MaxHP = (int)(t.HP * mult * dm),
            ATK = (int)(t.ATK * mult * dm), DEF = (int)(t.DEF * mult),
            EXPReward = (int)(t.EXP * mult * em), GoldReward = (int)(t.Gold * mult * em)
        };
    }

    public (int damage, bool crit, string log) PlayerAttack(Player p, Monster m)
    {
        float baseDmg = p.ATK * (1f - m.DEF / (float)(m.DEF + 50));
        float variance = 0.85f + (float)_rng.NextDouble() * 0.3f;
        bool crit = _rng.NextDouble() < 0.15;
        int dmg = Math.Max(1, (int)(baseDmg * variance * (crit ? 2f : 1f)));
        m.HP = Math.Max(0, m.HP - dmg);
        string log = crit
            ? string.Format(Lang.Get("attack_crit"), m.Name, dmg)
            : string.Format(Lang.Get("attack_normal"), m.Name, dmg);
        return (dmg, crit, log);
    }

    public (int damage, string log) PlayerHeavyAttack(Player p, Monster m)
    {
        if (p.MP < 10) return (0, string.Format(Lang.Get("no_mp"), 10));
        p.MP -= 10;
        float baseDmg = p.ATK * 1.8f * (1f - m.DEF / (float)(m.DEF + 50));
        float variance = 0.9f + (float)_rng.NextDouble() * 0.2f;
        int dmg = Math.Max(1, (int)(baseDmg * variance));
        m.HP = Math.Max(0, m.HP - dmg);
        return (dmg, string.Format(Lang.Get("heavy_attack"), m.Name, dmg));
    }

    public (int heal, string log) PlayerHeal(Player p)
    {
        if (p.MP < 8) return (0, string.Format(Lang.Get("no_mp"), 8));
        p.MP -= 8;
        int heal = (int)(p.MaxHP * 0.3f) + _rng.Next(5, 15);
        p.HP = Math.Min(p.MaxHP, p.HP + heal);
        return (heal, string.Format(Lang.Get("heal"), heal));
    }

    public (int damage, bool crit, string log) MonsterAttack(Player p, Monster m)
    {
        float baseDmg = m.ATK * (1f - p.DEF / (float)(p.DEF + 50));
        float variance = 0.85f + (float)_rng.NextDouble() * 0.3f;
        bool crit = _rng.NextDouble() < 0.1;
        int dmg = Math.Max(1, (int)(baseDmg * variance * (crit ? 1.8f : 1f)));
        p.HP = Math.Max(0, p.HP - dmg);
        string log = crit
            ? string.Format(Lang.Get("monster_crit"), m.Name, dmg)
            : string.Format(Lang.Get("monster_attack"), m.Name, dmg);
        return (dmg, crit, log);
    }

    public bool TryFlee() => _rng.NextDouble() < 0.6;
}
