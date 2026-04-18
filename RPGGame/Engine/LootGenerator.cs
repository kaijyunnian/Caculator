using RPGGame.Models;

namespace RPGGame.Engine;

public class LootGenerator
{
    private readonly Random _rng = new();

    private record struct LootTemplate(string Name, string Icon, EquipSlot Slot, int ATK, int DEF, int HP, int MP, int MinLevel);

    private static readonly LootTemplate[] WeaponTemplates =
    [
        new("木劍", "🗡", EquipSlot.Weapon, 3, 0, 0, 0, 1),
        new("鐵劍", "⚔", EquipSlot.Weapon, 6, 0, 0, 0, 2),
        new("鋼劍", "⚔", EquipSlot.Weapon, 10, 1, 0, 0, 4),
        new("魔法杖", "🪄", EquipSlot.Weapon, 8, 0, 0, 10, 3),
        new("烈焰刀", "🔥", EquipSlot.Weapon, 15, 0, 0, 0, 6),
        new("暗影匕首", "🗡", EquipSlot.Weapon, 12, 0, 0, 5, 5),
        new("雷神之錘", "🔨", EquipSlot.Weapon, 20, 3, 0, 0, 8),
        new("聖劍", "⚔", EquipSlot.Weapon, 25, 5, 20, 0, 10),
        new("死神鐮刀", "💀", EquipSlot.Weapon, 35, 0, 0, 10, 12),
        new("龍牙劍", "🐉", EquipSlot.Weapon, 45, 8, 30, 15, 14),
    ];

    private static readonly LootTemplate[] ArmorTemplates =
    [
        new("布衣", "👕", EquipSlot.Armor, 0, 2, 5, 0, 1),
        new("皮甲", "🦺", EquipSlot.Armor, 0, 5, 10, 0, 2),
        new("鎖子甲", "🛡", EquipSlot.Armor, 0, 8, 15, 0, 4),
        new("鋼鎧", "🛡", EquipSlot.Armor, 0, 12, 25, 0, 6),
        new("魔法袍", "👘", EquipSlot.Armor, 2, 6, 10, 15, 5),
        new("龍鱗甲", "🐲", EquipSlot.Armor, 0, 18, 40, 0, 8),
        new("暗影斗篷", "🧥", EquipSlot.Armor, 5, 15, 20, 10, 10),
        new("神聖戰甲", "✨", EquipSlot.Armor, 3, 25, 60, 15, 13),
    ];

    private static readonly LootTemplate[] HelmetTemplates =
    [
        new("皮帽", "🎩", EquipSlot.Helmet, 0, 1, 5, 0, 1),
        new("鐵盔", "⛑", EquipSlot.Helmet, 0, 4, 10, 0, 3),
        new("智慧冠", "👑", EquipSlot.Helmet, 2, 2, 5, 10, 4),
        new("狂戰頭盔", "⛑", EquipSlot.Helmet, 5, 3, 15, 0, 6),
        new("龍角盔", "🐲", EquipSlot.Helmet, 3, 8, 25, 5, 9),
        new("王者之冠", "👑", EquipSlot.Helmet, 8, 10, 35, 15, 12),
    ];

    private static readonly LootTemplate[] AccessoryTemplates =
    [
        new("力量戒指", "💍", EquipSlot.Accessory, 3, 0, 0, 0, 1),
        new("守護項鍊", "📿", EquipSlot.Accessory, 0, 3, 10, 0, 2),
        new("魔力水晶", "💎", EquipSlot.Accessory, 0, 0, 0, 15, 3),
        new("狂怒護符", "🔮", EquipSlot.Accessory, 6, 0, 5, 5, 5),
        new("生命寶石", "💚", EquipSlot.Accessory, 0, 2, 30, 0, 6),
        new("龍心墜飾", "❤", EquipSlot.Accessory, 5, 5, 20, 10, 8),
        new("不朽徽章", "🏅", EquipSlot.Accessory, 8, 8, 25, 15, 11),
    ];

    public Equipment? GenerateLoot(int playerLevel, int monsterLevel)
    {
        // 50% chance to drop loot
        if (_rng.NextDouble() > 0.50) return null;

        // Pick slot
        var allTemplates = _rng.Next(4) switch
        {
            0 => WeaponTemplates,
            1 => ArmorTemplates,
            2 => HelmetTemplates,
            _ => AccessoryTemplates
        };

        // Filter by level, pick from eligible
        var eligible = allTemplates.Where(t => t.MinLevel <= playerLevel + 2).ToArray();
        if (eligible.Length == 0) return null;
        var template = eligible[_rng.Next(eligible.Length)];

        // Determine rarity
        float roll = (float)_rng.NextDouble();
        float levelBonus = monsterLevel * 0.01f;
        var rarity = roll switch
        {
            _ when roll < 0.005f + levelBonus * 0.3f => ItemRarity.Sacred,
            _ when roll < 0.02f + levelBonus * 0.5f => ItemRarity.Mythic,
            _ when roll < 0.06f + levelBonus => ItemRarity.Legendary,
            _ when roll < 0.15f + levelBonus => ItemRarity.Epic,
            _ when roll < 0.35f + levelBonus => ItemRarity.Rare,
            _ => ItemRarity.Common
        };

        // Rarity multiplier
        float rm = rarity switch
        {
            ItemRarity.Rare => 1.3f,
            ItemRarity.Epic => 1.7f,
            ItemRarity.Legendary => 2.2f,
            ItemRarity.Mythic => 3.0f,
            ItemRarity.Sacred => 4.0f,
            _ => 1.0f
        };

        // Level scaling
        float lm = 1f + (monsterLevel - 1) * 0.08f;

        var item = new Equipment
        {
            Name = rarity == ItemRarity.Common ? template.Name : $"{RarityPrefix(rarity)}{template.Name}",
            Icon = template.Icon,
            Slot = template.Slot,
            Rarity = rarity,
            ATK = (int)(template.ATK * rm * lm),
            DEF = (int)(template.DEF * rm * lm),
            HP = (int)(template.HP * rm * lm),
            MP = (int)(template.MP * rm * lm),
            RequiredLevel = Math.Max(1, template.MinLevel),
            SellPrice = (int)(10 * rm * lm * (1 + (int)rarity * 0.5f))
        };

        return item;
    }

    private static string RarityPrefix(ItemRarity r) => r switch
    {
        ItemRarity.Rare => "稀有",
        ItemRarity.Epic => "史詩",
        ItemRarity.Legendary => "傳奇",
        ItemRarity.Mythic => "神話",
        ItemRarity.Sacred => "神聖",
        _ => ""
    };
}
