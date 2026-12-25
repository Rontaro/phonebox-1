using System.Security.Cryptography;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using PhoneBox.Agent;
using Xunit;

namespace PhoneBox.Agent.Tests;

/// <summary>The pictures of a Custom HTML widget (#1777): storage by hash, upload, removal and what the phone gets.</summary>
public sealed class WidgetAssetTests : IDisposable
{
    private readonly string _dir = Directory.CreateTempSubdirectory("phonebox-widget-assets-").FullName;
    public void Dispose() { try { Directory.Delete(_dir, true); } catch { } }

    private static readonly byte[] Png = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0, 0, 0, 0x0D];
    private static readonly byte[] Jpeg = [0xFF, 0xD8, 0xFF, 0xE0, 0, 0x10];
    private static string Hash(byte[] b) => Convert.ToHexStringLower(SHA256.HashData(b));

    private const string Pages = """
        {"pages":[
          {"id":"home","title":"Home","widgets":[
            {"id":"html","type":"html","x":0,"y":0,"w":3,"h":2},{"id":"note","type":"note","x":3,"y":0,"w":3,"h":2},
            {"id":"stack","type":"stack","x":6,"y":0,"w":3,"h":3,"options":{"widgets":[{"type":"html","options":{"html":"a"}}]}}]},
          {"id":"off","title":"Off","enabled":false,"widgets":[{"id":"html","type":"html","x":0,"y":0,"w":3,"h":2}]}
        ]}
        """;

    private string Assets => Path.Combine(_dir, "widget-assets");

    private ConfigStore Config(string json = Pages)
    {
        var path = Path.Combine(_dir, "config.json");
        File.WriteAllText(path, json);
        return new ConfigStore(path);
    }

    [Fact]
    public void APictureIsStoredOnceUnderItsHashAndKeptForGood()
    {
        var (cfg, assets) = (Config(), new WidgetAssets(Assets));
        var (saved, error) = assets.Save("home", "html", Png);
        Assert.Null(error);
        Assert.Equal(new WidgetAssets.Asset(Hash(Png), Png.Length, $"/agent/api/widget-asset?page=home&widget=html&h={Hash(Png)}"), saved);
        Assert.Equal(saved, assets.Save("home", "html", Png).Saved);
        Assert.Equal([saved!], new WidgetAssets(Assets).List("home", "html")); // also after a restart

        var res = new DefaultHttpContext().Response;
        var file = Assert.IsType<FileContentHttpResult>(WidgetAssets.Serve(assets, cfg, res, "home", "html", saved!.Hash));
        Assert.Equal("image/png", file.ContentType);
        Assert.Equal(Png, file.FileContents.ToArray());
        Assert.Equal("private, max-age=31536000, immutable", res.Headers.CacheControl.ToString());
        Assert.Equal("nosniff", res.Headers.XContentTypeOptions.ToString());
    }

    [Fact]
    public void OnlyTheWidgetsOwnPicturesAreServed()
    {
        var (cfg, assets) = (Config(), new WidgetAssets(Assets));
        var hash = assets.Save("home", "html", Png).Saved!.Hash;
        Assert.NotNull(assets.Save("home", "note", Jpeg).Saved); // the store takes it; the note is no Custom HTML widget
        foreach (var (page, widget, h) in new (string?, string?, string?)[] {
            ("home", "stack", hash), ("off", "html", hash), ("home", "note", Hash(Jpeg)), ("home", "gone", hash), ("home", "html", Hash(Jpeg)),
            ("home", "html", hash.ToUpperInvariant()), ("home", "html", "../" + hash), ("..", "html", hash), (null, null, null) })
        {
            var res = new DefaultHttpContext().Response;
            Assert.IsType<NotFound>(WidgetAssets.Serve(assets, cfg, res, page, widget, h));
            Assert.Equal("no-store", res.Headers.CacheControl.ToString());
        }
    }

    [Fact]
    public void AFileChangedByHandIsNotServedUnderTheOldAddress()
    {
        var assets = new WidgetAssets(Assets);
        var hash = assets.Save("home", "html", Png).Saved!.Hash;
        File.WriteAllBytes(Directory.GetFiles(Assets, hash + ".png", SearchOption.AllDirectories).Single(), [.. Png, 1]);
        Assert.Null(assets.Read("home", "html", hash));
        Assert.NotNull(assets.Save("home", "html", Png).Saved);
        Assert.NotNull(assets.Read("home", "html", hash));
    }

    [Fact]
    public void WhatIsRefused()
    {
        var assets = new WidgetAssets(Assets);
        Assert.NotNull(assets.Save("home", "html", []).Error);
        Assert.NotNull(assets.Save("home", "html", "<svg/>"u8.ToArray()).Error);
        Assert.NotNull(assets.Save("home", "html", [.. Png, .. new byte[WidgetAssets.MaxBytes]]).Error);
        Assert.NotNull(assets.Save("home", "html", null).Error);
        Assert.NotNull(assets.Save("../x", "html", Png).Error);
        Assert.NotNull(assets.Save("home", "..", Png).Error);
        Assert.Empty(assets.List("home", "html"));
    }

    [Fact]
    public void AWidgetsPicturesHaveATotalLimit()
    {
        var assets = new WidgetAssets(Assets);
        byte[] Big(int i) { var b = new byte[WidgetAssets.MaxBytes]; Png.CopyTo(b, 0); BitConverter.TryWriteBytes(b.AsSpan(20), i); return b; }
        var count = (int)(WidgetAssets.MaxTotalBytes / WidgetAssets.MaxBytes);
        for (var i = 0; i < count; i++) Assert.Null(assets.Save("home", "html", Big(i)).Error);
        Assert.NotNull(assets.Save("home", "html", Jpeg).Error);
        Assert.Null(assets.Save("home", "html", Big(0)).Error); // one it already has
        Assert.Null(assets.Save("home", "stack", Jpeg).Error);  // each widget has its own
        Assert.Null(assets.Remove("home", "html", Hash(Big(0))));
        Assert.Null(assets.Save("home", "html", Jpeg).Error);
    }

    [Fact]
    public void AWidgetThatIsGoneLosesItsPictures()
    {
        var (cfg, assets) = (Config(), new WidgetAssets(Assets));
        foreach (var (page, widget) in new[] { ("home", "html"), ("home", "stack"), ("home", "note"), ("off", "html"), ("gone", "html") })
            Assert.Null(assets.Save(page, widget, Png).Error);
        assets.Cleanup(cfg.Get());
        Assert.Single(assets.List("home", "html"));
        Assert.Single(assets.List("home", "stack"));
        Assert.Single(assets.List("off", "html")); // a hidden page keeps them
        Assert.Empty(assets.List("home", "note"));
        Assert.False(Directory.Exists(Path.Combine(Assets, "gone")));
    }

    [Fact]
    public async Task UploadingNeedsASavedCustomHtmlWidgetAndStaysOnThisComputer()
    {
        var (cfg, assets) = (Config(), new WidgetAssets(Assets));
        foreach (var (page, widget) in new[] { ("home", "note"), ("home", "new"), ("new", "html") })
            Assert.Equal(404, Assert.IsAssignableFrom<IStatusCodeHttpResult>(await WidgetAssets.UploadAsync(assets, cfg, new MemoryStream(Png), page, widget)).StatusCode);
        Assert.Equal(400, Assert.IsAssignableFrom<IStatusCodeHttpResult>(await WidgetAssets.UploadAsync(assets, cfg, new MemoryStream([1]), "home", "html")).StatusCode);
        var ok = Assert.IsType<Ok<WidgetAssets.Asset>>(await WidgetAssets.UploadAsync(assets, cfg, new MemoryStream(Png), "home", "html"));
        Assert.Equal(Hash(Png), ok.Value!.Hash);

        Assert.True(Lan.AllowedOverLan(new PathString("/api/widget-asset")));
        Assert.True(BrowserPanel.AllowedForBrowser(new PathString("/api/widget-asset")));
        Assert.False(Lan.AllowedOverLan(new PathString("/api/settings/widget-assets")));
        Assert.False(BrowserPanel.AllowedForBrowser(new PathString("/api/settings/widget-assets")));
    }
}
