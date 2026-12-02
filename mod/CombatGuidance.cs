namespace Auditor;

// Pure formatting and precondition helpers; callers supply observed facts only.
internal static class CombatGuidance
{
    // Number by position in the formation, not by HP or by rank among duplicates.
    // Return labels in input order so action indices and combat references stay intact.
    internal static string[] TargetLabels((string Id, string Name, float? X)[] formation)
    {
        var indices = Enumerable.Range(0, formation.Length);
        var order = formation.All(f => f.X.HasValue) ? indices.OrderBy(i => formation[i].X).ToArray() : indices.ToArray();
        var labels = formation.Select(f => f.Name).ToArray();
        for (int slot = 0; slot < order.Length; slot++)
        {
            int i = order[slot];
            if (formation.Count(f => f.Id == formation[i].Id || f.Name == formation[i].Name) > 1)
                labels[i] += $" #{slot + 1}";
        }
        return labels;
    }

    internal static int PublicHitCount(string id, int repeat) => id switch
    {
        "DAGGER_SPRAY" or "TWIN_STRIKE" or "REFRACT" or "MAUL" or "THRASH" or "UPROAR" => 2,
        "CELESTIAL_MIGHT" or "CONFLAGRATION" or "EXTERMINATE" or "GUNK_UP" or "PECK" or "SEVEN_STARS"
            => Math.Max(1, repeat),
        // Conditional hits and random target sequences cannot guarantee extra hits on a particular foe.
        _ => 1
    };

    internal static bool Boundary(string effect) => effect is "hand-upgrade" or "exhaust-choice" or "uncertain-draw";

    // Option value, never damage/block/draw. Deck payoffs are possible future
    // support; only observed active powers count as already online.
    internal static (double fit, string? reason) Economy(string id, int summon, int souls,
        int ostyHp, bool ostySupport, bool hauntInDeck, int activeHaunt)
    {
        double fit = Math.Min(8, summon * (ostyHp <= 1 ? .8 : .4) * (ostySupport ? 1 : .5))
            + Math.Min(12, souls * (2 + (activeHaunt > 0 ? 1 : hauntInDeck ? .5 : 0)));
        return fit > 0 ? (fit, souls > 0
            ? "Shuffled Souls support later turns; no immediate draw or Haunt damage is assumed."
            : "Summon supports Osty on later turns; no immediate block or extra attack is assumed.")
            : (0, null);
    }

    // Bounded deck-fit estimates, not simulated future draws or guaranteed damage.
    internal static (double fit, string? reason) Setup(Card card, int amount, Card[] deck, Foe[] foes)
    {
        if (card.ForeignModel || amount <= 0) return (0, null);
        int shots = deck.Count(c => c.CombatHas("shots"));
        double cap = foes.Length > 0 && foes.All(f => f.DamageCap.HasValue) ? .65 : 1;
        return card.Id switch
        {
            "HONING" when shots > 0 => (Math.Min(16, amount / 10d * Math.Min(3, shots)) * cap,
                $"Honing boosts later Arrows by {amount}% before enemy damage caps."),
            "BRACE" when shots > 0 => (Math.Min(4, amount) * cap, "Spend remaining energy on Aim for the next Arrow."),
            "INFLAME" or "DEMON_FORM" when deck.Any(c => c.Attack) =>
                (Math.Min(12, amount * 1.5 * deck.Count(c => c.Attack)) * cap, "Strength improves later attacks; multi-hit attacks benefit on each hit."),
            "FOOTWORK" when deck.Any(c => c.CombatHas("guard")) =>
                (Math.Min(12, amount * 1.5 * deck.Count(c => c.CombatHas("guard"))), "Dexterity improves later block cards."),
            "NOXIOUS_FUMES" => (Math.Min(14, amount * 2 * foes.Length), "Poison starts on later turns and affects every surviving enemy."),
            _ => (0, null)
        };
    }

    internal static string Risk(TurnLine line, Foe[] foes, int hp, bool detailed)
    {
        if (line.RecheckSpawn) return "Recheck the Wrigglers’ intents after they spawn.";
        bool lethal = line.Incoming + line.HpCost >= hp;
        string text = lethal ? $"Danger: estimated lethal ({line.Incoming + line.HpCost} HP loss vs {hp} HP)." :
            line.Incoming > 0 ? $"Expect {line.Incoming} damage after block." :
            line.HeldStatus.Damage > 0 ? "Block covers expected damage." : "No attack damage expected this turn.";
        if (detailed && line.RawIntent + line.HeldStatus.Damage > 0)
            text += $" Intent {line.RawIntent}" + (line.RemovedIntent > 0 ? $" − {line.RemovedIntent} from kills" : "")
                + (line.WeakReduction > 0 ? $" − {line.WeakReduction} from Weak" : "")
                + (line.HeldStatus.Damage > 0 ? $" + {line.HeldStatus.Damage} turn-end status damage" : "") + $" − {line.ExpectedBlock} block.";
        if (line.HeldStatus.Hp > 0) text += $" Held Status costs {line.HeldStatus.Hp} HP through Block.";
        if (line.HpCost > line.HeldStatus.Hp) text += $" Plays cost {line.HpCost - line.HeldStatus.Hp} HP.";
        if (foes.Any(f => f.Illusion)) text += " Watch for a returning Illusion.";
        return text;
    }

    // Use stable per-instance references, not names or current hand indices.
    // Recompute every manual request; use this only to retire a displayed line,
    // never as the automatic once-per-turn delivery key.
    internal static string Revision(string turn, IEnumerable<string> handInstances,
        IEnumerable<string> targetInstances, int energy, int stars, int arrows, int block, int hp, bool picker)
        => System.Text.Json.JsonSerializer.Serialize(new
        {
            turn,
            hand = handInstances.ToArray(),
            targets = targetInstances.ToArray(),
            energy,
            stars,
            arrows,
            block,
            hp,
            picker
        });
}
