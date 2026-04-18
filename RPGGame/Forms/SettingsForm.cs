using RPGGame.Engine;
using RPGGame.Models;

namespace RPGGame.Forms;

public class SettingsForm : Form
{
    private readonly Player _player;
    private TextBox _txtName = null!;
    private TrackBar _trkDifficulty = null!;
    private Label _lblDiffDesc = null!;
    private CheckBox _chkAutoHunt = null!;
    private CheckBox _chkShowDmgNumbers = null!;
    private NumericUpDown _nudBattleSpeed = null!;
    private ComboBox _cboLanguage = null!;
    private Button _btnResetGame = null!;
    private Button _btnOk = null!;
    private Button _btnCancel = null!;
    private Label _lblStats = null!;

    // Settings results
    public string PlayerName { get; private set; } = "";
    public int Difficulty { get; private set; } = 1;
    public bool AutoHunt { get; private set; }
    public bool ShowDamageNumbers { get; private set; } = true;
    public int BattleSpeed { get; private set; } = 1;
    public bool ResetRequested { get; private set; }
    public GameLanguage Language { get; private set; }

    public SettingsForm(Player player, int currentDifficulty, bool autoHunt, bool showDmg, int battleSpeed, GameLanguage language)
    {
        _player = player;
        Difficulty = currentDifficulty;
        AutoHunt = autoHunt;
        ShowDamageNumbers = showDmg;
        BattleSpeed = battleSpeed;
        Language = language;
        InitUI();
    }

    private void InitUI()
    {
        Text = "⚙ 遊戲設定";
        Size = new Size(1000, 1200);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        BackColor = Color.FromArgb(25, 25, 40);
        ShowInTaskbar = false;

        int y = 15;
        var titleFont = new Font("Microsoft JhengHei UI", 10f, FontStyle.Bold);
        var labelFont = new Font("Microsoft JhengHei UI", 9f);
        var valFont = new Font("Microsoft JhengHei UI", 10f);

        // ── 勇者名稱 ──
        AddLabel("👤 勇者名稱", 20, y, titleFont, Color.Gold); y += 28;
        _txtName = new TextBox
        {
            Location = new Point(20, y), Size = new Size(400, 30),
            Font = valFont, Text = _player.Name,
            BackColor = Color.FromArgb(40, 40, 60), ForeColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle
        };
        Controls.Add(_txtName); y += 42;

        // ── 難度設定 ──
        AddSep(y); y += 10;
        AddLabel("⚔ 難度設定", 20, y, titleFont, Color.FromArgb(255, 180, 100)); y += 28;
        _trkDifficulty = new TrackBar
        {
            Location = new Point(20, y), Size = new Size(400, 40),
            Minimum = 0, Maximum = 2, Value = Difficulty,
            TickStyle = TickStyle.Both, BackColor = Color.FromArgb(25, 25, 40)
        };
        _trkDifficulty.ValueChanged += (_, _) => UpdateDifficultyLabel();
        Controls.Add(_trkDifficulty); y += 45;
        _lblDiffDesc = new Label
        {
            Location = new Point(20, y), Size = new Size(400, 48),
            Font = labelFont, ForeColor = Color.FromArgb(180, 180, 200),
            BackColor = Color.Transparent, AutoSize = false
        };
        Controls.Add(_lblDiffDesc); y += 55;
        UpdateDifficultyLabel();

        // ── 戰鬥設定 ──
        AddSep(y); y += 10;
        AddLabel("🎮 戰鬥設定", 20, y, titleFont, Color.FromArgb(100, 200, 255)); y += 28;

        _chkAutoHunt = new CheckBox
        {
            Text = "自動搜尋怪物（戰鬥結束後自動尋找下一隻）",
            Location = new Point(20, y), Size = new Size(400, 24),
            Font = labelFont, ForeColor = Color.White, BackColor = Color.Transparent,
            Checked = AutoHunt
        };
        Controls.Add(_chkAutoHunt); y += 30;

        _chkShowDmgNumbers = new CheckBox
        {
            Text = "顯示傷害數值",
            Location = new Point(20, y), Size = new Size(400, 24),
            Font = labelFont, ForeColor = Color.White, BackColor = Color.Transparent,
            Checked = ShowDamageNumbers
        };
        Controls.Add(_chkShowDmgNumbers); y += 34;

        AddLabel("⏱ 戰鬥速度", 20, y, labelFont, Color.FromArgb(200, 200, 220));
        _nudBattleSpeed = new NumericUpDown
        {
            Location = new Point(130, y - 2), Size = new Size(60, 26),
            Font = valFont, Minimum = 1, Maximum = 3, Value = BattleSpeed,
            BackColor = Color.FromArgb(40, 40, 60), ForeColor = Color.White
        };
        var speedLabel = new Label
        {
            Text = "（1=慢, 2=普通, 3=快）", Location = new Point(195, y + 2), AutoSize = true,
            Font = labelFont, ForeColor = Color.Gray, BackColor = Color.Transparent
        };
        Controls.Add(_nudBattleSpeed);
        Controls.Add(speedLabel); y += 45;

        // ── 語言設定 ──
        AddSep(y); y += 10;
        AddLabel(Lang.Get("settings_lang"), 20, y, titleFont, Color.FromArgb(100, 220, 180)); y += 28;
        _cboLanguage = new ComboBox
        {
            Location = new Point(20, y), Size = new Size(250, 30),
            Font = valFont, DropDownStyle = ComboBoxStyle.DropDownList,
            BackColor = Color.FromArgb(40, 40, 60), ForeColor = Color.White
        };
        _cboLanguage.Items.AddRange(["繁體中文", "English", "日本語"]);
        _cboLanguage.SelectedIndex = Language switch
        {
            GameLanguage.English => 1,
            GameLanguage.Japanese => 2,
            _ => 0
        };
        Controls.Add(_cboLanguage); y += 42;

        // ── 角色狀態 ──
        AddSep(y); y += 10;
        AddLabel("📊 角色狀態", 20, y, titleFont, Color.FromArgb(150, 255, 150)); y += 28;
        _lblStats = new Label
        {
            Location = new Point(20, y), Size = new Size(400, 50),
            Font = labelFont, ForeColor = Color.FromArgb(200, 200, 220),
            BackColor = Color.Transparent, AutoSize = false,
            Text = string.Format(Lang.Get("stats_fmt"),
                _player.Level, _player.HP, _player.MaxHP, _player.MP, _player.MaxMP,
                _player.ATK, _player.DEF, _player.Gold)
        };
        Controls.Add(_lblStats); y += 52;

        // ── 重置遊戲 ──
        _btnResetGame = new Button
        {
            Text = "🔄 重置遊戲（重新開始）", Location = new Point(20, y), Size = new Size(400, 34),
            Font = new Font("Microsoft JhengHei UI", 9f, FontStyle.Bold),
            BackColor = Color.FromArgb(120, 30, 30), ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand
        };
        _btnResetGame.FlatAppearance.BorderSize = 0;
        _btnResetGame.Click += (_, _) =>
        {
            if (MessageBox.Show(Lang.Get("settings_reset_confirm"), Lang.Get("settings_reset_title"),
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                ResetRequested = true;
                DialogResult = DialogResult.OK;
                Close();
            }
        };
        Controls.Add(_btnResetGame); y += 50;

        // ── OK / Cancel ──
        _btnOk = new Button
        {
            Text = "✔ 確認", Location = new Point(200, y), Size = new Size(105, 36),
            Font = new Font("Microsoft JhengHei UI", 10f, FontStyle.Bold),
            BackColor = Color.FromArgb(0, 122, 204), ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat, DialogResult = DialogResult.OK
        };
        _btnOk.FlatAppearance.BorderSize = 0;
        _btnOk.Click += (_, _) => SaveAndClose();

        _btnCancel = new Button
        {
            Text = "✖ 取消", Location = new Point(315, y), Size = new Size(105, 36),
            Font = new Font("Microsoft JhengHei UI", 10f, FontStyle.Bold),
            BackColor = Color.FromArgb(80, 80, 100), ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat, DialogResult = DialogResult.Cancel
        };
        _btnCancel.FlatAppearance.BorderSize = 0;

        Controls.Add(_btnOk);
        Controls.Add(_btnCancel);
        AcceptButton = _btnOk;
        CancelButton = _btnCancel;
    }

    private void SaveAndClose()
    {
        PlayerName = _txtName.Text.Trim();
        if (string.IsNullOrEmpty(PlayerName)) PlayerName = "勇者";
        Difficulty = _trkDifficulty.Value;
        AutoHunt = _chkAutoHunt.Checked;
        ShowDamageNumbers = _chkShowDmgNumbers.Checked;
        BattleSpeed = (int)_nudBattleSpeed.Value;
        Language = _cboLanguage.SelectedIndex switch
        {
            1 => GameLanguage.English,
            2 => GameLanguage.Japanese,
            _ => GameLanguage.TraditionalChinese
        };
    }

    private void UpdateDifficultyLabel()
    {
        int v = _trkDifficulty.Value;
        string[] diffNames = [Lang.Get("diff_easy"), Lang.Get("diff_normal"), Lang.Get("diff_hard")];
        string[] diffDescs = [Lang.Get("diff_easy_desc"), Lang.Get("diff_normal_desc"), Lang.Get("diff_hard_desc")];
        _lblDiffDesc.Text = $"{diffNames[v]}\n{diffDescs[v]}";
        _lblDiffDesc.ForeColor = v switch
        {
            0 => Color.FromArgb(100, 255, 100),
            2 => Color.FromArgb(255, 100, 100),
            _ => Color.FromArgb(255, 255, 150)
        };
    }

    private Label AddLabel(string text, int x, int y, Font font, Color color)
    {
        var lbl = new Label
        {
            Text = text, Location = new Point(x, y), AutoSize = true,
            Font = font, ForeColor = color, BackColor = Color.Transparent
        };
        Controls.Add(lbl);
        return lbl;
    }

    private void AddSep(int y)
    {
        Controls.Add(new Label
        {
            Location = new Point(20, y), Size = new Size(400, 1),
            BackColor = Color.FromArgb(60, 60, 80), AutoSize = false
        });
    }
}
