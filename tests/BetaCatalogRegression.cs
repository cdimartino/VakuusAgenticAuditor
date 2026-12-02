using Auditor;

internal static class BetaCatalogRegression
{
    internal static void Run(Action<bool, string> check)
    {
        var previous = Catalog.Profile;
        var beta = CatalogProfile.Find("v0.114.0", "a7b9a9c0", 539816144, true);
        var approximate = CatalogProfile.Find("v0.114.1", null, null, true);
        check(beta is { Build: "26909018", Exact: true, Rules: "1140" }, "exact beta selects the new rules");
        check(CatalogProfile.Find("v0.114.0", "wrong", 539816144) == null
            && CatalogProfile.Find("v0.114.0", "a7b9a9c0", 0) == null, "same-version mismatches stay inactive");
        check(approximate is { Build: "26909018", Exact: false, ReviewedAdapters: false },
            "nearest fallback is approximate and does not inherit exact adapters");

        Card Read(string id) => Catalog.Get(id, id, 1, false, false);
        var rapid = Read("RAPID_SHOT");
        var status = Read("SADNESS") with { IsStatus = true };
        check(rapid.CombatHas("shots") && StatusCardGuide.Lookup(status) != null && RelicGuide.Get("INK_BOTTLE") != null,
            "previous beta keeps Rapid Shot, Status guidance and Ink Bottle evidence");

        var legacyFallback = CatalogProfile.Find("v0.111.1", null, null, true);
        check(legacyFallback is { Build: "26660232", Exact: false }, "legacy fallback selects the 26660232 catalog");
        Catalog.Profile = legacyFallback!;
        var poison = Read("DEADLY_POISON");
        var deck = new Deck([poison], 40, 70, 1, false, []);
        check(RelicGuide.ForRelic("SNECKO_SKULL", "Snecko Skull", deck) != null
            && RelicGuide.ForCard(poison, ["SNECKO_SKULL"]).Any(),
            "the 26660232 fallback keeps relic and card pairing advice");

        Catalog.Profile = beta!;
        check(Catalog.Profile.ReviewedAdapters && !BlitzMode.Active(Catalog.Profile.Build, "Blitz", "Singleplayer", 1),
            "the exact beta uses reviewed adapters and leaves Blitz room advice gated");
        var infection = Read("INFECTION") with { IsStatus = true };
        check(StatusCardGuide.Hand([new(infection, false)], 0).UncertainRisk
            && StatusCardGuide.Hand([new(infection, false, 5)], 0) is { UncertainRisk: false, Risk.Damage: 5 },
            "new beta observes the held Status amount without borrowing an older default");
        var twin = Read("TWIN_SHOT");
        check(twin.CombatHas("shots") && twin.CombatHas("multiple hits") && !Read("RAPID_SHOT").Known,
            "new beta replaces Rapid Shot with a two-hit Shoot profile");
        check(StatusCardGuide.Lookup(status) != null && RelicGuide.Get("TWINE") != null
            && RelicGuide.Get("INK_BOTTLE") == null && !Catalog.RelicFit.ContainsKey("INK_BOTTLE"),
            "new beta keeps exact guides and drops the unlisted Ink Bottle");
        check(Read("GROWTH").CombatHas("guard") && !Read("GROWTH").Has("stretch")
            && !Read("FLORESCENCE").CombatHas("exhaust") && !Read("WAH_KI").Has("draw"),
            "changed Fool cards shed stale combat and deck roles");
        check(Catalog.Effect("NAIL") == "requires-impale" && Read("NAIL").CombatHas("weak")
            && Catalog.Effect("PILLAGE") == "uncertain-draw" && Read("PILLAGE").CombatHas("draw")
            && Catalog.Effect("THE_HIEROPHANT") == "create-cards" && Catalog.Effect("VITRIOL") == "sadness-cards"
            && Catalog.Effect("PUNCH_OF_JOY") == "convert-sadness"
            && Catalog.Effect("TRICK_SHOT") == "draw-cards", "reviewed action rows use the right build");
        var optimism = Read("OPTIMISM");
        CardPlayEffects.Result ResolveOptimism(int sadness, int drawable) =>
            CardPlayEffects.Resolve(Catalog.Effect(optimism.Id), _ => 0, drawable, 0, 1, 0, sadness: sadness);
        check(optimism.Needs.Contains("sadness") && !optimism.CombatHas("draw")
            && !ResolveOptimism(0, 4).Boundary && ResolveOptimism(2, 4) is { DrawBoundary: true, Fit: 2 }
            && ResolveOptimism(2, 0) is { Boundary: true, DrawBoundary: false },
            "Optimism values observed Sadness and respects blocked draw");
        CardPlayEffects.Result ResolveChoice(string id, int sadness) =>
            CardPlayEffects.Resolve(Catalog.Effect(id), _ => 0, 0, 0, 1, 0, sadness: sadness);
        check(ResolveChoice("FLORESCENCE", 0).Boundary && ResolveChoice("WAH_KI", 0).Boundary
            && !ResolveChoice("GROWTH", 0).Boundary && ResolveChoice("GROWTH", 1).Boundary,
            "forecast stops for a card choice or a transform with held Sadness");
        AncientGiftCatalogRegression.Run(check);

        Catalog.Profile = approximate!;
        check(StatusCardGuide.Lookup(status) == null && RelicGuide.Get("TWINE") == null
            && !AncientGiftCatalog.HasPool("DARV"), "the 26909018 fallback does not inherit exact table guides");
        Catalog.Profile = previous;
        check(Read("RAPID_SHOT").CombatHas("shots") && Catalog.Effect("VITRIOL") == "sadness-one",
            "switching catalog restores previous tables");

        var foe = new Foe("Shell", 26, 10, DamageCap: 4, Block: 6);
        var attacks = new Play("Twin Shot", 1, 0, 1, 0, [7], Hits: 2);
        TurnLine Plan(Foe target) => TurnCoach.Plan([attacks], [target], 1, 0, 1, 0, 50);
        check(Plan(foe).Remaining![0] == 18 && Plan(foe).RemainingBlock![0] == 0
            && Plan(foe with { CapAfterBlock = true }).Remaining![0] == 15,
            "Hard to Kill applies the per-hit cap after Block only on new rules");
        check(TurnCoach.Plan([attacks], [foe], 1, 0, 0, 0, 50).Steps.Count == 0,
            "Twin Shot needs one available Arrow for both hits");
        var punch = new Play("Punch of Joy+", 2, 0, 0, 0, [16], Converts: 2);
        check(TurnCoach.Plan([punch], [new("Enemy", 30, 0)], 2, 0, 0, 0, 50, sadness: 2) is { Joy: 2, Recheck: true }
            && TurnCoach.Plan([punch], [new("Enemy", 30, 0)], 2, 0, 0, 0, 50, sadness: 1).Joy == 1,
            "upgraded Punch of Joy converts up to two actual Sadness and stops");
    }
}
