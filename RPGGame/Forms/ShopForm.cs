using System.Drawing.Drawing2D;
using RPGGame.Engine;
using RPGGame.Models;

namespace RPGGame.Forms;

public class ShopForm : Form
{
    private readonly Player _player;
    private readonly Action _onChanged;

    private TabControl _tabs = null!;
    private ListBox _lstWeapons = null!, _lstArmors = null!, _lstHelmets = null!, _lstAccessories = null!;
    private Label _lblDetail = null!;
    private Label _lblGold = null!;
    private Button _btnBuy = null!;

    private static readonly ShopItem[] Weapons =
    [
        new("🗡 木劍", "🗡", EquipSlot.Weapon, ItemRarity.Common, 3, 0, 0, 0, 1, 30),
        new("⚔ 鐵劍", "⚔", EquipSlot.Weapon, ItemRarity.Common, 6, 0, 0, 0, 2, 80),
        new("⚔ 鋼劍", "⚔", EquipSlot.Weapon, ItemRarity.Rare, 10, 1, 0, 0, 4, 200),
        new("🪄 魔法杖", "🪄", EquipSlot.Weapon, ItemRarity.Rare, 8, 0, 0, 10, 3, 180),
        new("🔥 烈焰刀", "🔥", EquipSlot.Weapon, ItemRarity.Epic, 15, 0, 0, 0, 6, 450),
        new("🗡 暗影匕首", "🗡", EquipSlot.Weapon, ItemRarity.Epic, 12, 0, 0, 5, 5, 400),
        new("🔨 雷神之錘", "🔨", EquipSlot.Weapon, ItemRarity.Legendary, 22, 3, 0, 0, 8, 900),
        new("⚔ 聖劍", "⚔", EquipSlot.Weapon, ItemRarity.Legendary, 28, 5, 20, 0, 10, 1500),
        new("💀 死神鐮刀", "💀", EquipSlot.Weapon, ItemRarity.Mythic, 42, 0, 0, 15, 12, 4000),
        new("🐉 龍牙劍", "🐉", EquipSlot.Weapon, ItemRarity.Mythic, 55, 10, 35, 20, 14, 6500),
        new("✝ 天罰聖劍", "✝", EquipSlot.Weapon, ItemRarity.Sacred, 80, 15, 50, 30, 18, 12000),
    ];

    private static readonly ShopItem[] Armors =
    [
        new("👕 布衣", "👕", EquipSlot.Armor, ItemRarity.Common, 0, 2, 5, 0, 1, 25),
        new("🦺 皮甲", "🦺", EquipSlot.Armor, ItemRarity.Common, 0, 5, 10, 0, 2, 70),
        new("🛡 鎖子甲", "🛡", EquipSlot.Armor, ItemRarity.Rare, 0, 8, 15, 0, 4, 180),
        new("🛡 鋼鎧", "🛡", EquipSlot.Armor, ItemRarity.Epic, 0, 14, 25, 0, 6, 420),
        new("👘 魔法袍", "👘", EquipSlot.Armor, ItemRarity.Epic, 2, 6, 10, 15, 5, 380),
        new("🐲 龍鱗甲", "🐲", EquipSlot.Armor, ItemRarity.Legendary, 0, 20, 40, 0, 8, 850),
        new("🧥 暗影斗篷", "🧥", EquipSlot.Armor, ItemRarity.Legendary, 5, 16, 20, 10, 10, 1400),
        new("✨ 神聖戰甲", "✨", EquipSlot.Armor, ItemRarity.Mythic, 5, 32, 70, 20, 13, 5500),
        new("🌟 天神鎧甲", "🌟", EquipSlot.Armor, ItemRarity.Sacred, 8, 45, 100, 30, 18, 11000),
    ];

    private static readonly ShopItem[] Helmets =
    [
        new("🎩 皮帽", "🎩", EquipSlot.Helmet, ItemRarity.Common, 0, 1, 5, 0, 1, 20),
        new("⛑ 鐵盔", "⛑", EquipSlot.Helmet, ItemRarity.Rare, 0, 4, 10, 0, 3, 120),
        new("👑 智慧冠", "👑", EquipSlot.Helmet, ItemRarity.Rare, 2, 2, 5, 10, 4, 160),
        new("⛑ 狂戰頭盔", "⛑", EquipSlot.Helmet, ItemRarity.Epic, 5, 3, 15, 0, 6, 350),
        new("🐲 龍角盔", "🐲", EquipSlot.Helmet, ItemRarity.Legendary, 3, 9, 25, 5, 9, 800),
        new("👑 王者之冠", "👑", EquipSlot.Helmet, ItemRarity.Mythic, 12, 15, 40, 18, 12, 4200),
        new("🌟 天命冠冕", "🌟", EquipSlot.Helmet, ItemRarity.Sacred, 18, 22, 60, 25, 18, 10000),
    ];

    private static readonly ShopItem[] Accessories =
    [
        new("💍 力量戒指", "💍", EquipSlot.Accessory, ItemRarity.Common, 3, 0, 0, 0, 1, 25),
        new("📿 守護項鍊", "📿", EquipSlot.Accessory, ItemRarity.Common, 0, 3, 10, 0, 2, 60),
        new("💎 魔力水晶", "💎", EquipSlot.Accessory, ItemRarity.Rare, 0, 0, 0, 15, 3, 140),
        new("🔮 狂怒護符", "🔮", EquipSlot.Accessory, ItemRarity.Epic, 6, 0, 5, 5, 5, 320),
        new("💚 生命寶石", "💚", EquipSlot.Accessory, ItemRarity.Epic, 0, 2, 30, 0, 6, 380),
        new("❤ 龍心墜飾", "❤", EquipSlot.Accessory, ItemRarity.Legendary, 5, 5, 20, 10, 8, 750),
        new("🏅 不朽徽章", "🏅", EquipSlot.Accessory, ItemRarity.Mythic, 12, 12, 30, 18, 11, 3500),
        new("🌟 神聖聖印", "🌟", EquipSlot.Accessory, ItemRarity.Sacred, 20, 18, 50, 25, 18, 9500),
    ];

    private record ShopItem(string DisplayName, string Icon, EquipSlot Slot, ItemRarity Rarity,
        int ATK, int DEF, int HP, int MP, int ReqLevel, int Price)
    {
        public Equipment ToEquipment() => new()
        {
            Name = DisplayName.Substring(DisplayName.IndexOf(' ') + 1),
            Icon = Icon, Slot = Slot, Rarity = Rarity,
            ATK = ATK, DEF = DEF, HP = HP, MP = MP,
            RequiredLevel = ReqLevel, SellPrice = Price / 3
        };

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

        public string StatsText
        {
            get
            {
                var parts = new List<string>();
                if (ATK > 0) parts.Add($"ATK+{ATK}");
                if (DEF > 0) parts.Add($"DEF+{DEF}");
                if (HP > 0) parts.Add($"HP+{HP}");
                if (MP > 0) parts.Add($"MP+{MP}");
                return string.Join("  ", parts);
            }
        }
    }

    public ShopForm(Player player, Action onChanged)
    {
        _player = player;
        _onChanged = onChanged;
        InitUI();
    }

    private void InitUI()
    {
        Text = "🏪 裝備商店";
        Size = new Size(680, 520);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false; MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        BackColor = Color.FromArgb(25, 25, 40);
        ShowInTaskbar = false;

        // Gold display
        _lblGold = new Label
        {
            Location = new Point(15, 10), Size = new Size(640, 28), AutoSize = false,
            Font = new Font("Microsoft JhengHei UI", 12f, FontStyle.Bold),
            ForeColor = Color.Gold, BackColor = Color.Transparent,
            TextAlign = ContentAlignment.MiddleLeft
        };
        RefreshGold();
        Controls.Add(_lblGold);

        // Tabs
        _tabs = new TabControl
        {
            Location = new Point(10, 45), Size = new Size(400, 380),
            Font = new Font("Microsoft JhengHei UI", 9.5f)
        };

        _lstWeapons = MakeShopList(Weapons);
        _lstArmors = MakeShopList(Armors);
        _lstHelmets = MakeShopList(Helmets);
        _lstAccessories = MakeShopList(Accessories);

        var tabW = new TabPage("🗡 武器"); tabW.Controls.Add(_lstWeapons); tabW.BackColor = Color.FromArgb(20, 20, 35);
        var tabA = new TabPage("🛡 護甲"); tabA.Controls.Add(_lstArmors); tabA.BackColor = Color.FromArgb(20, 20, 35);
        var tabH = new TabPage("⛑ 頭盔"); tabH.Controls.Add(_lstHelmets); tabH.BackColor = Color.FromArgb(20, 20, 35);
        var tabAc = new TabPage("💍 飾品"); tabAc.Controls.Add(_lstAccessories); tabAc.BackColor = Color.FromArgb(20, 20, 35);
        _tabs.TabPages.AddRange([tabW, tabA, tabH, tabAc]);
        Controls.Add(_tabs);

        // Detail panel
        var detailPanel = new Panel
        {
            Location = new Point(420, 45), Size = new Size(240, 280),
            BackColor = Color.FromArgb(30, 30, 50)
        };
        var detailTitle = new Label
        {
            Text = "📋 商品資訊", Location = new Point(5, 5), AutoSize = true,
            Font = new Font("Microsoft JhengHei UI", 10f, FontStyle.Bold),
            ForeColor = Color.FromArgb(200, 200, 220), BackColor = Color.Transparent
        };
        _lblDetail = new Label
        {
            Location = new Point(10, 35), Size = new Size(220, 235), AutoSize = false,
            Font = new Font("Microsoft JhengHei UI", 9f),
            ForeColor = Color.White, BackColor = Color.Transparent
        };
        detailPanel.Controls.AddRange([detailTitle, _lblDetail]);
        Controls.Add(detailPanel);

        // Buy button
        _btnBuy = new Button
        {
            Text = "💰 購買", Location = new Point(420, 335), Size = new Size(240, 42),
            Font = new Font("Microsoft JhengHei UI", 12f, FontStyle.Bold),
            BackColor = Color.FromArgb(180, 140, 20), ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat, Enabled = false, Cursor = Cursors.Hand
        };
        _btnBuy.FlatAppearance.BorderSize = 0;
        _btnBuy.Click += BtnBuy_Click;
        Controls.Add(_btnBuy);

        // Compare hint
        var hint = new Label
        {
            Text = "💡 選擇商品查看詳細屬性，購買後自動放入背包",
            Location = new Point(420, 385), Size = new Size(240, 40), AutoSize = false,
            Font = new Font("Microsoft JhengHei UI", 8f),
            ForeColor = Color.FromArgb(120, 120, 150), BackColor = Color.Transparent
        };
        Controls.Add(hint);

        // Close button
        var btnClose = new Button
        {
            Text = "✖ 關閉", Location = new Point(530, 435), Size = new Size(120, 34),
            Font = new Font("Microsoft JhengHei UI", 9.5f, FontStyle.Bold),
            BackColor = Color.FromArgb(80, 80, 100), ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        btnClose.FlatAppearance.BorderSize = 0;
        btnClose.Click += (_, _) => Close();
        Controls.Add(btnClose);
    }

    private ListBox MakeShopList(ShopItem[] items)
    {
        var list = new ListBox
        {
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(20, 20, 35), ForeColor = Color.White,
            Font = new Font("Microsoft JhengHei UI", 10f),
            BorderStyle = BorderStyle.None, DrawMode = DrawMode.OwnerDrawFixed,
            ItemHeight = 48
        };
        foreach (var item in items) list.Items.Add(item);
        list.DrawItem += ShopList_DrawItem;
        list.SelectedIndexChanged += ShopList_SelectedIndexChanged;
        return list;
    }

    private void ShopList_DrawItem(object? sender, DrawItemEventArgs e)
    {
        if (sender is not ListBox lb || e.Index < 0) return;
        var item = (ShopItem)lb.Items[e.Index];
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        bool selected = (e.State & DrawItemState.Selected) != 0;
        bool canAfford = _player.Gold >= item.Price;
        bool levelOk = _player.Level >= item.ReqLevel;

        using var bg = new SolidBrush(selected ? Color.FromArgb(50, 50, 80) : Color.FromArgb(20, 20, 35));
        g.FillRectangle(bg, e.Bounds);

        // Rarity bar
        using var barBrush = new SolidBrush(item.RarityColor);
        g.FillRectangle(barBrush, e.Bounds.X, e.Bounds.Y + 2, 3, e.Bounds.Height - 4);

        // Icon
        using var iconFont = new Font("Segoe UI Emoji", 16f);
        g.DrawString(item.Icon, iconFont, Brushes.White, e.Bounds.X + 8, e.Bounds.Y + 8);

        // Name
        using var nameFont = new Font("Microsoft JhengHei UI", 9.5f, FontStyle.Bold);
        using var nameBrush = new SolidBrush(item.RarityColor);
        var nameText = item.DisplayName.Substring(item.DisplayName.IndexOf(' ') + 1);
        g.DrawString(nameText, nameFont, nameBrush, e.Bounds.X + 42, e.Bounds.Y + 3);

        // Stats
        using var statFont = new Font("Microsoft JhengHei UI", 7.5f);
        using var statBrush = new SolidBrush(Color.FromArgb(160, 160, 180));
        g.DrawString(item.StatsText, statFont, statBrush, e.Bounds.X + 42, e.Bounds.Y + 22);

        // Price + level requirement (right side)
        var priceColor = canAfford ? Color.Gold : Color.FromArgb(255, 80, 80);
        using var priceFont = new Font("Microsoft JhengHei UI", 9f, FontStyle.Bold);
        using var priceBrush = new SolidBrush(priceColor);
        var priceText = $"{item.Price}G";
        var priceSize = g.MeasureString(priceText, priceFont);
        g.DrawString(priceText, priceFont, priceBrush, e.Bounds.Right - priceSize.Width - 8, e.Bounds.Y + 4);

        if (!levelOk)
        {
            using var lvlFont = new Font("Microsoft JhengHei UI", 7f);
            using var lvlBrush = new SolidBrush(Color.FromArgb(255, 80, 80));
            g.DrawString($"Lv.{item.ReqLevel}", lvlFont, lvlBrush, e.Bounds.Right - 40, e.Bounds.Y + 24);
        }

        // Separator
        using var sepPen = new Pen(Color.FromArgb(40, 40, 60));
        g.DrawLine(sepPen, e.Bounds.X + 5, e.Bounds.Bottom - 1, e.Bounds.Right - 5, e.Bounds.Bottom - 1);
    }

    private void ShopList_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (sender is not ListBox lb || lb.SelectedItem is not ShopItem item)
        {
            _btnBuy.Enabled = false;
            _lblDetail.Text = "";
            return;
        }

        bool canAfford = _player.Gold >= item.Price;
        bool levelOk = _player.Level >= item.ReqLevel;
        bool bagOk = !_player.Inventory.IsFull;

        var lines = new List<string>
        {
            $"{item.DisplayName}",
            $"",
            $"稀有度: {item.RarityName}",
            $"",
            $"── 屬性 ──"
        };
        if (item.ATK > 0) lines.Add($"  ⚔ 攻擊 +{item.ATK}");
        if (item.DEF > 0) lines.Add($"  🛡 防禦 +{item.DEF}");
        if (item.HP > 0) lines.Add($"  ❤ 血量 +{item.HP}");
        if (item.MP > 0) lines.Add($"  💎 魔力 +{item.MP}");
        lines.Add("");
        lines.Add($"── 需求 ──");
        lines.Add($"  💰 價格: {item.Price} G {(canAfford ? "✔" : "✖ 金幣不足")}");
        lines.Add($"  📊 等級: Lv.{item.ReqLevel} {(levelOk ? "✔" : "✖ 等級不足")}");
        if (!bagOk) lines.Add($"  🎒 背包已滿！");
        lines.Add("");
        lines.Add($"  賣出價: {item.Price / 3} G");

        _lblDetail.Text = string.Join("\n", lines);
        _lblDetail.ForeColor = item.RarityColor;
        _btnBuy.Enabled = canAfford && levelOk && bagOk;
        _btnBuy.Text = canAfford ? $"💰 購買（{item.Price}G）" : "💰 金幣不足";
    }

    private void BtnBuy_Click(object? sender, EventArgs e)
    {
        var lb = GetActiveList();
        if (lb?.SelectedItem is not ShopItem item) return;

        if (_player.Gold < item.Price)
        {
            MessageBox.Show("金幣不足！", "無法購買", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (_player.Level < item.ReqLevel)
        {
            MessageBox.Show($"需要等級 {item.ReqLevel}！", "等級不足", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (_player.Inventory.IsFull)
        {
            MessageBox.Show("背包已滿！請先整理背包。", "背包已滿", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        _player.Gold -= item.Price;
        var equip = item.ToEquipment();
        _player.Inventory.Add(equip);
        _onChanged();
        RefreshGold();

        // Re-trigger selection to update buy button state
        ShopList_SelectedIndexChanged(lb, EventArgs.Empty);

        // Refresh all lists to update afford colors
        _lstWeapons.Invalidate();
        _lstArmors.Invalidate();
        _lstHelmets.Invalidate();
        _lstAccessories.Invalidate();

        MessageBox.Show($"購買了 {equip.Icon} {equip.Name}！\n已放入背包。",
            "購買成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private ListBox? GetActiveList() => _tabs.SelectedIndex switch
    {
        0 => _lstWeapons,
        1 => _lstArmors,
        2 => _lstHelmets,
        3 => _lstAccessories,
        _ => null
    };

    private void RefreshGold()
    {
        _lblGold.Text = $"💰 持有金幣: {_player.Gold} G　　🎒 背包: {_player.Inventory.Items.Count}/{_player.Inventory.MaxSize}";
    }
}
