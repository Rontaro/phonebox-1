namespace PhoneBox.Agent;

/// <summary>
/// One picture per page for its photo background ("A picture for this page"), uploaded in Settings › Pages and kept
/// under the config folder as page-pictures/&lt;page id&gt;.&lt;ext&gt;. Each is a <see cref="WallpaperStore"/>, so
/// it takes the same pictures (JPEG, PNG or WEBP up to 4 MB, no SVG) and has the same revision, which the panel puts
/// in the address so the phone keeps an unchanged picture. A page that is removed loses its picture on the next save.
/// </summary>
public sealed class PagePictures(string? dir = null)
{
    private readonly string _dir = dir ?? Path.Combine(AppPaths.ConfigDir, "page-pictures");
    private readonly Lock _gate = new();
    private readonly Dictionary<string, WallpaperStore> _stores = new(StringComparer.Ordinal);

    /// <summary>A page id as the settings make them (lower-case letters, digits and dashes): never a path.</summary>
    public static bool ValidId(string? id) =>
        id is { Length: > 0 and <= 100 } && id.All(c => c is (>= 'a' and <= 'z') or (>= '0' and <= '9') or '-');

    private WallpaperStore? For(string? id)
    {
        if (!ValidId(id)) return null;
        lock (_gate)
        {
            if (!_stores.TryGetValue(id!, out var store)) _stores[id!] = store = new WallpaperStore(_dir, id!, "page picture");
            return store;
        }
    }

    /// <summary>The page picture's revision, or null when the page has none.</summary>
    public long? Revision(string? id) => For(id)?.Revision();

    /// <summary>The page picture and its content type, or null when the page has none.</summary>
    public (byte[] Bytes, string ContentType)? Read(string? id) => For(id)?.Read();

    /// <returns>An error message, or null on success.</returns>
    public string? Save(string? id, byte[]? bytes) => For(id) is { } store ? store.Save(bytes) : "Unknown page";

    /// <returns>An error message when a file could not be deleted (it would still be served), or null.</returns>
    public string? Remove(string? id) => For(id)?.Remove();

    /// <summary>
    /// After a settings save: deletes the pictures of the pages that were saved before and are not among the ids the
    /// save sent (a page removed in the settings, even if a new page there is then given its freed id), then those of
    /// any page that no longer exists.
    /// </summary>
    public void SettingsSaved(IEnumerable<string> before, IEnumerable<string>? sent, Func<IEnumerable<string>> liveIds)
    {
        var kept = new HashSet<string>(sent ?? [], StringComparer.Ordinal);
        foreach (var id in before.Where(id => !kept.Contains(id)).Distinct(StringComparer.Ordinal)) Remove(id);
        Cleanup(liveIds);
    }

    /// <summary>Deletes the pictures of pages that no longer exist (removed, or renamed into another id).</summary>
    public void Cleanup(Func<IEnumerable<string>> liveIds)
    {
        if (!Directory.Exists(_dir)) return;
        var keep = new HashSet<string>(liveIds(), StringComparer.Ordinal);
        List<string> dead;
        try
        {
            dead = Directory.EnumerateFiles(_dir)
                // a .tmp is an upload in progress (under the store's lock) or left by a crash: harmless either way
                .Where(f => !f.EndsWith(".tmp", StringComparison.OrdinalIgnoreCase))
                .Select(f => Path.GetFileNameWithoutExtension(f))
                .Where(id => !keep.Contains(id))
                .Distinct(StringComparer.Ordinal).ToList();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return; }
        foreach (var id in dead)
        {
            // a name that is not a page id is never served, so it is left alone
            if (For(id) is not { } store) continue;
            store.Remove();
            lock (_gate) _stores.Remove(id);
        }
    }
}
