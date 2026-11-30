using System;
using System.IO;
using System.Text.Json;

namespace Spider;

// 自定义宠物的参数，存放在 %AppData%\DesktopPet\custom.json；文件缺失时生成模板，损坏或越界的值回退 / 限制到合理范围
public sealed class CustomConfig
{
    public double ImageSize { get; set; } = 80;        // 图片显示的边长（像素）
    public double ImageRotation { get; set; } = 0;     // 图片顺时针旋转角度，用来把“头”转到朝上
    public double Scale { get; set; } = 1;             // 身体整体缩放
    public double LegScale { get; set; } = 1;          // 腿的整体缩放（长度、落点）
    public string Food { get; set; } = "crumb";        // 食物：fly / crumb / leaf / sugar / worm

    static readonly string FilePath = System.IO.Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "DesktopPet", "custom.json");

    public static CustomConfig Load()
    {
        var c = new CustomConfig();
        try
        {
            if (File.Exists(FilePath))
                c = JsonSerializer.Deserialize<CustomConfig>(File.ReadAllText(FilePath)) ?? c;
            else
            {
                Directory.CreateDirectory(System.IO.Path.GetDirectoryName(FilePath)!);
                File.WriteAllText(FilePath, JsonSerializer.Serialize(c, new JsonSerializerOptions { WriteIndented = true }));
            }
        }
        catch { c = new CustomConfig(); }

        c.ImageSize = Math.Clamp(c.ImageSize, 20, 300);
        c.Scale = Math.Clamp(c.Scale, 0.3, 3);
        c.LegScale = Math.Clamp(c.LegScale, 0.3, 3);
        if (double.IsNaN(c.ImageRotation)) c.ImageRotation = 0;
        if (c.Food is not ("fly" or "crumb" or "leaf" or "sugar" or "worm")) c.Food = "crumb";
        return c;
    }
}
