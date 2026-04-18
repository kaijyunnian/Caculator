namespace RPGGame.Engine;

public enum GameLanguage
{
    TraditionalChinese,
    English,
    Japanese
}

public static class Lang
{
    public static GameLanguage Current { get; set; } = GameLanguage.TraditionalChinese;

    public static string Get(string key) => Current switch
    {
        GameLanguage.English => EN.GetValueOrDefault(key, key),
        GameLanguage.Japanese => JP.GetValueOrDefault(key, key),
        _ => ZH.GetValueOrDefault(key, key)
    };

    public static string LanguageName => Current switch
    {
        GameLanguage.English => "English",
        GameLanguage.Japanese => "日本語",
        _ => "繁體中文"
    };

    // ══════════════════════════════════════
    //  繁體中文
    // ══════════════════════════════════════
    private static readonly Dictionary<string, string> ZH = new()
    {
        // UI
        ["title"] = "⚔ 打怪練等 RPG",
        ["hero"] = "⚔ 勇者",
        ["level"] = "等級",
        ["hp"] = "血量",
        ["mp"] = "魔力",
        ["atk"] = "⚔ 攻擊",
        ["def"] = "🛡 防禦",
        ["gold"] = "💰 金幣",
        ["exp"] = "經驗",
        ["exp_max"] = "MAX（等級 {0}）",
        ["battle_log"] = "📜 戰鬥紀錄",
        ["btn_attack"] = "⚔ 攻擊",
        ["btn_heavy"] = "💥 重擊",
        ["btn_heal"] = "💚 治療",
        ["btn_flee"] = "🏃 逃跑",
        ["btn_hunt"] = "🔍 搜尋怪物",
        ["btn_equip"] = "🎒 裝備",
        ["btn_shop"] = "🏪 商店",
        ["btn_settings"] = "⚙ 設定",
        ["prompt"] = "🔍 點擊 [搜尋怪物] 開始戰鬥！",

        // Battle
        ["welcome"] = "⚔ 歡迎來到打怪練等 RPG！",
        ["welcome_hint"] = "點擊 [搜尋怪物] 開始你的冒險！",
        ["monster_appear"] = "══ 野生的 {0} Lv.{1} 出現了！══",
        ["attack_normal"] = "⚔ 對 {0} 造成 {1} 點傷害",
        ["attack_crit"] = "💥 爆擊！對 {0} 造成 {1} 點傷害！",
        ["heavy_attack"] = "💥 重擊！對 {0} 造成 {1} 點傷害！",
        ["no_mp"] = "❌ 魔力不足！（需要 {0} MP）",
        ["heal"] = "💚 恢復了 {0} 點生命值！",
        ["monster_attack"] = "🔴 {0} 發動攻擊！你受到 {1} 點傷害",
        ["monster_crit"] = "‼ {0} 爆擊！你受到 {1} 點傷害！",
        ["flee_ok"] = "🏃 成功逃跑了！",
        ["flee_fail"] = "❌ 逃跑失敗！",
        ["monster_defeat"] = "✨ {0} 被擊敗了！",
        ["reward"] = "  +{0} 經驗  +{1} 金幣",
        ["loot_get"] = "  🎁 獲得裝備: {0} {1}（{2}）",
        ["loot_full"] = "  🎁 得到 {0}，但背包已滿！自動賣出 {1}G",
        ["level_up"] = "🎉 升級了！→ 等級 {0}！",
        ["level_up_stats"] = "  血量:{0} 魔力:{1} 攻擊:{2} 防禦:{3}",
        ["level_max"] = "👑 恭喜達到最高等級 {0}！",
        ["game_over"] = "☠☠☠ 遊戲結束 ☠☠☠",
        ["game_over_msg"] = "你已經被擊敗了！\n要重新開始冒險嗎？",
        ["game_over_title"] = "遊戲結束",
        ["reset_done"] = "🔄 遊戲已重置！",
        ["new_adventure"] = "⚔ 新的冒險開始了...",
        ["hunt_hint"] = "點擊 [搜尋怪物] 尋找怪物！",

        // Settings
        ["settings_title"] = "⚙ 遊戲設定",
        ["settings_name"] = "👤 勇者名稱",
        ["settings_diff"] = "⚔ 難度設定",
        ["settings_battle"] = "🎮 戰鬥設定",
        ["settings_auto"] = "自動搜尋怪物（戰鬥結束後自動尋找下一隻）",
        ["settings_showdmg"] = "顯示傷害數值",
        ["settings_speed"] = "⏱ 戰鬥速度",
        ["settings_speed_hint"] = "（1=慢, 2=普通, 3=快）",
        ["settings_stats"] = "📊 角色狀態",
        ["settings_lang"] = "🌐 語言設定",
        ["settings_reset"] = "🔄 重置遊戲（重新開始）",
        ["settings_reset_confirm"] = "確定要重置遊戲嗎？\n所有進度將會消失！",
        ["settings_reset_title"] = "確認重置",
        ["settings_ok"] = "✔ 確認",
        ["settings_cancel"] = "✖ 取消",
        ["settings_updated"] = "⚙ 設定已更新（難度: {0}）",
        ["diff_easy"] = "🟢 簡單",
        ["diff_normal"] = "🟡 普通",
        ["diff_hard"] = "🔴 困難",
        ["diff_easy_desc"] = "怪物血量 -30%，攻擊 -20%\n經驗值 +50%，適合新手冒險者",
        ["diff_normal_desc"] = "標準難度\n平衡的戰鬥體驗",
        ["diff_hard_desc"] = "怪物血量 +50%，攻擊 +30%\n經驗值 +100%，勇者的挑戰！",
        ["stats_fmt"] = "等級: {0}　血量: {1}/{2}　魔力: {3}/{4}\n攻擊: {5}　防禦: {6}　金幣: {7}",

        // Monsters
        ["m_slime"] = "史萊姆", ["m_rat"] = "巨鼠", ["m_bat"] = "蝙蝠", ["m_goblin"] = "哥布林",
        ["m_wolf"] = "野狼", ["m_skeleton"] = "骷髏兵", ["m_orc"] = "獸人", ["m_spider"] = "巨蜘蛛",
        ["m_dknight"] = "暗黑騎士", ["m_troll"] = "巨魔", ["m_firemage"] = "火焰法師", ["m_wyvern"] = "飛龍",
        ["m_dragon"] = "巨龍", ["m_demon"] = "魔王", ["m_lich"] = "巫妖王", ["m_darkgod"] = "暗神",
    };

    // ══════════════════════════════════════
    //  English
    // ══════════════════════════════════════
    private static readonly Dictionary<string, string> EN = new()
    {
        ["title"] = "⚔ Monster Slayer RPG",
        ["hero"] = "⚔ HERO",
        ["level"] = "Level",
        ["hp"] = "HP",
        ["mp"] = "MP",
        ["atk"] = "⚔ ATK",
        ["def"] = "🛡 DEF",
        ["gold"] = "💰 Gold",
        ["exp"] = "EXP",
        ["exp_max"] = "MAX (Lv.{0})",
        ["battle_log"] = "📜 Battle Log",
        ["btn_attack"] = "⚔ Attack",
        ["btn_heavy"] = "💥 Heavy",
        ["btn_heal"] = "💚 Heal",
        ["btn_flee"] = "🏃 Flee",
        ["btn_hunt"] = "🔍 Hunt",
        ["btn_equip"] = "🎒 Equip",
        ["btn_shop"] = "🏪 Shop",
        ["btn_settings"] = "⚙ Settings",
        ["prompt"] = "🔍 Press [Hunt] to start!",

        ["welcome"] = "⚔ Welcome to Monster Slayer RPG!",
        ["welcome_hint"] = "Press [Hunt] to begin your adventure!",
        ["monster_appear"] = "══ A wild {0} Lv.{1} appears! ══",
        ["attack_normal"] = "⚔ {1} damage to {0}",
        ["attack_crit"] = "💥 CRITICAL! {1} damage to {0}!",
        ["heavy_attack"] = "💥 Heavy Attack! {1} damage to {0}!",
        ["no_mp"] = "❌ Not enough MP! (need {0})",
        ["heal"] = "💚 Recovered {0} HP!",
        ["monster_attack"] = "🔴 {0} attacks! Took {1} damage",
        ["monster_crit"] = "‼ {0} CRIT! Took {1} damage!",
        ["flee_ok"] = "🏃 Fled successfully!",
        ["flee_fail"] = "❌ Failed to flee!",
        ["monster_defeat"] = "✨ {0} defeated!",
        ["reward"] = "  +{0} EXP  +{1} Gold",
        ["loot_get"] = "  🎁 Loot: {0} {1} ({2})",
        ["loot_full"] = "  🎁 Got {0}, bag full! Sold for {1}G",
        ["level_up"] = "🎉 LEVEL UP! → Level {0}!",
        ["level_up_stats"] = "  HP:{0} MP:{1} ATK:{2} DEF:{3}",
        ["level_max"] = "👑 Reached max level {0}!",
        ["game_over"] = "☠☠☠ GAME OVER ☠☠☠",
        ["game_over_msg"] = "You have been defeated!\nRestart the adventure?",
        ["game_over_title"] = "Game Over",
        ["reset_done"] = "🔄 Game reset!",
        ["new_adventure"] = "⚔ A new adventure begins...",
        ["hunt_hint"] = "Press [Hunt] to find a monster!",

        ["settings_title"] = "⚙ Settings",
        ["settings_name"] = "👤 Hero Name",
        ["settings_diff"] = "⚔ Difficulty",
        ["settings_battle"] = "🎮 Battle Settings",
        ["settings_auto"] = "Auto-hunt (find next monster after battle)",
        ["settings_showdmg"] = "Show damage numbers",
        ["settings_speed"] = "⏱ Battle Speed",
        ["settings_speed_hint"] = "(1=Slow, 2=Normal, 3=Fast)",
        ["settings_stats"] = "📊 Character Stats",
        ["settings_lang"] = "🌐 Language",
        ["settings_reset"] = "🔄 Reset Game (Start Over)",
        ["settings_reset_confirm"] = "Reset the game?\nAll progress will be lost!",
        ["settings_reset_title"] = "Confirm Reset",
        ["settings_ok"] = "✔ OK",
        ["settings_cancel"] = "✖ Cancel",
        ["settings_updated"] = "⚙ Settings updated (Difficulty: {0})",
        ["diff_easy"] = "🟢 Easy",
        ["diff_normal"] = "🟡 Normal",
        ["diff_hard"] = "🔴 Hard",
        ["diff_easy_desc"] = "Monster HP -30%, ATK -20%\nEXP +50%, for beginners",
        ["diff_normal_desc"] = "Standard difficulty\nBalanced experience",
        ["diff_hard_desc"] = "Monster HP +50%, ATK +30%\nEXP +100%, a true challenge!",
        ["stats_fmt"] = "Lv: {0}　HP: {1}/{2}　MP: {3}/{4}\nATK: {5}　DEF: {6}　Gold: {7}",

        ["m_slime"] = "Slime", ["m_rat"] = "Rat", ["m_bat"] = "Bat", ["m_goblin"] = "Goblin",
        ["m_wolf"] = "Wolf", ["m_skeleton"] = "Skeleton", ["m_orc"] = "Orc", ["m_spider"] = "Giant Spider",
        ["m_dknight"] = "Dark Knight", ["m_troll"] = "Troll", ["m_firemage"] = "Fire Mage", ["m_wyvern"] = "Wyvern",
        ["m_dragon"] = "Dragon", ["m_demon"] = "Demon Lord", ["m_lich"] = "Lich King", ["m_darkgod"] = "Dark God",
    };

    // ══════════════════════════════════════
    //  日本語
    // ══════════════════════════════════════
    private static readonly Dictionary<string, string> JP = new()
    {
        ["title"] = "⚔ モンスター討伐RPG",
        ["hero"] = "⚔ 勇者",
        ["level"] = "レベル",
        ["hp"] = "HP",
        ["mp"] = "MP",
        ["atk"] = "⚔ 攻撃",
        ["def"] = "🛡 防御",
        ["gold"] = "💰 ゴールド",
        ["exp"] = "経験値",
        ["exp_max"] = "MAX（レベル{0}）",
        ["battle_log"] = "📜 戦闘ログ",
        ["btn_attack"] = "⚔ 攻撃",
        ["btn_heavy"] = "💥 強撃",
        ["btn_heal"] = "💚 回復",
        ["btn_flee"] = "🏃 逃走",
        ["btn_hunt"] = "🔍 探索",
        ["btn_equip"] = "🎒 装備",
        ["btn_shop"] = "🏪 ショップ",
        ["btn_settings"] = "⚙ 設定",
        ["prompt"] = "🔍 [探索] を押してバトル開始！",

        ["welcome"] = "⚔ モンスター討伐RPGへようこそ！",
        ["welcome_hint"] = "[探索] を押して冒険を始めよう！",
        ["monster_appear"] = "══ 野生の {0} Lv.{1} が現れた！══",
        ["attack_normal"] = "⚔ {0} に {1} ダメージ",
        ["attack_crit"] = "💥 クリティカル！{0} に {1} ダメージ！",
        ["heavy_attack"] = "💥 強撃！{0} に {1} ダメージ！",
        ["no_mp"] = "❌ MPが足りない！（{0} MP必要）",
        ["heal"] = "💚 HPが {0} 回復した！",
        ["monster_attack"] = "🔴 {0} の攻撃！{1} ダメージを受けた",
        ["monster_crit"] = "‼ {0} のクリティカル！{1} ダメージ！",
        ["flee_ok"] = "🏃 逃走に成功した！",
        ["flee_fail"] = "❌ 逃走に失敗した！",
        ["monster_defeat"] = "✨ {0} を倒した！",
        ["reward"] = "  +{0} 経験値  +{1} ゴールド",
        ["loot_get"] = "  🎁 装備獲得: {0} {1}（{2}）",
        ["loot_full"] = "  🎁 {0} を入手、カバンが満杯！{1}Gで売却",
        ["level_up"] = "🎉 レベルアップ！→ レベル {0}！",
        ["level_up_stats"] = "  HP:{0} MP:{1} 攻撃:{2} 防御:{3}",
        ["level_max"] = "👑 最高レベル {0} に到達！",
        ["game_over"] = "☠☠☠ ゲームオーバー ☠☠☠",
        ["game_over_msg"] = "倒されてしまった！\nもう一度冒険しますか？",
        ["game_over_title"] = "ゲームオーバー",
        ["reset_done"] = "🔄 ゲームをリセットしました！",
        ["new_adventure"] = "⚔ 新しい冒険が始まる...",
        ["hunt_hint"] = "[探索] でモンスターを探そう！",

        ["settings_title"] = "⚙ ゲーム設定",
        ["settings_name"] = "👤 勇者の名前",
        ["settings_diff"] = "⚔ 難易度",
        ["settings_battle"] = "🎮 バトル設定",
        ["settings_auto"] = "自動探索（バトル後に自動で次のモンスターを探す）",
        ["settings_showdmg"] = "ダメージ数値を表示",
        ["settings_speed"] = "⏱ バトル速度",
        ["settings_speed_hint"] = "（1=遅い, 2=普通, 3=速い）",
        ["settings_stats"] = "📊 キャラステータス",
        ["settings_lang"] = "🌐 言語設定",
        ["settings_reset"] = "🔄 ゲームリセット（最初から）",
        ["settings_reset_confirm"] = "ゲームをリセットしますか？\n全ての進行が消えます！",
        ["settings_reset_title"] = "リセット確認",
        ["settings_ok"] = "✔ 決定",
        ["settings_cancel"] = "✖ キャンセル",
        ["settings_updated"] = "⚙ 設定更新（難易度: {0}）",
        ["diff_easy"] = "🟢 イージー",
        ["diff_normal"] = "🟡 ノーマル",
        ["diff_hard"] = "🔴 ハード",
        ["diff_easy_desc"] = "モンスターHP -30%、攻撃 -20%\n経験値 +50%、初心者向け",
        ["diff_normal_desc"] = "標準難易度\nバランスの良い体験",
        ["diff_hard_desc"] = "モンスターHP +50%、攻撃 +30%\n経験値 +100%、勇者の挑戦！",
        ["stats_fmt"] = "Lv: {0}　HP: {1}/{2}　MP: {3}/{4}\n攻撃: {5}　防御: {6}　ゴールド: {7}",

        ["m_slime"] = "スライム", ["m_rat"] = "大ネズミ", ["m_bat"] = "コウモリ", ["m_goblin"] = "ゴブリン",
        ["m_wolf"] = "狼", ["m_skeleton"] = "スケルトン", ["m_orc"] = "オーク", ["m_spider"] = "大蜘蛛",
        ["m_dknight"] = "暗黒騎士", ["m_troll"] = "トロル", ["m_firemage"] = "炎の魔法使い", ["m_wyvern"] = "ワイバーン",
        ["m_dragon"] = "ドラゴン", ["m_demon"] = "魔王", ["m_lich"] = "リッチキング", ["m_darkgod"] = "闇の神",
    };
}
