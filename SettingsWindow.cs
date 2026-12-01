using System;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;

namespace Spider;

// 设置窗口：纯代码构建。每改一项就更新 AppSettings，并回调 onChanged(key)，由 App 负责应用到宠物、保存和刷新菜单
public sealed class SettingsWindow : Window
{
    public SettingsWindow(AppSettings s, Action<string> onChanged, int monitorCount = 1)
    {
        Title = Loc.T("桌面宠物 设置");
        Width = 380;
        SizeToContent = SizeToContent.Height;
        CanResize = false;
        Topmost = true;
        ShowInTaskbar = false;
        WindowStartupLocation = WindowStartupLocation.CenterScreen;

        var panel = new StackPanel { Margin = new Thickness(20), Spacing = 10 };

        void Row(string label, Control c)
        {
            var g = new Grid { ColumnDefinitions = new ColumnDefinitions("90,*") };
            g.Children.Add(new TextBlock { Text = Loc.T(label), VerticalAlignment = VerticalAlignment.Center });
            Grid.SetColumn(c, 1);
            g.Children.Add(c);
            panel.Children.Add(g);
        }

        ComboBox Combo(string[] names, string[] keys, string cur, Action<string> set, string key)
        {
            var cb = new ComboBox { ItemsSource = names.Select(n => Loc.T(n)).ToArray(), HorizontalAlignment = HorizontalAlignment.Stretch };
            cb.SelectedIndex = Math.Max(0, Array.IndexOf(keys, cur));
            cb.SelectionChanged += (_, _) =>
            {
                if (cb.SelectedIndex < 0) return;
                set(keys[cb.SelectedIndex]);
                onChanged(key);
            };
            return cb;
        }

        void Check(string text, bool cur, Action<bool> set, string key)
        {
            var c = new CheckBox { Content = Loc.T(text), IsChecked = cur };
            c.IsCheckedChanged += (_, _) => { set(c.IsChecked == true); onChanged(key); };
            panel.Children.Add(c);
        }

        Row("宠物", Combo(new[] { "蜘蛛", "蟑螂", "甲虫", "蚂蚁", "蜈蚣", "瓢虫", "蟋蟀", "自定义" },
            new[] { "spider", "roach", "beetle", "ant", "centipede", "ladybug", "cricket", "custom" }, s.Pet, v => s.Pet = v, "pet"));
        Row("大小", Combo(new[] { "小", "中", "大" }, new[] { "small", "medium", "large" }, s.Size, v => s.Size = v, "size"));
        Row("移动速度", Combo(new[] { "慢速", "正常", "快速" }, new[] { "slow", "normal", "fast" }, s.Speed, v => s.Speed = v, "speed"));
        Row("皮肤", Combo(new[] { "默认", "红色", "金色", "绿色", "蓝色", "紫色" },
            new[] { "default", "red", "gold", "green", "blue", "purple" }, s.Skin, v => s.Skin = v, "skin"));
        // 按实际显示器数量生成选项；配置里的序号超出数量时，下拉框显示“所有显示器”，与运行时的回退一致
        int mc = Math.Max(1, monitorCount);
        var monNames = new string[mc + 1];
        var monKeys = new string[mc + 1];
        monNames[0] = "所有显示器"; monKeys[0] = "0";
        for (int i = 1; i <= mc; i++) { monNames[i] = $"显示器 {i}"; monKeys[i] = i.ToString(); }
        Row("活动范围", Combo(monNames, monKeys, s.Monitor.ToString(), v => s.Monitor = int.Parse(v), "monitor"));

        var hk = new TextBox { Text = s.ExitHotkey, Watermark = Loc.T("例如 Ctrl+Shift+Q") };
        hk.LostFocus += (_, _) =>
        {
            string t = (hk.Text ?? "").Trim();
            if (t.Length == 0 || t == s.ExitHotkey) return;
            s.ExitHotkey = t;
            onChanged("hotkey");
        };
        Row("退出快捷键", hk);

        Check("启用喂食（按住 Ctrl 点击放食物）", s.FeedingEnabled, v => s.FeedingEnabled = v, "feeding");
        Check("全屏时自动隐藏", s.AutoHideFullscreen, v => s.AutoHideFullscreen = v, "hide");
        Check("跟随鼠标", s.FollowMouse, v => s.FollowMouse = v, "follow");
        Check("逗宠物模式（光标当逗猫棒，扑到计分）", s.PlayMode, v => s.PlayMode = v, "play");
        Check("开机自启", s.AutoStart, v => s.AutoStart = v, "autostart");
        Check("随 CPU 占用变速（电脑越忙跑得越快）", s.CpuReact, v => s.CpuReact = v, "cpu");
        Check("音效（吃东西、冲刺）", s.SoundEnabled, v => s.SoundEnabled = v, "sound");
        Check("启动时自动检查更新", s.AutoCheckUpdate, v => s.AutoCheckUpdate = v, "update");

        var st = Stats.Cur;
        panel.Children.Add(new TextBlock
        {
            Text = Loc.F("统计（打开设置时的数值）：喂食 {0} 次，冲刺 {1} 次，被拖拽 {2} 次，扑到光标 {5} 次，累计走了约 {3:0.0} 千像素，陪伴 {4:0.0} 小时", st.Feeds, st.Dashes, st.Drags, st.Distance / 1000, st.Seconds / 3600, st.Catches),
            TextWrapping = Avalonia.Media.TextWrapping.Wrap,
            FontSize = 12,
            Opacity = 0.7,
        });

        var close = new Button { Content = Loc.T("关闭"), HorizontalAlignment = HorizontalAlignment.Right };
        close.Click += (_, _) => Close();
        panel.Children.Add(close);
        Content = panel;
    }
}
