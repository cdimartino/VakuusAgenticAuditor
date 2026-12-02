# Public build 26655341 card text changes

Run the generator with `audit/26660232/card-text-hashes.json` to reproduce the full ID comparison. The 121 IDs missing in public have no corresponding public card class by normalized name. The following observations come from the public `v0.111.1` assembly. Each pair is the base and upgraded value. The release-specific managed model was used for costs, base values, upgrades, and triggers.

| Card | Public mechanics to preserve in the audit |
|---|---|
| Astral Pulse | Costs 3 stars and deals 6/8 damage to all enemies. |
| Celestial Might | Deals 6 damage per hit, three/four hits. |
| Conflagration | Deals 2 damage per hit to all enemies, four/five hits. |
| Dagger Spray | Deals 4/6 damage per hit to all enemies in two hits. The count is fixed in the model. |
| Dismantle | Deals 8/10 damage per hit. A Vulnerable target receives two hits. |
| Expect a Fight | Gains 15/16 Block plus 5/8 per point of positive Strength. |
| Expertise | Draws 2/3 cards and grants Retain for that turn to the cards actually drawn. The generated plain draw tag omits this limited Retain. |
| Exterminate | Deals 3/4 damage per hit to all enemies in four hits. |
| Fiend Fire | Exhausts cards from hand, then deals 7/10 damage per card exhausted. |
| Fight Me | Deals 5/6 damage twice, grants 3/4 Strength to the player and 1 Strength to the target. |
| Forgotten Ritual | Gains 3/4 Energy and Exhausts itself. |
| Gunk Up | Deals 4/5 damage in three hits and adds generated cards to discard. |
| Knockout Blow | Deals 30/38 damage and gains 5 stars if the hit kills. |
| Maul | Deals 5/6 damage twice and grows Maul damage by 2/3 per applicable play. |
| Memento Mori | Deals 9/11 damage plus 4/5 per card the player discarded that turn. |
| Mirage | Gains Block equal to Poison on living enemies. Upgrading removes Exhaust. |
| Peck | Deals 2 damage per hit, three/four hits. |
| Plot | Applies draw next turn to allies, 2/3 cards. |
| Refract | Deals 10/13 damage twice and channels two Glass Orbs. Its Repeat variable is the channel count. |
| Ricochet | Deals 3 damage per hit to random enemies, four/five hits. |
| Rip and Tear | Deals 7/9 damage in two random hits. |
| Seven Stars | Costs 2/1 Energy and 7 stars for seven 7-damage hits against all enemies. |
| Sovereign Blade | Starts at 10 damage and uses live Forge, Parry and Seeking Edge state. Upgrade reduces Energy from 2 to 1. |
| Spite | Deals 5 damage once by default, or twice/three times after the player's HP loss that turn. |
| Sword Boomerang | Deals 3 damage per random hit, three/four hits. |
| Thrash | Deals 4/6 damage twice, then Exhausts a random Attack from hand and derives its own combat damage from that card. |
| Tracking | Costs 2/1 Energy and applies Tracking Power with amount 50. |
| Twin Strike | Deals 5/7 damage per hit in two hits. The count is fixed in the model. |
| Uproar | Deals 6/8 damage twice and can autoplay an Attack from the draw pile. |
