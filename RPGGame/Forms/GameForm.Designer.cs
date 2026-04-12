namespace RPGGame.Forms;

partial class GameForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();

        // ── Player Panel (Left) ──
        playerPanel = new Panel
        {
            Dock = DockStyle.Left, Width = 210,
            BackColor = Color.FromArgb(25, 25, 40),
            Padding = new Padding(10)
        };
        int py = 10;
        lblPlayerTitle = MakeLabel("⚔ 勇者", 10, py, 190, 30,
            new Font("Segoe UI", 14f, FontStyle.Bold), Color.Gold, ContentAlignment.MiddleCenter);
        py += 38;
        lblLevel = MakeLabel("等級: 1", 10, py, 190, 22,
            new Font("Segoe UI", 11f), Color.White);
        py += 30;
        var sep1 = MakeSep(10, py, 190);
        py += 10;
        lblHP = MakeLabel("HP: 100 / 100", 10, py, 190, 20,
            new Font("Segoe UI", 9f), Color.FromArgb(100, 255, 100));
        py += 22;
        hpBar = MakeBar(10, py, 190, 16, 100);
        py += 24;
        lblMP = MakeLabel("MP: 30 / 30", 10, py, 190, 20,
            new Font("Segoe UI", 9f), Color.FromArgb(100, 150, 255));
        py += 22;
        mpBar = MakeBar(10, py, 190, 16, 30);
        py += 30;
        var sep2 = MakeSep(10, py, 190);
        py += 10;
        lblATK = MakeLabel("⚔ 攻擊: 12", 10, py, 190, 22,
            new Font("Segoe UI", 10f), Color.FromArgb(255, 150, 100));
        py += 25;
        lblDEF = MakeLabel("🛡 防禦: 5", 10, py, 190, 22,
            new Font("Segoe UI", 10f), Color.FromArgb(100, 200, 255));
        py += 35;
        var sep3 = MakeSep(10, py, 190);
        py += 10;
        lblGold = MakeLabel("💰 金幣: 0", 10, py, 190, 22,
            new Font("Segoe UI", 10f, FontStyle.Bold), Color.Gold);
        playerPanel.Controls.AddRange([lblPlayerTitle, lblLevel, sep1, lblHP, hpBar, lblMP, mpBar,
            sep2, lblATK, lblDEF, sep3, lblGold]);

        // ── Log Panel (Right) ──
        logPanel = new Panel
        {
            Dock = DockStyle.Right, Width = 300,
            BackColor = Color.FromArgb(20, 20, 35),
            Padding = new Padding(5)
        };
        var logTitle = MakeLabel("📜 戰鬥紀錄", 5, 0, 290, 28,
            new Font("Segoe UI", 10f, FontStyle.Bold), Color.FromArgb(200, 200, 220));
        logTitle.Dock = DockStyle.Top;
        battleLog = new RichTextBox
        {
            Dock = DockStyle.Fill, ReadOnly = true,
            BackColor = Color.FromArgb(15, 15, 25), ForeColor = Color.White,
            Font = new Font("Consolas", 9f),
            BorderStyle = BorderStyle.None, ScrollBars = RichTextBoxScrollBars.Vertical
        };
        logPanel.Controls.Add(battleLog);
        logPanel.Controls.Add(logTitle);

        // ── Action Panel (Bottom) ──
        actionPanel = new Panel
        {
            Dock = DockStyle.Bottom, Height = 90,
            BackColor = Color.FromArgb(30, 30, 45), Padding = new Padding(10)
        };
        var btnFont = new Font("Segoe UI", 10f, FontStyle.Bold);
        int bx = 15;
        btnAttack = MakeBtn("⚔ 攻擊", bx, 8, 110, 36, btnFont, Color.FromArgb(180, 60, 60)); bx += 120;
        btnHeavy = MakeBtn("💥 重擊", bx, 8, 110, 36, btnFont, Color.FromArgb(180, 100, 30)); bx += 120;
        btnHeal = MakeBtn("💚 治療", bx, 8, 110, 36, btnFont, Color.FromArgb(30, 150, 80)); bx += 120;
        btnFlee = MakeBtn("🏃 逃跑", bx, 8, 110, 36, btnFont, Color.FromArgb(100, 100, 120)); bx += 120;
        btnHunt = MakeBtn("🔍 搜尋怪物", bx, 8, 120, 36, btnFont, Color.FromArgb(60, 60, 180)); bx += 130;
        btnHunt.Enabled = true;
        btnEquipment = MakeBtn("🎒 裝備", bx, 8, 90, 36, btnFont, Color.FromArgb(140, 100, 40)); bx += 100;
        btnEquipment.Enabled = true;
        btnShop = MakeBtn("🏪 商店", bx, 8, 90, 36, btnFont, Color.FromArgb(180, 140, 20)); bx += 100;
        btnShop.Enabled = true;
        btnSettings = MakeBtn("⚙ 設定", bx, 8, 90, 36, btnFont, Color.FromArgb(80, 80, 110));
        btnSettings.Enabled = true;

        lblEXP = MakeLabel("經驗: 0 / 50", 15, 50, 200, 18,
            new Font("Segoe UI", 9f), Color.FromArgb(255, 215, 0));
        expBar = MakeBar(15, 68, 500, 14, 50);
        expBar.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top;

        actionPanel.Controls.AddRange([btnAttack, btnHeavy, btnHeal, btnFlee, btnHunt, btnEquipment, btnShop, btnSettings, lblEXP, expBar]);
        actionPanel.Resize += (_, _) =>
        {
            if (actionPanel.ClientSize.Width > 0)
                btnSettings.Location = new Point(actionPanel.ClientSize.Width - btnSettings.Width - 15, 8);
        };
        btnAttack.Click += BtnAttack_Click;
        btnHeavy.Click += BtnHeavy_Click;
        btnHeal.Click += BtnHeal_Click;
        btnFlee.Click += BtnFlee_Click;
        btnHunt.Click += BtnHunt_Click;
        btnEquipment.Click += BtnEquipment_Click;
        btnShop.Click += BtnShop_Click;
        btnSettings.Click += BtnSettings_Click;

        // ── Monster Panel (Center) ──
        monsterPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(15, 15, 28) };
        battleAnimator = new BattleAnimator { Dock = DockStyle.Fill };
        lblMonsterSymbol = MakeLabel("", 0, 0, 300, 130,
            new Font("Segoe UI Emoji", 72f), Color.White, ContentAlignment.MiddleCenter);
        lblMonsterName = MakeLabel("", 0, 0, 300, 35,
            new Font("Segoe UI", 16f, FontStyle.Bold), Color.White, ContentAlignment.MiddleCenter);
        monsterHpBar = MakeBar(0, 0, 250, 18, 100);
        monsterHpBar.Visible = false;
        lblMonsterHP = MakeLabel("", 0, 0, 250, 20,
            new Font("Segoe UI", 9f), Color.FromArgb(255, 100, 100), ContentAlignment.MiddleCenter);
        lblMonsterHP.Visible = false;
        lblPrompt = MakeLabel("🔍 點擊 [搜尋怪物] 開始戰鬥！", 0, 0, 400, 40,
            new Font("Segoe UI", 14f), Color.FromArgb(150, 150, 180), ContentAlignment.MiddleCenter);
        monsterPanel.Controls.AddRange([battleAnimator, lblMonsterSymbol, lblMonsterName, monsterHpBar, lblMonsterHP, lblPrompt]);
        monsterPanel.Resize += MonsterPanel_Resize;

        // ── Form ──
        SuspendLayout();
        Controls.Add(monsterPanel);
        Controls.Add(playerPanel);
        Controls.Add(logPanel);
        Controls.Add(actionPanel);
        Text = "⚔ 打怪練等 RPG";
        Size = new Size(1100, 700);
        MinimumSize = new Size(900, 550);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(15, 15, 28);
        ResumeLayout(false);
        PerformLayout();
    }

    private static Label MakeLabel(string text, int x, int y, int w, int h,
        Font font, Color foreColor, ContentAlignment align = ContentAlignment.MiddleLeft)
        => new()
        {
            Text = text, Location = new Point(x, y), Size = new Size(w, h),
            Font = font, ForeColor = foreColor, BackColor = Color.Transparent,
            AutoSize = false, TextAlign = align
        };

    private static Label MakeSep(int x, int y, int w)
        => new() { Location = new Point(x, y), Size = new Size(w, 2), BackColor = Color.FromArgb(60, 60, 80), AutoSize = false };

    private static ProgressBar MakeBar(int x, int y, int w, int h, int max)
        => new() { Location = new Point(x, y), Size = new Size(w, h), Maximum = max, Value = max, Style = ProgressBarStyle.Continuous };

    private static Button MakeBtn(string text, int x, int y, int w, int h, Font font, Color bg)
        => new()
        {
            Text = text, Location = new Point(x, y), Size = new Size(w, h),
            Font = font, BackColor = bg, ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat, Enabled = false
        };

    private Panel playerPanel, logPanel, actionPanel, monsterPanel;
    private BattleAnimator battleAnimator;
    private Label lblPlayerTitle, lblLevel, lblHP, lblMP, lblATK, lblDEF, lblGold, lblEXP;
    private Label lblMonsterSymbol, lblMonsterName, lblMonsterHP, lblPrompt;
    private ProgressBar hpBar, mpBar, expBar, monsterHpBar;
    private RichTextBox battleLog;
    private Button btnAttack, btnHeavy, btnHeal, btnFlee, btnHunt, btnEquipment, btnShop, btnSettings;
}
