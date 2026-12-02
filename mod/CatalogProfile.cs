using System.Collections.Concurrent;
using System.Text.Json;

namespace Auditor;

internal sealed record CatalogProfile(string Build, string Version, string Commit, int AssemblyHash, string Rules)
{
    internal bool Exact { get; init; } = true;
    internal static Stream Open(string path) => typeof(CatalogProfile).Assembly
        .GetManifestResourceStream("auditor/catalogs/" + path) ?? throw new InvalidDataException($"Missing catalog: {path}");

    internal bool ReviewedAdapters => Exact && HasReviewedAdapters(Build);
    internal static bool HasReviewedAdapters(string? exactBuild) => exactBuild is "26660232" or "26909018";

    // The room and reward adapters have only been reviewed on the first beta.
    internal static bool HasReviewedBlitz(string? exactBuild) => exactBuild == "26660232";

    internal static Func<string, T> ByBuild<T>(Func<string, T> load) where T : notnull
    {
        var tables = new ConcurrentDictionary<string, T>();
        return build => tables.GetOrAdd(build, load);
    }

    internal static CatalogProfile? Find(string? version, string? commit, int? hash, bool allowClosest = false)
    {
        using var file = Open("index.json");
        var profiles = JsonSerializer.Deserialize<CatalogProfile[]>(file, new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;
        return Select(profiles, version, commit, hash, allowClosest);
    }

    internal static CatalogProfile? Select(IEnumerable<CatalogProfile> profiles, string? version, string? commit, int? hash, bool allowClosest)
    {
        var compatible = profiles.Where(p => p.Rules is "1111" or "1131" or "1140").ToArray();
        var exact = compatible.SingleOrDefault(p => p.Version == version && p.Commit == commit && p.AssemblyHash == hash);
        if (exact != null || !allowClosest || !System.Version.TryParse(version?.TrimStart('v'), out var game)) return exact;
        // Compare numeric release components, not lexical strings or Steam build IDs.
        return compatible.Select(p => (profile: p, v: System.Version.TryParse(p.Version.TrimStart('v'), out var n) ? n : null))
            .Where(x => x.v?.Major == game.Major)
            .OrderBy(x => Math.Abs(x.v!.Minor - game.Minor))
            .ThenBy(x => Math.Abs((long)x.v!.Build - game.Build))
            .ThenBy(x => Math.Abs((long)x.v!.Revision - game.Revision))
            .ThenBy(x => x.v).ThenByDescending(x => long.Parse(x.profile.Build))
            .Select(x => x.profile with { Exact = false }).FirstOrDefault();
    }
}
