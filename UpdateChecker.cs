using System;
using System.IO;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Reflection;
using System.Text.Json;
using System.Threading.Tasks;

namespace Spider;

// 通过 GitHub Releases 的 latest 接口检查新版本；任何网络 / 解析错误都返回 null，不影响程序运行
public static class UpdateChecker
{
    public const string Repo = "tanxin123/desktopPets";
    public static string PageUrl => $"https://github.com/{Repo}/releases/latest";

    public static Version Current => Assembly.GetExecutingAssembly().GetName().Version ?? new Version(1, 0, 0);

    // 应用内更新只在运行文件名正好是 DesktopPet.exe 时可用（开发时的 dotnet 宿主等情况不支持）
    public static bool CanSelfUpdate =>
        string.Equals(Path.GetFileName(Environment.ProcessPath), "DesktopPet.exe", StringComparison.OrdinalIgnoreCase);

    // 把 Release 里的 DesktopPet.exe 下载到当前 exe 旁边的 .new 文件；标签格式、文件大小或文件头不对就放弃，返回 null
    public static async Task<string?> DownloadAsync(string tag)
    {
        try
        {
            if (!CanSelfUpdate || !Regex.IsMatch(tag, @"^v?\d+(\.\d+){1,3}$")) return null;
            string dest = Environment.ProcessPath! + ".new";
            using var http = new HttpClient { Timeout = TimeSpan.FromMinutes(5) };
            http.DefaultRequestHeaders.UserAgent.ParseAdd("DesktopPet");
            using var resp = await http.GetAsync($"https://github.com/{Repo}/releases/download/{tag}/DesktopPet.exe", HttpCompletionOption.ResponseHeadersRead);
            resp.EnsureSuccessStatusCode();
            await using (var fs = File.Create(dest)) await resp.Content.CopyToAsync(fs);
            var info = new FileInfo(dest);
            bool ok = info.Length > 1_000_000;
            if (ok) { using var f = File.OpenRead(dest); ok = f.ReadByte() == 'M' && f.ReadByte() == 'Z'; }
            if (!ok) { File.Delete(dest); return null; }
            return dest;
        }
        catch { return null; }
    }

    public static async Task<(Version Latest, string Tag, string Url)?> CheckAsync()
    {
        try
        {
            using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };
            http.DefaultRequestHeaders.UserAgent.ParseAdd("DesktopPet");
            var json = await http.GetStringAsync($"https://api.github.com/repos/{Repo}/releases/latest");
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;
            string tag = root.GetProperty("tag_name").GetString() ?? "";
            string url = root.TryGetProperty("html_url", out var u) ? (u.GetString() ?? PageUrl) : PageUrl;
            if (!Version.TryParse(tag.TrimStart('v', 'V'), out var v)) return null;
            return (v, tag, url);
        }
        catch { return null; }
    }
}
