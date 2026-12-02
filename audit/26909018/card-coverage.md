# Card accounting · Steam build 26909018

The public-beta manifest (`26909018`) and adjacent release info identify
v0.114.0, commit `a7b9a9c0`, main assembly hash `539816144`. The
installed managed macOS arm64 assembly hashes to
`ae309f852fb69204a59c04b7b5af63acc839829c65c1349777621ce616e65310`.

The [card ledger](card-coverage.tsv) accounts for 747 identities. There are
746 localized records and 725 concrete managed models, with one model-only
test helper. The candidate and prior fingerprints give two additions, one
removal and 23 changed templates. The [mechanics review](card-changes.md)
records the reconciliations and assembly-only checks. Coverage includes
bounded deck-fit and play previews, with unknown effects left unranked.
Numbers in the audit describe the installed build and offline checks.

The wiki snapshot includes the rendered card, relic and potion lists retrieved
December 2, 2026. The wiki rate-limited the event list. Its revision 70495
comes from the November 19 capture. The exact-build event ledger uses
installed labels and assembly metadata. All wiki names in the combined
snapshot match the target inventory.

## Repeat the checks

Use the exact installed pack and managed assembly. Follow the
[model scan recipe](../26660232/card-coverage.md#repeat-the-checks) with
the target assembly to produce a local model TSV, then run:

```sh
python3 tools/audit.py "$PACK"
python3 tools/audit_card_coverage.py --pack "$PACK" --assembly "$ASSEMBLY" --models "$MODELS"
python3 tools/audit_relic_guide.py --pack "$PACK"
python3 tools/audit_encounter_options.py "$PACK" --assembly "$ASSEMBLY" --check
sh tools/ci.sh
```

The encounter audit checks 716 rows, including 221 page-qualified event
options and 102 Ancient gifts. The old and new builds have the same row
identities. Specialized Blitz coaching rows are deferred for this build. Darv, Neow and the Architect have
localization changes, and the clone rest action gained a disabled description.
