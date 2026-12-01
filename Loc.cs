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
        ["蜈蚣"] = "Centipede", ["瓢虫"] = "Ladybug", ["蟋蟀"] = "Cricket", ["自定义"] = "Custom",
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
        ["逗宠物模式"] = "Play mode", ["逗宠物模式（光标当逗猫棒，扑到计分）"] = "Play mode (cursor as a toy, score pounces)",
        ["抓到啦！第 {0} 次"] = "Got it! #{0}",
        ["语言"] = "Language", ["退出"] = "Exit",
        ["皮肤"] = "Skin", ["默认"] = "Default", ["红色"] = "Red", ["金色"] = "Gold",
        ["绿色"] = "Green", ["蓝色"] = "Blue", ["紫色"] = "Purple",
        // 对话气泡
        ["好饿…"] = "So hungry...", ["好吃！"] = "Yummy!", ["睡醒啦"] = "Just woke up",
        ["时间到啦！"] = "Time's up!", ["哇！"] = "Whoa!", ["放我下来！"] = "Put me down!",
        // 弹窗按钮
        ["确定"] = "OK", ["知道了"] = "Got it", ["稍后"] = "Later", ["前往下载"] = "Download",
        ["忽略此版本"] = "Skip this version", ["立即更新"] = "Update now", ["重启并更新"] = "Restart and update",
        // 弹窗标题
        ["同时出现的宠物"] = "Extra pets", ["发现新版本"] = "New version", ["导出配置"] = "Export config", ["导入配置"] = "Import config",
        // 弹窗内容
        ["最多同时再多出现 4 只，请先取消一只。"] = "Up to 4 extra pets. Please uncheck one first.",
        ["无法连接到 GitHub，请检查网络后再试。"] = "Cannot reach GitHub. Please check your network and try again.",
        ["已是最新版本（v{0}）。"] = "You are up to date (v{0}).",
        ["桌面宠物有新版本 {0}，当前是 v{1}。"] = "A new version {0} is available. You are on v{1}.",
        ["当前运行的文件不是 DesktopPet.exe，不支持应用内更新，请点“前往下载”。"] = "The running file is not DesktopPet.exe, so in-app update is unavailable. Please use \"Download\".",
        ["正在后台下载新版本，完成后会再提示你。"] = "Downloading the new version in the background. You will be notified when it is done.",
        ["下载失败或文件校验未通过，请点“前往下载”从网页更新。"] = "Download failed or the file check did not pass. Please use \"Download\" to update from the web page.",
        ["新版本已下载。点“重启并更新”后程序会退出，替换文件并自动重新启动。"] = "The new version is downloaded. After \"Restart and update\" the app exits, replaces the file and restarts.",
        ["启动更新失败："] = "Failed to start the update: ",
        ["已设置，{0} 分钟后提醒你。"] = "Reminder set for {0} minutes from now.",
        ["{0} 分钟到了。"] = "{0} minutes are up.",
        ["已取消提醒。"] = "Reminder cancelled.", ["当前没有待提醒的事项。"] = "No pending reminder.",
        ["已导出 {0} 个文件到桌面：桌面宠物配置备份.zip"] = "Exported {0} files to the desktop: 桌面宠物配置备份.zip",
        ["导出失败："] = "Export failed: ", ["导入失败："] = "Import failed: ",
        ["桌面上没有找到“桌面宠物配置备份.zip”。"] = "Could not find 桌面宠物配置备份.zip on the desktop.",
        ["备份里没有可用的配置文件。"] = "The backup contains no usable config files.",
        ["已导入 {0} 个文件。程序现在退出，请重新启动让配置生效。"] = "Imported {0} files. The app will exit now; please restart it to apply the config.",
        ["退出快捷键"] = "Exit hotkey",
        ["格式不对，已恢复为 Ctrl+Shift+Q。格式例如 Ctrl+Alt+Q、Ctrl+Shift+F12：至少一个修饰键（Ctrl / Shift / Alt）加一个字母键或 F1~F12。"] = "Invalid format; reset to Ctrl+Shift+Q. Examples: Ctrl+Alt+Q, Ctrl+Shift+F12 - at least one modifier (Ctrl / Shift / Alt) plus a letter key or F1-F12.",
        // 设置窗口
        ["桌面宠物 设置"] = "Desktop Pet Settings", ["例如 Ctrl+Shift+Q"] = "e.g. Ctrl+Shift+Q", ["关闭"] = "Close",
        ["宠物"] = "Pet", ["大小"] = "Size",
        ["启用喂食（按住 Ctrl 点击放食物）"] = "Enable feeding (Ctrl+click to place food)",
        ["随 CPU 占用变速（电脑越忙跑得越快）"] = "Speed up with CPU load",
        ["音效（吃东西、冲刺）"] = "Sound (eating, dashing)", ["启动时自动检查更新"] = "Check for updates on startup",
        ["统计（打开设置时的数值）：喂食 {0} 次，冲刺 {1} 次，被拖拽 {2} 次，扑到光标 {5} 次，累计走了约 {3:0.0} 千像素，陪伴 {4:0.0} 小时"] = "Stats (at the time settings opened): fed {0} times, dashed {1} times, dragged {2} times, pounced on the cursor {5} times, walked about {3:0.0}k pixels, together {4:0.0} hours",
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
