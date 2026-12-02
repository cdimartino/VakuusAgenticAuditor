# Status cards on public build 26655341

The [public table](../../mod/catalogs/26655341/status-cards.tsv) covers 18 native Status IDs. Amnesia and Sadness are absent from this build. The guide reads live values when the game supplies them and abstains on unknown native or foreign cards.

Static inspection of the captured `sts2.dll` confirmed the hold-at-turn-end paths. Beckon uses `HpLoss` and bypasses Block (6 HP). Infection and Toxic use Blockable `Damage` (3 and 5). Wither uses live `Damage`, which starts at 3 and changes with its fake upgrades. Void charges on draw. Held damage uses the Status actually in hand, including duplicate instances.

The public Knowledge Demon offers two penalties per prompt. Disintegration displays its runtime damage, which can change with the encounter phase.
