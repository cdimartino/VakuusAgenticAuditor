# Mechanics review · Steam build 26909018

## Static assembly review

The installed macOS arm64 managed `sts2.dll` SHA-256 is
`ae309f852fb69204a59c04b7b5af63acc839829c65c1349777621ce616e65310`.
Review used ILSpy 9.1.0.7988 to inspect concrete model constructors, canonical dynamic
variables, upgrade methods and relevant play hooks. Mega Crit's
[v0.114.0 patch notes](https://store.steampowered.com/news/app/2868840/view/680768104678031363?l=english)
supply the previous numbers when they publish them. The two NuGet reference
assemblies establish API and type membership only: their method bodies are
stubs. The previous installed executable was unavailable for a complete
body-to-body diff. Numbers below are base/upgraded when shown with a slash.
This is static evidence, with no live run.

### Added, removed and changed localization

| Card | Verified build 26909018 |
|---|---|
| Arrow Stab | Costs 2. Deals 13/15 damage, then gains 6/8 Aim. |
| Encore | Costs 0. Gains 1 energy, draws 2/3, then limits the player to one more play this turn. |
| Ensemble | Costs 3. Makes 4/5 plays by other players cost zero. The patch notes describe a wording change and a multiplayer replay-count fix. |
| Florescence | Costs 1. Transforms one selected hand card into The Shot at the same upgrade level. |
| Growth | Costs 1. Gains 8/11 Block, then transforms one random held Sadness into a copy of itself. |
| Harmonic Shield | Costs 1. Gains 4/6 Block plus 4/6 per melody already produced this turn. |
| Honing | Costs 3/2. Applies a 100% Arrow damage increase. |
| Ki Verse | Costs 1. Repeats the next 1/2 Wah or Cho plays this turn. Ki alone no longer qualifies. |
| Mythic Form | Costs 3. Generates a random tarot at turn start; its upgrade removes Ethereal. |
| My Shinies | Costs 1. Deals 2/3 per hit, with one base hit and an extra hit per 25 gold. |
| Nail | Costs 2. On an impaled target, deals 20/25 damage before applying 2/3 each of Weak and Vulnerable. Preserve the Impale requirement. |
| Optimism | New rare Skill at cost 1. Exhausts held Sadness and draws one card for each removed. Its upgrade removes its own Exhaust. |
| Punch of Joy | Costs 2. Deals 14/16 damage before transforming up to 1/2 random held Sadness into Joy. |
| Quietus | Costs 1. Applies a 2×/3× multiplier to the next Shot. The Shot no longer loses its Arrow. |
| Rapid Shot | Absent from the target pack and concrete target types. Present in the old reference types. |
| Recall | Costs 0 and Retains. Dislodges all of the player's arrows on its target. Exhausts unless upgraded. Its previous discard-pile card selection is gone. |
| The Hierophant | Costs 0 and Exhausts. Generates 3/4 distinct random Colorless cards with no cost reduction. The existing card-creation boundary still applies. |
| The Shot | Costs 0. Shoots for 20/25 damage, then Exhausts. |
| The Sun | Costs 0. Draws 2/3, gains 2/3 energy, and inserts two Soot into the draw pile. |
| Trick Shot | Costs 1. Shoots for 12/14 and draws 2/3 on a successful shot. |
| Tune | Costs 1. Upon gaining a Ki Melody, upgrades 1/2 random cards in hand. |
| Twin Shot | New common Attack at cost 1. Shoots one Arrow with two 7/10 hits. Retain the multi-hit tag even though the generator does not infer it from the Shot template. |
| Vitriol | Costs 0. Applies 2/3 Weak, then creates two Sadness in hand. Reads its native Cards value. |
| Wah Cho Ki | Costs 2. Deals 8/10 damage, gains 8/10 Block and draws 1/2. |
| Wah Ki | Costs 1. Deals two 3/4 hits, then offers a discard-pile card for the top of the draw pile. |
| Wah Symphony | Costs 2. Deals 6 damage to all enemies plus 4/6 per qualifying Cho or Ki card. Wah no longer qualifies. |

### Balance changes beyond the localization diff

| Card | Verified build 26909018 |
|---|---|
| All Is Well | 4/6 Block per Sadness generated for combat. |
| Archery | Rare Power granting 6/8 Aim on its scheduled trigger. |
| Bounce | 8/11 Stretch. |
| Cho Barbs | 8/10 Block and 2/3 stacks for its Thorns effect. |
| Cho Chorus | 14/18 Block. The patch also fixes the autoplayed Wah Blast double hit. |
| Cho Firm | 5/7 Block. |
| Cho Ready | 7/9 Block and 3/4 Aim. |
| Death | 66/81 Doom. |
| Explosive Arrows | Uncommon and 8/11 damage on its trigger. |
| Heavy Shot | Uncommon. 16/17 damage and 3×/4× Aim contribution. |
| Jest | 15/19 Block and one generated Sadness. |
| Ki Rest | 4/5 energy. |
| Lullaby | Costs 1. 12/16 Block on its trigger. No Innate from upgrading. |
| Melodic Shot | Costs 1 at both upgrade levels and deals 12/14 damage before its melody-based hit count. |
| Motif | Rare, costs 2/1. |
| Quiver | Uncommon; one Arrow stack and Innate on upgrade. |
| Repeat Shot | 13/16 damage. |
| Self Deprecate | 1/2 Joy and one Sadness. |
| Serrated Arrows | 50%/75% bonus damage against impaled enemies. |
| Show Off | Costs 0. |
| Simpleton | Costs 2 and autoplay effect scales to 1/2 cards. |
| Song Path | 4/6 Block on its trigger. |
| Sorrowful Strike | 13/17 damage and one generated Sadness. |
| Temperance | 20/25 Block. |
| The Emperor | 3/4 energy. |
| The Hermit | Draw 3/4. |
| The Tower | 1/2 damage per floor reached. |
| Uproot | Costs 0. |
| Violent Chord | 7/9 damage on its trigger. |
| Wah Hammer | 9/11 damage. |

### Additional reconciliation

- Pillage still costs 1, deals 6/9 damage, then draws until it reaches a non-Attack, the hand limit or an exhausted pool. Keep its curated draw role and uncertain-draw boundary.
- The target pack has no `INK_BOTTLE` relic keys at all. Neither the old compile reference nor the exact target assembly contains an `InkBottle` model. This establishes removal of the old localized identifier from the target catalog, with no evidence of removal of an active native effect. The old relic-fit value was blank.
- Hard to Kill caps HP loss per hit in the target assembly. It runs after Block and does not consume the stack amount. Apply the new cap order only for this rules revision.
- Locked In still chooses a native Shoot-tag card from draw and moves it to hand. Mourning Blow still deals 10/15 damage and transforms to Sadness on the last play in a series, returning to hand when the normal destination was discard.
- Twine still grants 4 Block for each arrow its owner dislodges. Recall remains a valid synergy after its rework. Bizarre Lamp still generates one Joy and one Sadness on the first draw; Growth can use that Sadness in the new build, and Optimism can exhaust it.
