namespace Auditor;

internal static class StatusCardGuide
{
    internal sealed record Rule(string Trigger, int? Reward, string Cue, int? Amount);
    internal readonly record struct EndRisk(int Damage = 0, int Hp = 0);
    internal readonly record struct Observation(Card Card, bool CanPlay, int? LiveAmount = null);
    static readonly Func<string, Dictionary<string, Rule>> rules = CatalogProfile.ByBuild(build =>
    {
        using var reader = new StreamReader(CatalogProfile.Open($"{build}/status-cards.tsv"));
        return reader.ReadToEnd().Split('\n', StringSplitOptions.RemoveEmptyEntries).Skip(1)
            .Select(line => line.TrimEnd('\r').Split('\t')).ToDictionary(a => a[0],
                a => new Rule(a[2], a[3] == "-" ? null : int.Parse(a[3]), a[4], a[5] == "-" ? null : int.Parse(a[5])));
    });
    internal static Rule? Lookup(Card c)
    {
        if (!c.IsStatus || c.ForeignModel || Catalog.Profile is not { } profile || (!profile.Exact && profile.Rules == "1140")
            || !rules(profile.Build).TryGetValue(c.Id, out var rule)) return null;
        return Catalog.Profile.Exact ? rule : rule with { Cue = PatchCue(rule.Cue) };
    }

    static string PatchCue(string text) => Catalog.Profile.Exact ? text : text + " This rule may differ on this patch.";

    internal static Observation Observe(Card card, bool canPlay, Func<string, int?> readAmount)
    {
        // Variable names follow the native turn-end hooks documented in the status audit.
        string? key = Lookup(card)?.Trigger switch
        {
            "end-damage" => "Damage",
            "end-hp" => "HpLoss",
            _ => null
        };
        return new(card, canPlay, key == null ? null : readAmount(key));
    }

    internal static EndRisk? EndOfTurn(Rule rule, int? liveAmount)
    {
        int? amount = liveAmount ?? rule.Amount;
        return rule.Trigger switch
        {
            "end-damage" => amount is >= 0 ? new EndRisk(Damage: amount.Value) : null,
            "end-hp" => amount is >= 0 ? new EndRisk(Hp: amount.Value) : null,
            "mock" => null,
            _ => new EndRisk()
        };
    }

    internal static string? Choices(Card[] offered)
    {
        int min = Catalog.Profile.Rules == "1111" ? 2 : 3;
        if (offered.Length < min || offered.Length > 5 || offered.Select(c => c.Id).Distinct().Count() != offered.Length) return null;
        var effects = new List<string>();
        foreach (var card in offered)
        {
            if (Lookup(card) is not { Trigger: "chosen" } rule) return null;
            effects.Add($"{card.Name}: {rule.Cue}");
        }
        return string.Join("\n", effects);
    }

    // Only held cards contribute. Draw penalties and possible future additions do not.
    internal static (string? Cue, bool UncertainRisk, EndRisk Risk) Hand(IEnumerable<Observation> observed, int disintegration,
        IEnumerable<Card>? support = null)
    {
        string? best = null;
        int priority = -1, damage = disintegration, hp = 0;
        var unknown = new HashSet<string>();
        bool damagingCard = false;
        foreach (var (card, canPlay, liveAmount) in observed)
        {
            if (!card.IsStatus) continue;
            var rule = Lookup(card);
            if (card.Id == "WITHER" && rule != null && liveAmount == null)
            {
                unknown.Add(rule.Amount is int baseAmount
                    ? $"{card.Name} (live damage unavailable, base {baseAmount})" : $"{card.Name} (live damage unavailable)");
                continue;
            }
            if (rule == null || EndOfTurn(rule, liveAmount) is not { } end) { unknown.Add(card.Name); continue; }
            if (rule.Trigger == "chosen") continue;
            damage += end.Damage;
            hp += end.Hp;
            damagingCard |= end.Damage + end.Hp > 0;
            int rank = rule.Trigger switch { "end-hp" => 5, "end-damage" => 4, "draw" => 3, "play" => 2, _ => 1 };
            if (rank <= priority) continue;
            priority = rank;
            string amount = end.Hp > 0 ? $" +{end.Hp} HP loss through Block if held at turn end."
                : end.Damage > 0 ? $" +{end.Damage} damage if held at turn end." : "";
            best = $"{card.Name}: {(canPlay ? "playable now" : "not playable now")}.{amount} {rule.Cue}";
        }
        if (disintegration > 0)
            best = $"Disintegration deals {disintegration} blockable damage at turn end." + (best == null ? "" : " " + best);
        if (damagingCard && support?.FirstOrDefault(c => !c.ForeignModel && c.Id is ("COMPACT" or "FLAK_CANNON" or "ITERATION")) is { } payoff)
            best += payoff.Id == "ITERATION" ? $" {payoff.Name} rewards drawing a Status." : $" {payoff.Name} can clear held Status cards.";
        if (unknown.Count > 0)
            best = $"Unassessed Status in hand: {string.Join(", ", unknown)}." + (best == null ? "" : " " + best);
        return (best, unknown.Count > 0, new(damage, hp));
    }

    internal static string? GeneratorCue(Card c, Deck deck) => GeneratorCue(c, deck.Cards);
    internal static string? GeneratorCue(Card c, Card[] cards)
    {
        if (c.ForeignModel || Catalog.Profile is not { } profile || (!profile.Exact && profile.Rules == "1140")) return null;
        string? effect = c.Id switch
        {
            "JEST" => "Jest adds one retained Sadness after blocking.",
            "MOURNING_BLOW" => "Mourning Blow becomes Sadness and normally returns to hand.",
            "SORROWFUL_STRIKE" => Catalog.Profile.Rules == "1140"
                ? "Sorrowful Strike adds one retained Sadness after attacking."
                : "Sorrowful Strike adds two retained Sadness after attacking.",
            _ => null
        };
        if (effect == null) return null;
        var payoff = cards.FirstOrDefault(x => !x.ForeignModel && x.Id is ("PUNCH_OF_JOY" or "ECSTASY" or "GROWTH" or "COMPACT" or "FLAK_CANNON" or "OPTIMISM"));
        if (payoff != null) return PatchCue(effect + (payoff.Id is "PUNCH_OF_JOY" or "ECSTASY"
            ? $" {payoff.Name} can turn it into Joy." : $" {payoff.Name} can clear it."));
        if (cards.FirstOrDefault(x => !x.ForeignModel && x.Id == "ALL_IS_WELL") is { } block)
            return PatchCue(effect + $" With {block.Name} active, creation grants Block.");
        if (cards.FirstOrDefault(x => !x.ForeignModel && x.Id == "ANGUISH") is { } hit)
            return PatchCue(effect + $" {hit.Name} benefits from Sadness created this combat.");
        return PatchCue(effect + " Without a way to clear it, Sadness crowds later hands.");
    }
}
