using System;
using System.Collections.Generic;

namespace Spider;

// 简单的中英文切换：代码和菜单里写的都是中文原文，Loc.T 在英文模式下按表翻译；表里没有的词原样返回
public static class Loc
{
    public static bool En;

    static readonly Dictionary<string, string> Map = new()
    {
        // 托盘菜单
        ["蜘蛛"] = "Spider", ["蟑螂"] = "Cockroach", ["甲虫"] = "Beetle", ["蚂蚁"] = "Ant",
        ["蜈蚣"] = "Centipede", ["瓢虫"] = "Ladybug", ["自定义"] = "Custom",
        ["宠物大小"] = "Pet size", ["小"] = "Small", ["中"] = "Medium", ["大"] = "Large",
        ["移动速度"] = "Speed", ["慢速"] = "Slow", ["正常"] = "Normal", ["快速"] = "Fast",
        ["活动范围"] = "Area", ["所有显示器"] = "All monitors",
        ["退出快捷键"] = "Exit hotkey",
        ["启用喂食"] = "Enable feeding", ["全屏时自动隐藏"] = "Hide when fullscreen", ["跟随鼠标"] = "Follow mouse",
        ["开机自启"] = "Start with Windows", ["音效"] = "Sound", ["随CPU占用变速"] = "Speed up with CPU load",
        ["自动检查更新"] = "Auto check for updates", ["检查更新"] = "Check for updates", ["设置…"] = "Settings…",
        ["导出配置到桌面"] = "Export config to desktop", ["从桌面导入配置"] = "Import config from desktop",
        ["同时出现的宠物（最多 4 只）"] = "Extra pets (up to 4)",
        ["定时提醒"] = "Reminder", ["5 分钟后提醒"] = "Remind in 5 min", ["15 分钟后提醒"] = "Remind in 15 min",
        ["25 分钟后提醒"] = "Remind in 25 min", ["60 分钟后提醒"] = "Remind in 60 min", ["取消提醒"] = "Cancel reminder",
        ["语言"] = "Language", ["退出"] = "Exit",
    };

    // 翻译一段文字；中文模式或表里没有时原样返回
    public static string T(string zh)
    {
        if (!En || string.IsNullOrEmpty(zh)) return zh;
        if (Map.TryGetValue(zh, out var en)) return en;
        if (zh.StartsWith("显示器 ")) return "Monitor " + zh["显示器 ".Length..];   // 显示器 N
        return zh;
    }

    // 带参数的句子：中文原文用 {0} 占位，英文在表里登记同样占位的译文
    public static string F(string zhFormat, params object[] args) => string.Format(T(zhFormat), args);

    // 登记额外的译文（后续弹窗、气泡、设置窗口的文字用）
    public static void Add(IEnumerable<(string Zh, string En)> items)
    {
        foreach (var (zh, en) in items) Map[zh] = en;
    }
}
