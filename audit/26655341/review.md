# STS2 public build 26655341

Steam app 2868840, branch `public`, macOS arm64. The captured Steam manifest records build `26655341` and `BetaKey public`. The pack's sibling `release_info.json` records `v0.111.1`, `cc1f9462` and assembly hash `491555337`.

| Capture | SHA-256 |
|---|---|
| Slay the Spire 2.pck | `0eac21c4529acce805fac903d6c6bec58f36e27416674e57efcf0dfb05c53c7e` |
| sts2.dll | `0dba5816282c6483d9305032acbe1a9be1e5e31b505421834ef7d1e786c19abf` |

- [Card changes](card-changes.md) records 29 shared localization changes. The 121 beta-only IDs include 16 bespoke effect rows. Public has 624 localized IDs, including placeholders. No public-only card localization IDs were found against 26660232. The candidate's generated relic-fit table has 306 rows, with all shared classifications preserved and 18 beta IDs omitted.
- Public has 12 boss encounters. The shipped lookup uses live intents. Exact managed move definitions changed the labels for Queen, Rocket and Tunneler, and the Pulsate cue for Infested Prism. The encounter ledger contains 643 rows, including 202 localized event options, 92 encounter IDs and 102 Ancient relic options verified against managed pool operands. Potion policies omit Bottled Song, Crystalline Euphoria and Precision Potion.
- Hard to Kill implements `ModifyDamageCap`, and `CreatureCmd` invokes `Hook.ModifyDamage` before deducting Block. The public rules use this order. Known fixed repeats and the verified public `Repeat` variable drive hit forecasts. Conditional or random extra hits are excluded from the guaranteed count.
- Public has Undeath, Transfigure and Oblivion, and its reward selection and upgrade picker expose the checked target methods and fields. The grouped beta adapter allowlist remains off because public lacks native Shoot, Locked In and Mourning Blow. Specialized Ancient gift, Neow modifier, Wellspring and transform-target comparisons are deferred, as are the bespoke reward heuristics for Undeath, Transfigure and Oblivion. Public also lacks the Blitz merchant types and Wuppy. The release DLL isolates these beta calls behind guarded, non-inlined entry points.
- The beta match paths and tables remain in the package. An approximate match to a public identity can select the public catalog. The menu names the actual catalog.
- The wiki evidence is the same dated community comparison used by the earlier beta audit. Public inventory IDs, fingerprints, and metadata come from the captured build.

Mega Crit describes the then-new character and modes as beta content in the [public v0.111.1 patch notes](https://store.steampowered.com/news/app/2868840/view/708914425087656392).

## Owner smoke test before release

Use a disposable solo profile on Steam app 2868840 with public build `26655341`. Confirm `v0.111.1`, `cc1f9462`, and assembly hash `491555337` before installing the candidate `v0.1.35` ZIP, and remove duplicate or unrelated mods from the smoke-test profile. Leave **Unknown patch: use closest catalog** off and restart. Confirm the menu reads **Audited catalog: v0.111.1 (26655341)**.

In a solo run, use **V** at a card reward, during combat, at a potion choice, at an event, in a merchant, and on the map. Include a public multi-hit card such as Dagger Spray. Check for errors in the Auditor log lines. The shipped DLL should also retain Blitz guidance on the audited `26660232` beta.
