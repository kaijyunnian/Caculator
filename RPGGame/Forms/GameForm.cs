using RPGGame.Engine;
using RPGGame.Models;

namespace RPGGame.Forms;

public partial class GameForm : Form
{
    private readonly Player _player = new();
    private readonly GameEngine _engine = new();
    private readonly LootGenerator _loot = new();
    private Monster? _currentMonster;

    // Settings
    private int _difficulty = 1;
    private bool _autoHunt;
    private bool _showDmgNumbers = true;
    private int _battleSpeed = 1;
    private GameLanguage _language = GameLanguage.TraditionalChinese;

    public GameForm()
    {
        InitializeComponent();
        UpdatePlayerUI();
        Log(Lang.Get("welcome"), Color.Gold);
        Log(Lang.Get("welcome_hint") + "\n", Color.FromArgb(150, 150, 180));
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        MonsterPanel_Resize(this, EventArgs.Empty);
    }

    // ── Battle Actions ──

    private void BtnHunt_Click(object? sender, EventArgs e)
    {
        _currentMonster = _engine.CreateMonster(_player.Level);
        ShowMonster();
        SetCombatButtons(true);
        btnHunt.Enabled = false;
        Log($"\n{string.Format(Lang.Get("monster_appear"), _currentMonster.Name, _currentMonster.Level)}", _currentMonster.Color);
    }

    private void BtnAttack_Click(object? sender, EventArgs e)
    {
        if (_currentMonster == null) return;
        var (dmg, crit, log) = _engine.PlayerAttack(_player, _currentMonster);
        Log(log, crit ? Color.Yellow : Color.Cyan);
        battleAnimator.Play(crit ? BattleEffectType.Critical : BattleEffectType.PlayerSlash, dmg);
        UpdateMonsterUI();
        if (!_currentMonster.IsAlive) { MonsterDefeated(); return; }
        MonsterTurn();
    }

    private void BtnHeavy_Click(object? sender, EventArgs e)
    {
        if (_currentMonster == null) return;
        var (dmg, log) = _engine.PlayerHeavyAttack(_player, _currentMonster);
        if (dmg == 0) { Log(log, Color.Gray); return; }
        Log(log, Color.Orange);
        battleAnimator.Play(BattleEffectType.PlayerHeavy, dmg);
        UpdatePlayerUI(); UpdateMonsterUI();
        if (!_currentMonster.IsAlive) { MonsterDefeated(); return; }
        MonsterTurn();
    }

    private void BtnHeal_Click(object? sender, EventArgs e)
    {
        if (_currentMonster == null) return;
        var (heal, log) = _engine.PlayerHeal(_player);
        if (heal == 0) { Log(log, Color.Gray); return; }
        Log(log, Color.LimeGreen);
        battleAnimator.Play(BattleEffectType.Heal, heal);
        UpdatePlayerUI();
        MonsterTurn();
    }

    private void BtnFlee_Click(object? sender, EventArgs e)
    {
        if (_currentMonster == null) return;
        if (_engine.TryFlee())
        {
            Log(Lang.Get("flee_ok"), Color.FromArgb(150, 150, 180));
            EndBattle();
        }
        else
        {
            Log(Lang.Get("flee_fail"), Color.Gray);
            MonsterTurn();
        }
    }

    // ── Battle Flow ──

    private void MonsterTurn()
    {
        if (_currentMonster == null) return;
        var (dmg, crit, log) = _engine.MonsterAttack(_player, _currentMonster);
        Log(log, crit ? Color.OrangeRed : Color.FromArgb(255, 100, 100));
        battleAnimator.Play(BattleEffectType.MonsterHit, dmg);
        UpdatePlayerUI();
        if (!_player.IsAlive) GameOver();
    }

    private void MonsterDefeated()
    {
        if (_currentMonster == null) return;
        Log($"\n{string.Format(Lang.Get("monster_defeat"), _currentMonster.Name)}", Color.Gold);
        battleAnimator.Play(BattleEffectType.MonsterDefeat);
        _player.EXP += _currentMonster.EXPReward;
        _player.Gold += _currentMonster.GoldReward;
        Log(string.Format(Lang.Get("reward"), _currentMonster.EXPReward, _currentMonster.GoldReward), Color.Gold);
        _player.MP = Math.Min(_player.TotalMaxMP, _player.MP + 5);

        // Loot drop
        var lootItem = _loot.GenerateLoot(_player.Level, _currentMonster.Level);
        if (lootItem != null)
        {
            if (_player.Inventory.Add(lootItem))
            {
                Log(string.Format(Lang.Get("loot_get"), lootItem.Icon, lootItem.Name, lootItem.RarityName), lootItem.RarityColor);
            }
            else
            {
                Log(string.Format(Lang.Get("loot_full"), lootItem.Name, lootItem.SellPrice), Color.FromArgb(200, 180, 100));
                _player.Gold += lootItem.SellPrice;
            }
        }

        while (_player.TryLevelUp())
        {
            Log($"\n{string.Format(Lang.Get("level_up"), _player.Level)}", Color.Yellow);
            Log(string.Format(Lang.Get("level_up_stats"), _player.MaxHP, _player.MaxMP, _player.BaseATK, _player.BaseDEF), Color.Yellow);
            if (_player.IsMaxLevel)
                Log($"\n{string.Format(Lang.Get("level_max"), Player.MaxLevel)}", Color.Gold);
        }

        UpdatePlayerUI();
        EndBattle();
    }

    private void EndBattle()
    {
        _currentMonster = null;
        HideMonster();
        SetCombatButtons(false);
        btnHunt.Enabled = true;

        if (_autoHunt)
        {
            BtnHunt_Click(this, EventArgs.Empty);
        }
    }

    private void BtnSettings_Click(object? sender, EventArgs e)
    {
        using var dlg = new SettingsForm(_player, _difficulty, _autoHunt, _showDmgNumbers, _battleSpeed, _language);
        if (dlg.ShowDialog(this) == DialogResult.OK)
        {
            if (dlg.ResetRequested)
            {
                _player.Reset();
                _currentMonster = null;
                HideMonster();
                SetCombatButtons(false);
                btnHunt.Enabled = true;
                battleLog.Clear();
                Log(Lang.Get("reset_done"), Color.Orange);
                Log(Lang.Get("new_adventure") + "\n", Color.Gold);
            }

            _player.Name = dlg.PlayerName;
            _difficulty = dlg.Difficulty;
            _autoHunt = dlg.AutoHunt;
            _showDmgNumbers = dlg.ShowDamageNumbers;
            _battleSpeed = dlg.BattleSpeed;

            if (_language != dlg.Language)
            {
                _language = dlg.Language;
                Lang.Current = _language;
                ApplyLanguage();
            }

            _engine.DifficultyMultiplier = _difficulty switch
            {
                0 => 0.7f,  // 簡單
                2 => 1.5f,  // 困難
                _ => 1.0f   // 普通
            };
            _engine.ExpMultiplier = _difficulty switch
            {
                0 => 1.5f,
                2 => 2.0f,
                _ => 1.0f
            };

            lblPlayerTitle.Text = $"{Lang.Get("hero").Split(' ')[0]} {_player.Name}";
            UpdatePlayerUI();
            string diffName = _difficulty switch { 0 => Lang.Get("diff_easy"), 2 => Lang.Get("diff_hard"), _ => Lang.Get("diff_normal") };
            Log(string.Format(Lang.Get("settings_updated"), diffName), Color.FromArgb(150, 150, 200));
        }
    }

    private void BtnEquipment_Click(object? sender, EventArgs e)
    {
        using var dlg = new EquipmentForm(_player, _player.Equips, _player.Inventory, () => UpdatePlayerUI());
        dlg.ShowDialog(this);
        UpdatePlayerUI();
    }

    private void BtnShop_Click(object? sender, EventArgs e)
    {
        using var dlg = new ShopForm(_player, () => UpdatePlayerUI());
        dlg.ShowDialog(this);
        UpdatePlayerUI();
    }

    private void GameOver()
    {
        Log("\n" + Lang.Get("game_over"), Color.Red);
        SetCombatButtons(false);
        btnHunt.Enabled = false;

        if (MessageBox.Show(Lang.Get("game_over_msg"),
            Lang.Get("game_over_title"), MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
        {
            _player.Reset();
            UpdatePlayerUI();
            EndBattle();
            battleLog.Clear();
            Log(Lang.Get("new_adventure"), Color.Gold);
            Log(Lang.Get("hunt_hint") + "\n", Color.FromArgb(150, 150, 180));
            btnHunt.Enabled = true;
        }
    }

    // ── UI Updates ──

    private void ApplyLanguage()
    {
        Text = Lang.Get("title");
        lblPlayerTitle.Text = $"⚔ {_player.Name}";
        btnAttack.Text = Lang.Get("btn_attack");
        btnHeavy.Text = Lang.Get("btn_heavy");
        btnHeal.Text = Lang.Get("btn_heal");
        btnFlee.Text = Lang.Get("btn_flee");
        btnHunt.Text = Lang.Get("btn_hunt");
        btnEquipment.Text = Lang.Get("btn_equip");
        btnShop.Text = Lang.Get("btn_shop");
        btnSettings.Text = Lang.Get("btn_settings");
        lblPrompt.Text = Lang.Get("prompt");
        UpdatePlayerUI();
    }

    private void UpdatePlayerUI()
    {
        lblLevel.Text = $"{Lang.Get("level")}: {_player.Level}";
        lblHP.Text = $"{Lang.Get("hp")}: {_player.HP} / {_player.TotalMaxHP}";
        SetBar(hpBar, _player.HP, _player.TotalMaxHP);
        lblMP.Text = $"{Lang.Get("mp")}: {_player.MP} / {_player.TotalMaxMP}";
        SetBar(mpBar, _player.MP, _player.TotalMaxMP);
        lblATK.Text = $"{Lang.Get("atk")}: {_player.ATK}";
        lblDEF.Text = $"{Lang.Get("def")}: {_player.DEF}";
        lblGold.Text = $"{Lang.Get("gold")}: {_player.Gold}";
        lblEXP.Text = _player.IsMaxLevel
            ? $"{Lang.Get("exp")}: {string.Format(Lang.Get("exp_max"), Player.MaxLevel)}"
            : $"{Lang.Get("exp")}: {_player.EXP} / {_player.ExpToNext}";
        SetBar(expBar, _player.IsMaxLevel ? 1 : _player.EXP, _player.IsMaxLevel ? 1 : _player.ExpToNext);
    }

    private void UpdateMonsterUI()
    {
        if (_currentMonster == null) return;
        SetBar(monsterHpBar, _currentMonster.HP, _currentMonster.MaxHP);
        lblMonsterHP.Text = $"{Lang.Get("hp")}: {_currentMonster.HP} / {_currentMonster.MaxHP}";
    }

    private void ShowMonster()
    {
        if (_currentMonster == null) return;
        lblMonsterSymbol.Text = _currentMonster.Symbol;
        lblMonsterSymbol.ForeColor = _currentMonster.Color;
        lblMonsterSymbol.Visible = true;
        lblMonsterName.Text = $"{_currentMonster.Name}  Lv.{_currentMonster.Level}";
        lblMonsterName.ForeColor = _currentMonster.Color;
        lblMonsterName.Visible = true;
        monsterHpBar.Visible = true;
        lblMonsterHP.Visible = true;
        lblPrompt.Visible = false;
        battleAnimator.ShowCharacters(_currentMonster.Symbol, _currentMonster.Color);
        UpdateMonsterUI();
    }

    private void HideMonster()
    {
        lblMonsterSymbol.Visible = false;
        lblMonsterName.Visible = false;
        monsterHpBar.Visible = false;
        lblMonsterHP.Visible = false;
        lblPrompt.Visible = true;
        battleAnimator.HideCharacters();
    }

    private void SetCombatButtons(bool on)
    {
        btnAttack.Enabled = on;
        btnHeavy.Enabled = on;
        btnHeal.Enabled = on;
        btnFlee.Enabled = on;
    }

    private static void SetBar(ProgressBar bar, int val, int max)
    {
        bar.Maximum = Math.Max(1, max);
        bar.Value = Math.Clamp(val, 0, bar.Maximum);
    }

    private void Log(string text, Color? color = null)
    {
        battleLog.SelectionStart = battleLog.TextLength;
        battleLog.SelectionLength = 0;
        battleLog.SelectionColor = color ?? Color.White;
        battleLog.AppendText(text + Environment.NewLine);
        battleLog.ScrollToCaret();
    }

    private void MonsterPanel_Resize(object? sender, EventArgs e)
    {
        int cx = monsterPanel.Width / 2;
        int cy = monsterPanel.Height / 2 - 50;
        Center(lblMonsterSymbol, cx, cy - 80);
        Center(lblMonsterName, cx, cy + 50);
        Center(monsterHpBar, cx, cy + 90);
        Center(lblMonsterHP, cx, cy + 112);
        Center(lblPrompt, cx, cy);
    }

    private static void Center(Control c, int cx, int y) =>
        c.Location = new Point(cx - c.Width / 2, y);
}
