# Changelog

## v0.1.36

- Found a bug, or a suggestion that looks wrong? Please report it at https://github.com/cdimartino/VakuusAgenticAuditor/issues/new and include a screenshot of the hand or choices, your game version, and the Vakuu version shown in the main menu. Player reports led directly to the Self-Help Book and Status fixes below.
- Vakuu now coaches on the regular public branch of Slay the Spire 2 (v0.111.1, Steam build 26655341), with no beta opt-in. The main menu shows the active catalog. Blitz and Wuppy exist only on the beta, and Ancient gift, Wellspring and transform comparisons are not yet ranked on public.
- The public-beta v0.114.0 release (Steam build 26909018) is supported too, including Twin Shot, Optimism, the changed Sadness effects and the new order of Block and Hard to Kill.
- Combat advice counts held Infection, Burn, Wither, Toxic and Beckon in its turn-end estimate, shows the extra damage in detailed advice, and can spend spare energy to clear a playable Status.
- Self-Help Book compares eligible cards for each option. When Vakuu recognizes an event it cannot rank, it shows the visible choices and their effects instead of calling the event unsupported.
- On public, combat forecasts use the audited hit counts for multi-hit attacks such as Refract and Peck.

## v0.1.35

- Vakuu recognizes Slay the Spire 2 public v0.111.1 (Steam build `26655341`) and shows its catalog in the main menu. The public build has no Fool, Blitz or Wuppy content. Specialized Ancient gift, Wellspring and transform-picker comparisons are deferred on public.
- Public combat advice uses the audited hit counts for attacks such as Refract and Peck. The closest-catalog setting can now select the public catalog.

## v0.1.34

- Vakuu recognizes the exact public-beta v0.114.0 release (Steam build `26909018`). The main menu shows the selected catalog.
- Coaching accounts for Twin Shot, Optimism, changed Sadness effects, and the new order of Block and Hard to Kill. The audited v0.113.1 catalog remains available.

## v0.1.33

- Combat advice includes held Infection, Burn, Wither, Toxic and Beckon in its turn-end estimate. Detailed advice shows the extra damage, and the plan can spend spare energy to clear a playable Status.
- Self-Help Book compares eligible cards for each live option, including with closest-catalog matching. When Vakuu recognizes an event but cannot rank it, the advice shows the visible choices and their effects.
- Status advice using a closest catalog says when its rules may differ on your patch.

## v0.1.32

- Blitz merchants compare only visible, enabled shop slots. Upgrade services use actual deck targets; future upgraded card rewards do not require a target in your deck.

## v0.1.31

- Blitz uses merchant picks, not gold. Compare the visible perks and remaining picks, and evaluate multi-card draft choices together. Run reviews list the perks taken and passed.
- Campfires weigh the path to the next camp or boss alongside the actual healing available. Loss reviews show the route taken and the HP you had before the next camp.
- The exact-build Status card guide separates hand clutter, playable cleanup, on-draw penalties and end-turn effects. Fool drafts explain the tradeoff of creating Sadness.
- Same-type combat targets are labeled by left-to-right position (for example, Cultist #1 and Cultist #3), including potion advice.

## v0.1.30

- Loss reviews now lead with decisions to revisit across acts. See costly event choices, fights and potion use, low-health upgrades, the final rest before the loss, and repeated reward picks even when turn recording is off.

## v0.1.29

- Press F7 on the map to show or hide the dashed route, including in Curse Mode. The toggle remembers your choice; change the key in Auditor settings.

## v0.1.28

- The run-review button now sits in the results summary rather than covering the map, deck and settings controls. It no longer takes focus when the results screen opens.
- Wuppy advice distinguishes a single intercepted attack from later hits that may reach you. Compare the rescue choices, see how much HP Restore returns at camp, and find Wuppy’s final HP in the run review.

## v0.1.27

- The local playtest runner also supports UTC timestamps on Python 3.10.
- Combat advice now distinguishes attacks from direct HP loss, counts summoning Osty and generating Souls as setup, and considers Flatten’s discount after an Osty attack. Generated Souls do not count as cards already drawn or played.
- More card hints use actual hand space, drawable cards, available discard cards, and the orb queue. Vakuu stops for a fresh decision after a hand-changing effect rather than guessing the next card.
- Wellspring compares the random potion against a permanent removal and five combats with Guilty. The comparison uses your potion slots, Sozu and actual removal targets.
- Undeath, Transfigure and Oblivion now explain their deck tradeoffs. Reward hints retain useful deck-fit information when only some choices can be compared. Shops show affordable alternatives alongside saving your gold.

## v0.1.25

- Combat advice now weighs future benefits from Honing, Brace, Inflame, Demon Form, Footwork and Noxious Fumes against spending energy now. Draw-first advice can point out a known buff still affordable after the draw; forecasts do not count that buff as damage already dealt.

- Self-Help Book now compares Sharp, Nimble and Swift against cards that can actually take each enchantment. See the benefit and a target for each available choice, including multi-hit attacks and the interaction between Swift and Fiddle.

## v0.1.24

- Recognize all 324 relic catalog IDs. Name relevant cards when relics help or conflict with them in rewards, shops, treasure and detailed combat hints. Darv’s Lost Lute comparison now names an actual Melody source if your deck has one.

- Recognize all 102 known relic gifts across all eight gift-giving Ancients, including mixed rolls, plus Neow’s five modifier openings and Blitz. Show short gift-specific tradeoffs; uncertain outcomes do not get guaranteed scores. The Architect’s dialogue is not a gift choice.

## v0.1.23

- Combat advice waits for the opening hand to settle. Card-holder animations no longer dismiss an unchanged recommendation or restart its display timer.
- Ancient gift advice uses the eligible deck and the actual card offered by Dusty Tome. Random transforms are described as a tradeoff. When effects cannot be compared, Vakuu says so once instead of repeating the buttons.
- The build-specific card and encounter audits distinguish recognized options from effects Vakuu can actually evaluate. Unsupported cards do not receive a confident ranking.

## v0.1.22

- Combat bubbles lead with the card sequence, followed by the estimated result. Higher-contrast lettering and wider bubbles reduce narrow columns of text. Removed the generic zero-damage disclaimer.
- Combat forecasts apply Exoskeleton’s observed Hard to Kill cap per hit. On the audited beta, enemy guidance distinguishes fixed follow-ups from conditional, random and unknown moves.
- At the first map opportunity, Vakuu compares paths through the whole visible act, taking current health, gold, potion supply and combat readiness into account. Enable **Route overlay** for an animated dashed trace. Unknown rooms are not guaranteed rewards.
- Event advice compares enabled choices using their displayed effects and the current deck. It reports unresolved clauses rather than treating an unknown cost as free. Actual curses are valued separately from the optional Curse Mode.

## v0.1.21

- Settings now responds to a delivered shortcut press instead of waiting for a frame to sample the held key. **Settings → General → Vakuu’s Agentic Auditor…** remains available without a keyboard shortcut.
- Auditor settings now appears inside the game window, so the panel and its playtest controls can be captured alongside the game. The title-screen export also reports whether run recording is enabled.

- Vakuu now records local game-state snapshots, delivered advice and completed card plays for end-of-run analysis. The review highlights observed HP drops, links them to recorded advice, and shows a per-floor history. Recording can be disabled in settings; gaps are identified rather than filled in.
- Combat advice keeps lethal-risk warnings visible, distinguishes current damage from Strength/Illusion threats, stops at uncertain draw and hand-changing effects, and considers gaining block before Body Slam. Damage forecasts remain estimates.
- Added on-demand guidance on forced map routes, Potion Courier tradeoffs, accurate Ancient upgrade counts and remaining multi-upgrade priorities.
- Settings now shows the coaching setup, offers a reversible Detailed playtest preset, and exposes an opt-in local advice snapshot for the guarded playtest runner. The results-screen review button is anchored at the top right.
- Added a separate local playtest runner and a reproducible beta merchant-API patch for the optional STS2 MCP bridge. Neither is required for normal play or automatically installed.

## v0.1.20

- On an unknown game patch, you can now opt into the closest audited catalog from Auditor settings. Restart to apply. Settings identifies approximate advice and shows which catalog is active. Exact-build matching remains the default.

## v0.1.19

- Coaching now checks the game’s version, commit and assembly identity before loading its card list and effect rules. An unreviewed update no longer inherits advice from another build.
- Main and public-beta Steam builds are monitored independently. The first audited catalog is public-beta v0.113.1, build 26660232.

## v0.1.18

- Added **Curse Mode**, an optional challenge at the top of Vakuu’s settings (F8). It’s off by default.
- A cursed hint recommends a weaker card reward or withholds advice with a snarky remark. The chance starts at 10% and rises by three percentage points per Ascension, up to 40% at A10. From A5, crooked counsel recommends the weakest available reward.
- Asking again doesn’t reroll the curse. Post-pick feedback and run reviews stay honest.

## v0.1.17

- Speech bubbles now grow to fit wrapped hints at your chosen text size, while keeping reward controls clear.
- When a comparison is too long to fit, scroll inside the bubble with the mouse wheel or trackpad. It stays open until you dismiss it or the decision changes.

## v0.1.16

- Vakuu now recognizes 20 build directions across six characters. Card reward advice names the enabler and payoff, so you can tell an emerging possibility from a working combo.
- Added a solo run review with deck strengths, damage and healing by act, potion use, and the most costly floor. Loss reviews separate the recorded cause of defeat from suggestions for the next run.
- Reopen your latest assessment from Auditor settings, or disable automatic reviews there.

## v0.1.15

- Initial public source tag for the offline solo coach on STS2 public-beta v0.113.1. Press V for help with card rewards, combat turns, potions, events, and map routes.
- Drag a speech bubble to save its position separately for each view. Click to dismiss it, or reset all positions in Auditor settings.
- Added quick installers and a private-by-default Steam Workshop staging package. The first downloadable GitHub release was v0.1.16.
