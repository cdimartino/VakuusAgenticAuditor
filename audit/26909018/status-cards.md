# Native Status cards · Steam build 26909018

The [decision table](../../mod/catalogs/26909018/status-cards.tsv) retains the
20 native Status IDs and policies from the [v0.113.1 audit](../26660232/status-cards.md).
The installed pack matches all 20 names and fingerprints. The native model
inventory and changed combat hooks were inspected offline.

- Jest now gains 15/19 Block before adding one retained Sadness. Sorrowful Strike
  deals 13/17 damage before adding one retained Sadness.
- Punch of Joy converts up to one Sadness, or two when upgraded. The coach
  stops forecasting after the conversion and asks for a fresh hand.
- Growth gains 8/11 Block and transforms a random held Sadness into a copy of
  Growth. Optimism exhausts held Sadness and draws up to one per card exhausted,
  subject to native draw restrictions. No draw is credited with an empty supply
  or no held Sadness.
- All Is Well gains 4/6 Block per Sadness created for combat. Mourning Blow
  retains its last-play transformation, and the coach rechecks after it.

See the [assembly and mechanics review](card-changes.md) and the
[exact-build audit instructions](card-coverage.md) for reproduction.

The held-Status planner reads the observed instance amount on this build.
When the amount is unavailable, it leaves the turn-end forecast uncertain.
Static review did not verify default turn-end amounts for `26909018`.
The Infection intent cue also omits a fixed damage amount for this build.

The opt-in `26660232` fallback retains its relic-pairing advice and its
Status guidance with a patch caveat. The `26909018` relic and Status guides
require an exact match.
