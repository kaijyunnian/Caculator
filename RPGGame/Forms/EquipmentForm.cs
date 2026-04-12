using System.Drawing.Drawing2D;
using RPGGame.Models;

namespace RPGGame.Forms;

public class EquipmentForm : Form
{
    private readonly Player _player;
    private readonly EquipmentSet _equips;
    private readonly Inventory _inventory;
    private readonly Action _onChanged;

    private Panel _equipPanel = null!;
    private Panel _invPanel = null!;
    private Label _lblStats = null!;
    private ListBox _invList = null!;
    private Label _lblItemDetail = null!;
    private Button _btnEquip = null!;
    private Button _btnSell = null!;
    private Button _btnClose = null!;

    // Slot display panels
    private readonly Panel[] _slotPanels = new Panel[4];
    private readonly Label[] _slotLabels = new Label[4];
    private readonly Label[] _slotNames = new Label[4];
    private EquipSlot? _selectedSlot;

    public EquipmentForm(Player player, EquipmentSet equips, Inventory inventory, Action onChanged)
    {
        _player = player;
        _equips = equips;
        _inventory = inventory;
        _onChanged = onChanged;
        InitUI();
        RefreshAll();
    }

    private void InitUI()
    {
        Text = "🎒 裝備與背包";
        Size = new Size(700, 560);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false; MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        BackColor = Color.FromArgb(25, 25, 40);
        ShowInTaskbar = false;

        var titleFont = new Font("Microsoft JhengHei UI", 10f, FontStyle.Bold);
        var labelFont = new Font("Microsoft JhengHei UI", 9f);

        // ── Left: Equipped slots ──
        _equipPanel = new Panel
        {
            Location = new Point(10, 10), Size = new Size(310, 320),
            BackColor = Color.FromArgb(30, 30, 50)
        };
        AddTitle(_equipPanel, "⚔ 已裝備", 0, 2);

        var slots = new[] { EquipSlot.Weapon, EquipSlot.Armor, EquipSlot.Helmet, EquipSlot.Accessory };
        string[] slotIcons = ["🗡 武器", "🛡 護甲", "⛑ 頭盔", "💍 飾品"];
        for (int i = 0; i < 4; i++)
        {
            int y = 35 + i * 70;
            var slot = slots[i];
            var panel = new Panel
            {
                Location = new Point(8, y), Size = new Size(292, 62),
                BackColor = Color.FromArgb(40, 40, 65), Cursor = Cursors.Hand,
                Tag = slot
            };
            panel.Paint += SlotPanel_Paint;

            var icon = new Label
            {
                Text = "—", Location = new Point(8, 5), Size = new Size(50, 50),
                Font = new Font("Segoe UI Emoji", 24f), ForeColor = Color.Gray,
                BackColor = Color.Transparent, TextAlign = ContentAlignment.MiddleCenter
            };

            var name = new Label
            {
                Text = $"[{slotIcons[i]}] 空", Location = new Point(62, 8), Size = new Size(220, 44),
                Font = labelFont, ForeColor = Color.Gray,
                BackColor = Color.Transparent, AutoSize = false
            };

            int idx = i;
            panel.Click += (_, _) => SlotClicked(slots[idx]);
            icon.Click += (_, _) => SlotClicked(slots[idx]);
            name.Click += (_, _) => SlotClicked(slots[idx]);

            panel.Controls.Add(icon);
            panel.Controls.Add(name);
            _slotPanels[i] = panel;
            _slotLabels[i] = icon;
            _slotNames[i] = name;
            _equipPanel.Controls.Add(panel);
        }
        Controls.Add(_equipPanel);

        // ── Stats summary ──
        _lblStats = new Label
        {
            Location = new Point(10, 335), Size = new Size(310, 55),
            Font = labelFont, ForeColor = Color.FromArgb(200, 200, 220),
            BackColor = Color.FromArgb(30, 30, 50), AutoSize = false, Padding = new Padding(8)
        };
        Controls.Add(_lblStats);

        // ── Right: Inventory ──
        _invPanel = new Panel
        {
            Location = new Point(330, 10), Size = new Size(345, 320),
            BackColor = Color.FromArgb(30, 30, 50)
        };
        AddTitle(_invPanel, "🎒 背包", 0, 2);

        _invList = new ListBox
        {
            Location = new Point(5, 32), Size = new Size(335, 282),
            BackColor = Color.FromArgb(20, 20, 35), ForeColor = Color.White,
            Font = new Font("Microsoft JhengHei UI", 10f),
            BorderStyle = BorderStyle.None, DrawMode = DrawMode.OwnerDrawFixed,
            ItemHeight = 36
        };
        _invList.DrawItem += InvList_DrawItem;
        _invList.SelectedIndexChanged += InvList_SelectedIndexChanged;
        _invPanel.Controls.Add(_invList);
        Controls.Add(_invPanel);

        // ── Item detail ──
        _lblItemDetail = new Label
        {
            Location = new Point(330, 335), Size = new Size(345, 55),
            Font = labelFont, ForeColor = Color.FromArgb(200, 200, 220),
            BackColor = Color.FromArgb(30, 30, 50), AutoSize = false, Padding = new Padding(8)
        };
        Controls.Add(_lblItemDetail);

        // ── Buttons ──
        int by = 400;
        _btnEquip = MakeButton("⬆ 裝備", 330, by, 110, 36, Color.FromArgb(0, 122, 204));
        _btnEquip.Click += BtnEquip_Click;
        _btnEquip.Enabled = false;

        _btnSell = MakeButton("💰 賣出", 450, by, 110, 36, Color.FromArgb(180, 140, 20));
        _btnSell.Click += BtnSell_Click;
        _btnSell.Enabled = false;

        var btnUnequip = MakeButton("⬇ 卸下", 10, by, 110, 36, Color.FromArgb(150, 80, 30));
        btnUnequip.Click += BtnUnequip_Click;

        _btnClose = MakeButton("✖ 關閉", 570, by, 105, 36, Color.FromArgb(80, 80, 100));
        _btnClose.Click += (_, _) => Close();

        Controls.AddRange([_btnEquip, _btnSell, btnUnequip, _btnClose]);

        // ── Info label ──
        var infoLabel = new Label
        {
            Text = "💡 點擊裝備欄位可卸下，點擊背包物品可裝備或賣出",
            Location = new Point(10, 445), Size = new Size(665, 25),
            Font = new Font("Microsoft JhengHei UI", 8.5f), ForeColor = Color.FromArgb(120, 120, 150),
            BackColor = Color.Transparent, AutoSize = false, TextAlign = ContentAlignment.MiddleCenter
        };
        Controls.Add(infoLabel);

        // Gold display
        var goldLabel = new Label
        {
            Text = "", Location = new Point(10, 475), Size = new Size(665, 22),
            Font = new Font("Microsoft JhengHei UI", 10f, FontStyle.Bold), ForeColor = Color.Gold,
            BackColor = Color.Transparent, AutoSize = false, TextAlign = ContentAlignment.MiddleCenter,
            Tag = "gold"
        };
        Controls.Add(goldLabel);
    }

    private void RefreshAll()
    {
        RefreshSlots();
        RefreshInventory();
        RefreshStats();
        RefreshGold();
    }

    private void RefreshSlots()
    {
        var slots = new[] { EquipSlot.Weapon, EquipSlot.Armor, EquipSlot.Helmet, EquipSlot.Accessory };
        string[] emptyIcons = ["🗡", "🛡", "⛑", "💍"];
        string[] slotNames = ["武器", "護甲", "頭盔", "飾品"];

        for (int i = 0; i < 4; i++)
        {
            var item = _equips.Get(slots[i]);
            if (item != null)
            {
                _slotLabels[i].Text = item.Icon;
                _slotLabels[i].ForeColor = item.RarityColor;
                _slotNames[i].Text = $"{item.Name}\n{item.StatsText}";
                _slotNames[i].ForeColor = item.RarityColor;
            }
            else
            {
                _slotLabels[i].Text = emptyIcons[i];
                _slotLabels[i].ForeColor = Color.FromArgb(80, 80, 100);
                _slotNames[i].Text = $"[{slotNames[i]}] 空";
                _slotNames[i].ForeColor = Color.Gray;
            }
        }
    }

    private void RefreshInventory()
    {
        _invList.Items.Clear();
        foreach (var item in _inventory.Items)
            _invList.Items.Add(item);
        _lblItemDetail.Text = "";
        _btnEquip.Enabled = false;
        _btnSell.Enabled = false;
    }

    private void RefreshStats()
    {
        int atkBonus = _equips.TotalATK, defBonus = _equips.TotalDEF;
        int hpBonus = _equips.TotalHP, mpBonus = _equips.TotalMP;
        _lblStats.Text = $"📊 裝備加成: 攻擊+{atkBonus}  防禦+{defBonus}  血量+{hpBonus}  魔力+{mpBonus}\n" +
                         $"總計: 攻擊 {_player.ATK + atkBonus}  防禦 {_player.DEF + defBonus}";
    }

    private void RefreshGold()
    {
        var lbl = Controls.OfType<Label>().FirstOrDefault(l => l.Tag as string == "gold");
        if (lbl != null) lbl.Text = $"💰 金幣: {_player.Gold}　　🎒 背包: {_inventory.Items.Count}/{_inventory.MaxSize}";
    }

    private void SlotClicked(EquipSlot slot)
    {
        _selectedSlot = slot;
        var item = _equips.Get(slot);
        if (item != null)
        {
            _lblItemDetail.Text = $"{item.Icon} {item.Name}（{item.RarityName} {item.SlotName}）\n{item.StatsText}";
            _lblItemDetail.ForeColor = item.RarityColor;
        }
    }

    private void BtnUnequip_Click(object? sender, EventArgs e)
    {
        if (_selectedSlot == null) return;
        var item = _equips.Get(_selectedSlot.Value);
        if (item == null) return;
        if (_inventory.IsFull)
        {
            MessageBox.Show("背包已滿！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        _equips.Unequip(_selectedSlot.Value);
        _inventory.Add(item);
        _onChanged();
        RefreshAll();
    }

    private void BtnEquip_Click(object? sender, EventArgs e)
    {
        if (_invList.SelectedItem is not Equipment item) return;
        if (item.RequiredLevel > _player.Level)
        {
            MessageBox.Show($"需要等級 {item.RequiredLevel} 才能裝備！", "等級不足", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        _inventory.Remove(item);
        var old = _equips.Equip(item);
        if (old != null) _inventory.Add(old);
        _onChanged();
        RefreshAll();
    }

    private void BtnSell_Click(object? sender, EventArgs e)
    {
        if (_invList.SelectedItem is not Equipment item) return;
        if (MessageBox.Show($"確定要賣出 {item.Name} 嗎？\n獲得 {item.SellPrice} 金幣",
            "賣出裝備", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
        {
            _inventory.Remove(item);
            _player.Gold += item.SellPrice;
            _onChanged();
            RefreshAll();
        }
    }

    private void InvList_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_invList.SelectedItem is Equipment item)
        {
            _lblItemDetail.Text = $"{item.Icon} {item.Name}（{item.RarityName} {item.SlotName}）\n" +
                                  $"{item.StatsText}　需求等級: {item.RequiredLevel}　賣價: {item.SellPrice}G";
            _lblItemDetail.ForeColor = item.RarityColor;
            _btnEquip.Enabled = true;
            _btnSell.Enabled = true;
        }
        else
        {
            _btnEquip.Enabled = false;
            _btnSell.Enabled = false;
        }
    }

    private void InvList_DrawItem(object? sender, DrawItemEventArgs e)
    {
        if (e.Index < 0) return;
        e.DrawBackground();
        var item = (Equipment)_invList.Items[e.Index];

        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        bool selected = (e.State & DrawItemState.Selected) != 0;
        using var bg = new SolidBrush(selected ? Color.FromArgb(50, 50, 80) : Color.FromArgb(20, 20, 35));
        g.FillRectangle(bg, e.Bounds);

        // Rarity left bar
        using var barBrush = new SolidBrush(item.RarityColor);
        g.FillRectangle(barBrush, e.Bounds.X, e.Bounds.Y + 2, 3, e.Bounds.Height - 4);

        // Icon
        using var iconFont = new Font("Segoe UI Emoji", 14f);
        g.DrawString(item.Icon, iconFont, Brushes.White, e.Bounds.X + 8, e.Bounds.Y + 4);

        // Name
        using var nameFont = new Font("Microsoft JhengHei UI", 9.5f, FontStyle.Bold);
        using var nameBrush = new SolidBrush(item.RarityColor);
        g.DrawString(item.Name, nameFont, nameBrush, e.Bounds.X + 38, e.Bounds.Y + 2);

        // Stats
        using var statFont = new Font("Microsoft JhengHei UI", 7.5f);
        using var statBrush = new SolidBrush(Color.FromArgb(160, 160, 180));
        g.DrawString(item.StatsText, statFont, statBrush, e.Bounds.X + 38, e.Bounds.Y + 19);

        // Rarity tag
        using var tagFont = new Font("Microsoft JhengHei UI", 7f);
        var tagText = item.RarityName;
        var tagSize = g.MeasureString(tagText, tagFont);
        g.DrawString(tagText, tagFont, nameBrush, e.Bounds.Right - tagSize.Width - 8, e.Bounds.Y + 4);
    }

    private void SlotPanel_Paint(object? sender, PaintEventArgs e)
    {
        if (sender is not Panel p) return;
        using var pen = new Pen(Color.FromArgb(60, 60, 90), 1);
        e.Graphics.DrawRectangle(pen, 0, 0, p.Width - 1, p.Height - 1);
    }

    private void AddTitle(Panel parent, string text, int x, int y)
    {
        parent.Controls.Add(new Label
        {
            Text = text, Location = new Point(x + 8, y), AutoSize = true,
            Font = new Font("Microsoft JhengHei UI", 10f, FontStyle.Bold),
            ForeColor = Color.Gold, BackColor = Color.Transparent
        });
    }

    private Button MakeButton(string text, int x, int y, int w, int h, Color bg)
    {
        var btn = new Button
        {
            Text = text, Location = new Point(x, y), Size = new Size(w, h),
            Font = new Font("Microsoft JhengHei UI", 9.5f, FontStyle.Bold),
            BackColor = bg, ForeColor = Color.White, FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand
        };
        btn.FlatAppearance.BorderSize = 0;
        Controls.Add(btn);
        return btn;
    }
}
