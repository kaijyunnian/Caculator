namespace RPGGame.Models;

public class Player
{
    public string Name { get; set; } = "Hero";
    public int Level { get; set; } = 1;
    public int HP { get; set; } = 100;
    public int MaxHP { get; set; } = 100;
    public int MP { get; set; } = 30;
    public int MaxMP { get; set; } = 30;
    public int BaseATK { get; set; } = 12;
    public int BaseDEF { get; set; } = 5;
    public int EXP { get; set; }
    public int ExpToNext { get; set; } = 50;
    public int Gold { get; set; }

    public EquipmentSet Equips { get; } = new();
    public Inventory Inventory { get; } = new();

    public int ATK => BaseATK + Equips.TotalATK;
    public int DEF => BaseDEF + Equips.TotalDEF;
    public int EquipHP => Equips.TotalHP;
    public int EquipMP => Equips.TotalMP;
    public int TotalMaxHP => MaxHP + EquipHP;
    public int TotalMaxMP => MaxMP + EquipMP;

    public bool IsAlive => HP > 0;

    public const int MaxLevel = 150;

    public bool IsMaxLevel => Level >= MaxLevel;

    public bool TryLevelUp()
    {
        if (EXP < ExpToNext || Level >= MaxLevel) return false;
        EXP -= ExpToNext;
        Level++;
        MaxHP += 15 + Level * 2;
        MaxMP += 5 + Level;
        BaseATK += 3 + Level / 2;
        BaseDEF += 2 + Level / 3;
        HP = TotalMaxHP;
        MP = TotalMaxMP;
        ExpToNext = Level >= MaxLevel ? 0 : 40 + Level * 30;
        return true;
    }

    public void FullHeal()
    {
        HP = TotalMaxHP;
        MP = TotalMaxMP;
    }

    public void Reset()
    {
        Level = 1; HP = MaxHP = 100; MP = MaxMP = 30;
        BaseATK = 12; BaseDEF = 5; EXP = 0; ExpToNext = 50; Gold = 0;
        Equips.Unequip(EquipSlot.Weapon);
        Equips.Unequip(EquipSlot.Armor);
        Equips.Unequip(EquipSlot.Helmet);
        Equips.Unequip(EquipSlot.Accessory);
        Inventory.Items.Clear();
    }
}
