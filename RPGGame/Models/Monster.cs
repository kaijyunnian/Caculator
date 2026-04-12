namespace RPGGame.Models;

public class Monster
{
    public string Name { get; set; } = "";
    public int Level { get; set; } = 1;
    public int HP { get; set; }
    public int MaxHP { get; set; }
    public int ATK { get; set; }
    public int DEF { get; set; }
    public int EXPReward { get; set; }
    public int GoldReward { get; set; }
    public string Symbol { get; set; } = "?";
    public Color Color { get; set; } = Color.Red;

    public bool IsAlive => HP > 0;
}
