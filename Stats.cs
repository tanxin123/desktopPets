using System;
using System.IO;
using System.Text.Json;

namespace Spider;

// 使用统计，存放在 %AppData%\DesktopPet\stats.json；读写出错一律忽略，不影响运行
public sealed class Stats
{
    public long Feeds { get; set; }        // 吃完的食物份数
    public long Dashes { get; set; }       // 被点击冲刺的次数
    public long Catches { get; set; }      // 逗宠物模式里扑到光标的次数
    public long Drags { get; set; }        // 被拖拽的次数
    public double Distance { get; set; }   // 累计走过的距离（屏幕像素，拖拽不计）
    public double Seconds { get; set; }    // 累计陪伴时长（秒，全屏隐藏期间不计）

    static readonly string FilePath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "DesktopPet", "stats.json");

    public static readonly Stats Cur = Load();

    static Stats Load()
    {
        try
        {
            if (File.Exists(FilePath))
                return JsonSerializer.Deserialize<Stats>(File.ReadAllText(FilePath)) ?? new Stats();
        }
        catch { }
        return new Stats();
    }

    public void Save()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
            File.WriteAllText(FilePath, JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true }));
        }
        catch { }
    }
}
