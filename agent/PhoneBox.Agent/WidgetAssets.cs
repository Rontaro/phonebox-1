using System.Security.Cryptography;

namespace PhoneBox.Agent;

/// <summary>
/// The pictures of a Custom HTML widget (#1777), uploaded once in its settings and kept under the config folder as
/// widget-assets/&lt;page id&gt;/&lt;widget id&gt;/&lt;hash&gt;.&lt;ext&gt;. A picture's address holds the SHA-256 of its
/// bytes, so what an address answers never changes and the phone may keep it for good. The widget's page only shows them:
/// its frame stays sandboxed, with no storage of its own (in a browser, BrowserGuard refuses that frame, so only the apps show them). A widget that is removed loses its pictures on the next save.
/// </summary>
public sealed class WidgetAssets(string? dir = null)
{
    /// <summary>Per picture. These are the small images of a page (icons, sprites, covers), of which it may have hundreds.</summary>
    public const int MaxBytes = 1024 * 1024;
    public const int MaxFiles = 1000;
    public const long MaxTotalBytes = 32L * 1024 * 1024;

    /// <summary>The path the panel's frames read a picture from (also on the app's list of image routes).</summary>
    public const string Route = "/api/widget-asset";

    public sealed record Asset(string Hash, long Size, string Url);

    private static readonly (string Ext, string ContentType)[] Types = [(".jpg", "image/jpeg"), (".png", "image/png"), (".webp", "image/webp")];
    private readonly string _dir = dir ?? Path.Combine(AppPaths.ConfigDir, "widget-assets");
    private readonly Lock _gate = new();

    public static bool ValidHash(string? hash) => hash is { Length: 64 } && hash.All(char.IsAsciiHexDigitLower);

    /// <summary>Whether a saved widget can have pictures: a Custom HTML widget, or a Smart Stack with such a card (its
    /// cards have no id, so they share the stack's pictures).</summary>
    public static bool Takes(WidgetConfig w) => w.Type == "html" || StackWidgets.Children(w).Any(c => c.Type == "html");

    private static IEnumerable<(string Page, string Widget)> Owners(AgentConfig cfg) =>
        cfg.Pages.SelectMany(p => (p.Widgets ?? []).Where(Takes).Select(w => (p.Id, w.Id)));

    public static bool Known(AgentConfig cfg, string? page, string? widget) =>
        page is not null && widget is not null && Owners(cfg).Contains((page, widget));

    /// <summary>The widget's folder, or null for ids that are not the settings' own (never a path).</summary>
    private string? Folder(string? page, string? widget) => PagePictures.ValidId(page) && PagePictures.ValidId(widget)
        ? Path.Combine(_dir, PagePictures.Name(page!), PagePictures.Name(widget!)) : null;

    private static string Url(string page, string widget, string hash) => $"/agent{Route}?page={page}&widget={widget}&h={hash}";

    private static List<FileInfo> Files(string folder) => !Directory.Exists(folder) ? []
        : new DirectoryInfo(folder).EnumerateFiles()
            .Where(f => Types.Any(t => t.Ext == f.Extension) && ValidHash(Path.GetFileNameWithoutExtension(f.Name))).ToList();

    /// <summary>The widget's pictures, the newest first.</summary>
    public IReadOnlyList<Asset> List(string? page, string? widget)
    {
        if (Folder(page, widget) is not { } folder) return [];
        lock (_gate)
            return Files(folder).OrderByDescending(f => f.LastWriteTimeUtc).ThenBy(f => f.Name, StringComparer.Ordinal)
                .Select(f => (Hash: Path.GetFileNameWithoutExtension(f.Name), f.Length))
                .Select(f => new Asset(f.Hash, f.Length, Url(page!, widget!, f.Hash))).ToList();
    }

    /// <summary>The picture with this hash, or null when the widget has none or its file no longer holds those bytes.</summary>
    public (byte[] Bytes, string ContentType)? Read(string? page, string? widget, string? hash)
    {
        if (!ValidHash(hash) || Folder(page, widget) is not { } folder) return null;
        lock (_gate)
            foreach (var (ext, contentType) in Types)
            {
                var path = Path.Combine(folder, hash + ext);
                try
                {
                    if (!File.Exists(path)) continue;
                    var bytes = File.ReadAllBytes(path);
                    // kept for good under this address: a file changed by hand must not be
                    if (Hash(bytes) == hash) return (bytes, contentType);
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
            }
        return null;
    }

    /// <summary>Saves a picture; the same one again is the same file. The type comes from its own bytes.</summary>
    public (Asset? Saved, string? Error) Save(string? page, string? widget, byte[]? bytes)
    {
        if (Folder(page, widget) is not { } folder) return (null, "Unknown widget");
        if (bytes is null || bytes.Length > MaxBytes) return (null, $"The picture is larger than {MaxBytes / (1024 * 1024)} MB");
        if (bytes.Length == 0) return (null, "The file is empty");
        if (Types.FirstOrDefault(t => WallpaperStore.LooksValid(t.Ext, bytes)).Ext is not { } ext)
            return (null, "Only JPEG, PNG or WEBP pictures are supported");
        var hash = Hash(bytes);
        lock (_gate)
        {
            var others = Files(folder).Where(f => f.Name != hash + ext).ToList();
            if (others.Count >= MaxFiles) return (null, $"A widget can have up to {MaxFiles} pictures");
            if (others.Sum(f => f.Length) + bytes.Length > MaxTotalBytes)
                return (null, $"A widget's pictures can take up to {MaxTotalBytes / (1024 * 1024)} MB");
            var target = Path.Combine(folder, hash + ext);
            var tmp = target + ".tmp";
            try
            {
                Directory.CreateDirectory(folder);
                File.WriteAllBytes(tmp, bytes);
                File.Move(tmp, target, overwrite: true);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return (null, "The picture could not be saved"); }
            finally { try { File.Delete(tmp); } catch { } }
        }
        return (new Asset(hash, bytes.Length, Url(page!, widget!, hash)), null);
    }

    /// <returns>An error message when the file could not be deleted, or null.</returns>
    public string? Remove(string? page, string? widget, string? hash)
    {
        if (!ValidHash(hash) || Folder(page, widget) is not { } folder) return null;
        lock (_gate)
            foreach (var (ext, _) in Types)
                try { if (Directory.Exists(folder)) File.Delete(Path.Combine(folder, hash + ext)); }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
                { return "The picture is in use and could not be removed. Try again in a moment."; }
        return null;
    }

    /// <summary>Deletes the pictures of widgets that no longer exist, or are not Custom HTML any more. One that can't be
    /// deleted now is tried again at the next save; its widget is gone, so it is not served.</summary>
    public void Cleanup(AgentConfig cfg)
    {
        var keep = Owners(cfg).Select(o => Folder(o.Page, o.Widget)).OfType<string>().ToHashSet(StringComparer.Ordinal);
        lock (_gate)
            try
            {
                if (!Directory.Exists(_dir)) return;
                foreach (var page in Directory.GetDirectories(_dir))
                {
                    foreach (var widget in Directory.GetDirectories(page).Where(w => !keep.Contains(w)))
                        try { Directory.Delete(widget, recursive: true); }
                        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
                    if (!Directory.EnumerateFileSystemEntries(page).Any()) Directory.Delete(page);
                }
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
    }

    private static string Hash(byte[] bytes) => Convert.ToHexStringLower(SHA256.HashData(bytes));

    /// <summary>GET <see cref="Route"/>: one picture of a saved widget, kept for good by whoever asked.</summary>
    internal static IResult Serve(WidgetAssets assets, ConfigStore cfg, HttpResponse res, string? page, string? widget, string? h)
    {
        res.Headers.CacheControl = "no-store";
        res.Headers.XContentTypeOptions = "nosniff";
        if (!Known(cfg.Get(), page, widget) || assets.Read(page, widget, h) is not { } found) return Results.NotFound();
        res.Headers.CacheControl = "private, max-age=31536000, immutable";
        return Results.File(found.Bytes, found.ContentType);
    }

    internal const string UnknownWidget = "Unknown Custom HTML widget (save the settings once first)";

    /// <summary>POST /api/settings/widget-assets: the body is the picture. The settings themselves do not change, so there
    /// is no version to check; the answer holds the address to use in the widget's HTML.</summary>
    internal static async Task<IResult> UploadAsync(WidgetAssets assets, ConfigStore cfg, Stream body, string? page, string? widget)
    {
        if (!Known(cfg.Get(), page, widget)) return Results.NotFound(new { error = UnknownWidget });
        var bytes = await WallpaperStore.ReadBounded(body);
        lock (Program.IconCommit) // a settings save deletes the pictures of the widgets it removes
        {
            if (!Known(cfg.Get(), page, widget)) return Results.NotFound(new { error = UnknownWidget });
            var (saved, error) = assets.Save(page, widget, bytes);
            return error is null ? Results.Ok(saved) : Results.BadRequest(new { error });
        }
    }
}
