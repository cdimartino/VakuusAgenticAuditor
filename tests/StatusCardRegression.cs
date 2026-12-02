using Auditor;

internal static class StatusCardRegression
{
    internal static void Run(Action<bool, string> check)
    {
        Card C(string id) => Catalog.Get(id, id, 1, false, false);
        Card S(string id) => C(id) with { IsStatus = true };
        var deck = new Deck([], 4, 80, 1, false, []);
        var end = StatusCardGuide.Hand([new(S("DAZED"), false), new(S("BECKON"), true)], 0);
        check(!end.UncertainRisk && end.Risk == new StatusCardGuide.EndRisk(Hp: 6) && end.Cue!.Contains("through Block") && end.Cue.Contains("playable now"), "Beckon in hand adds six HP loss through Block");
        var drawn = StatusCardGuide.Hand([new(S("VOID"), false)], 0);
        check(!drawn.UncertainRisk && drawn.Cue!.Contains("Drawing") && drawn.Cue.Contains("not playable"), "Void's draw trigger does not spend energy again");
        check(StatusCardGuide.Hand([new(S("DISINTEGRATION"), false)], 0) == (null, false, default)
            && StatusCardGuide.Hand([], 6).Risk.Damage == 6, "chosen card is not ongoing damage; active power is");
        var infection = S("INFECTION") with { Name = "Infection" };
        var infected = StatusCardGuide.Hand([new(infection, false)], 0, [C("COMPACT")]);
        check(infected is { UncertainRisk: false, Risk.Damage: 3, Cue: var infectionCue }
            && infectionCue!.Contains("+3 damage") && infectionCue.Contains("COMPACT"),
            "one held Infection is quantitative and names an available status payoff");
        check(StatusCardGuide.Hand([new(infection, false), new(infection, false), new(S("BURN"), false)], 0).Risk.Damage == 8,
            "duplicate status instances each contribute");
        var wither = S("WITHER");
        var upgraded = StatusCardGuide.Observe(wither, false, key => key == "Damage" ? 9 : null);
        check(StatusCardGuide.Hand([upgraded], 0) is { Risk.Damage: 9, Cue: var upgradedCue }
            && upgradedCue!.Contains("+9 damage"), "live Wither damage key supersedes the base value and is shown");
        var missing = StatusCardGuide.Hand([StatusCardGuide.Observe(wither, false, _ => null)], 0);
        check(missing.UncertainRisk && missing.Cue!.Contains("live damage unavailable, base 3"),
            "missing Wither value names the base and suspends the forecast");
        var beckon = StatusCardGuide.Observe(S("BECKON"), true, key => key == "HpLoss" ? 7 : null);
        check(StatusCardGuide.Hand([beckon], 0).Risk.Hp == 7, "live Beckon reads HpLoss independently of blockable damage");
        check(StatusCardGuide.Hand([new(S("WITHER"), false, -1)], 0).UncertainRisk, "invalid end damage cannot be quantified");
        var choices = new[] { "AMNESIA", "DISINTEGRATION", "MIND_ROT", "SLOTH", "WASTE_AWAY" }.Select(S).ToArray();
        foreach (int size in new[] { 3, 4, 5 })
            check(StatusCardGuide.Choices(choices[..size])?.Split('\n').Length == size
                && choices.All(c => double.IsNaN(Coach.Assess(c, deck).Score)), "Demon choices describe each observed penalty without a reward winner");
        check(StatusCardGuide.Choices([choices[0], choices[1], S("BURN")]) == null
            && StatusCardGuide.Choices([choices[0], choices[1], choices[2] with { ForeignModel = true }]) == null
            && StatusCardGuide.Choices([choices[0], choices[1], C("SLOTH")]) == null, "mixed, untyped or foreign options never inherit Demon choice advice");
        check(StatusCardGuide.Hand([new(S("MOD_STATUS"), false)], 0) is { UncertainRisk: true, Cue: var unknown }
            && unknown?.Contains("MOD_STATUS") == true
            && StatusCardGuide.Lookup(S("BECKON") with { ForeignModel = true }) == null, "unknown and foreign statuses cannot borrow native forecasts");
        check(Coach.Assess(S("BURN"), deck).Score < 0 && double.IsNaN(Coach.Assess(C("BURN"), deck).Score)
            && double.IsNaN(Coach.Assess(S("MIND_ROT"), deck).Score) && !S("MIND_ROT").Has("draw"), "typed liability; encounter choices are not draw rewards");
        check(StatusCardGuide.Lookup(S("MOCK_STATUS_CARD"))?.Reward == null
            && StatusCardGuide.Lookup(C("JOY")) == null, "mock abstains; Joy is not a status");
        var supported = deck with { Cards = [C("PUNCH_OF_JOY")] };
        check(StatusCardGuide.GeneratorCue(C("MOURNING_BLOW"), new[] { C("ALL_IS_WELL") })!.Contains("creation grants Block"),
            "successful combat transformation invokes the generated-card hook");
        foreach (var id in new[] { "JEST", "MOURNING_BLOW", "SORROWFUL_STRIKE" })
        {
            var card = C(id);
            check(Coach.Assess(card, supported).Reason.Contains("into Joy") && Coach.Assess(card, deck).Reason.Contains("crowds")
                && !StatusCardGuide.Hand([new(card, true)], 0).UncertainRisk, $"{id}: retained hand cost or converter, never current HP damage");
        }
        var exact = Catalog.Profile;
        try
        {
            Catalog.Profile = exact with { Build = "other", Exact = false };
            check(StatusCardGuide.Lookup(infection)?.Cue.Contains("may differ on this patch") == true
                && StatusCardGuide.Hand([new(infection, false)], 0).Risk.Damage == 3
                && StatusCardGuide.GeneratorCue(C("JEST"), deck)?.Contains("may differ on this patch") == true,
                "approximate profiles with the rules revision keep status and generator cues with a caveat");
        }
        finally { Catalog.Profile = exact; }
    }
}
