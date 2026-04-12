namespace RPGGame.Models;

public enum EquipSlot
{
    Weapon,
    Armor,
    Helmet,
    Accessory
}

public enum ItemRarity
{
    Common,
    Rare,
    Epic,
    Legendary,
    Mythic,
    Sacred
}

public class Equipment
{
    public string Name { get; set; } = "";
    public string Icon { get; set; } = "";
    public EquipSlot Slot { get; set; }
    public ItemRarity Rarity { get; set; }
    public int ATK { get; set; }
    public int DEF { get; set; }
    public int HP { get; set; }
    public int MP { get; set; }
    public int RequiredLevel { get; set; } = 1;
    public int SellPrice { get; set; }

    public Color RarityColor => Rarity switch
    {
        ItemRarity.Rare => Color.FromArgb(135, 206, 250),
        ItemRarity.Epic => Color.FromArgb(163, 53, 238),
        ItemRarity.Legendary => Color.FromArgb(255, 128, 0),
        ItemRarity.Mythic => Color.FromArgb(220, 40, 40),
        ItemRarity.Sacred => Color.FromArgb(0, 50, 180),
        _ => Color.FromArgb(220, 220, 220)
    };

    public string RarityName => Rarity switch
    {
        ItemRarity.Rare => "稀有",
        ItemRarity.Epic => "史詩",
        ItemRarity.Legendary => "傳奇",
        ItemRarity.Mythic => "神話",
        ItemRarity.Sacred => "神聖",
        _ => "普通"
    };

    public string SlotName => Slot switch
    {
        EquipSlot.Weapon => "武器",
        EquipSlot.Armor => "護甲",
        EquipSlot.Helmet => "頭盔",
        EquipSlot.Accessory => "飾品",
        _ => ""
    };

    public string StatsText
    {
        get
        {
            var parts = new List<string>();
            if (ATK > 0) parts.Add($"攻擊+{ATK}");
            if (DEF > 0) parts.Add($"防禦+{DEF}");
            if (HP > 0) parts.Add($"血量+{HP}");
            if (MP > 0) parts.Add($"魔力+{MP}");
            return string.Join("  ", parts);
        }
    }

    public override string ToString() => $"{Icon} {Name}";
}

public class EquipmentSet
{
    public Equipment? Weapon { get; set; }
    public Equipment? Armor { get; set; }
    public Equipment? Helmet { get; set; }
    public Equipment? Accessory { get; set; }

    public Equipment? Get(EquipSlot slot) => slot switch
    {
        EquipSlot.Weapon => Weapon,
        EquipSlot.Armor => Armor,
        EquipSlot.Helmet => Helmet,
        EquipSlot.Accessory => Accessory,
        _ => null
    };

    public Equipment? Equip(Equipment item)
    {
        var old = Get(item.Slot);
        switch (item.Slot)
        {
            case EquipSlot.Weapon: Weapon = item; break;
            case EquipSlot.Armor: Armor = item; break;
            case EquipSlot.Helmet: Helmet = item; break;
            case EquipSlot.Accessory: Accessory = item; break;
        }
        return old;
    }

    public Equipment? Unequip(EquipSlot slot)
    {
        var old = Get(slot);
        switch (slot)
        {
            case EquipSlot.Weapon: Weapon = null; break;
            case EquipSlot.Armor: Armor = null; break;
            case EquipSlot.Helmet: Helmet = null; break;
            case EquipSlot.Accessory: Accessory = null; break;
        }
        return old;
    }

    public int TotalATK => (Weapon?.ATK ?? 0) + (Armor?.ATK ?? 0) + (Helmet?.ATK ?? 0) + (Accessory?.ATK ?? 0);
    public int TotalDEF => (Weapon?.DEF ?? 0) + (Armor?.DEF ?? 0) + (Helmet?.DEF ?? 0) + (Accessory?.DEF ?? 0);
    public int TotalHP => (Weapon?.HP ?? 0) + (Armor?.HP ?? 0) + (Helmet?.HP ?? 0) + (Accessory?.HP ?? 0);
    public int TotalMP => (Weapon?.MP ?? 0) + (Armor?.MP ?? 0) + (Helmet?.MP ?? 0) + (Accessory?.MP ?? 0);
}

public class Inventory
{
    public List<Equipment> Items { get; } = [];
    public int MaxSize { get; set; } = 50;
    public bool IsFull => Items.Count >= MaxSize;

    public bool Add(Equipment item)
    {
        if (IsFull) return false;
        Items.Add(item);
        return true;
    }

    public void Remove(Equipment item) => Items.Remove(item);
}
