using System.Text.Json;
using UsageBar.Core.Models;

namespace UsageBar.Infrastructure.Cache;

public sealed class CacheService : ICacheService
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true
    };

    private readonly string _cachePath;
    private Dictionary<string, UsageSnapshot> _items = [];

    public CacheService(string? rootDirectory = null)
    {
        var baseDirectory = rootDirectory
            ?? Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "UsageBar");
        Directory.CreateDirectory(baseDirectory);
        _cachePath = Path.Combine(baseDirectory, "cache.json");
    }

    public IReadOnlyDictionary<string, UsageSnapshot> Items => _items;

    public async Task LoadAsync(CancellationToken cancellationToken = default)
    {
        if (!File.Exists(_cachePath))
        {
            _items = [];
            return;
        }

        await using var stream = File.OpenRead(_cachePath);
        var cache = await JsonSerializer.DeserializeAsync<SnapshotCache>(stream, JsonOptions, cancellationToken);
        _items = cache?.Items ?? [];
    }

    public async Task SaveAsync(IEnumerable<UsageSnapshot> snapshots, CancellationToken cancellationToken = default)
    {
        var cache = new SnapshotCache
        {
            UpdatedAt = DateTimeOffset.Now,
            Items = snapshots.ToDictionary(snapshot => snapshot.ProviderId, StringComparer.OrdinalIgnoreCase)
        };

        await using var stream = File.Create(_cachePath);
        await JsonSerializer.SerializeAsync(stream, cache, JsonOptions, cancellationToken);
        _items = cache.Items;
    }
}
