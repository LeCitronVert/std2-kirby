# Beta test checklist: Kirby

It compiles (0 errors, 0 warnings, every localization key present). First in-game run done; the newer items below are untested.

## 0. Setup

- [ ] Run the **Deploy to game** config in Rider: it builds, exports the `.pck` with MegaDot and installs both.
- [ ] Kirby shows up on character select: 50 HP, pink name. His button and the screen show him with his bindle in front of the lake, clear of the info panel and the buttons.
- [ ] Starting deck: 4 Strike, 4 Defend, 1 Inhale, 1 Slide Kick. Starting relic: Wrap Star.

## 1. Cards

- [ ] **Strike** 6 (9) damage, **Defend** 5 (8) Block, both with the Ability keyword.
- [ ] **Slide Kick**: 3 (6) damage, 2 (5) Block, removes 1 Ouch!.
- [ ] **Inhale**: Innate. The frontmost enemy turns see-through, can't be targeted or hit, and Swallow and Star Bullet go to the hand (upgraded if Inhale is).
- [ ] Inhaling the only enemy doesn't end the fight.
- [ ] Turn ends without using them: the enemy is freed before it acts, takes its turn, and both cards Exhaust from any pile.
- [ ] **Swallow**: frees the enemy, gives its ability, Exhausts Star Bullet. Upgraded: removes 1 Ouch!.
- [ ] **Star Bullet**: 3 (4) to the freed enemy, then 6 (8) to the first other enemy; alone, it takes both.
- [ ] An inhaled enemy that dies (poison, etc.): both cards Exhaust.

## 2. Copy Abilities and Ouch!

- [ ] Swallowing an enemy gives "(name) Ability" with its icon. An enemy without an ability gives nothing.
- [ ] Unblocked attack damage with an ability: +1 Ouch! per hit. Without one: none.
- [ ] At 3 Ouch!: the ability, Ouch! and the cards all go back to normal.
- [ ] The ability and Ouch! are still there in the next fight, and after Save & Quit then Continue.
- [ ] **Wrap Star**: every 3 instances of unblocked damage, removes 1 Ouch!. **Star Warrior Ship** removes all.
- [ ] Next to an unknown modded character: Strike, Defend and Inhale become cards of that character, and change back when the ability is lost. Upgrades are kept.
- [ ] End a fight with such an ability: one more card reward, with that character's cards.
- [ ] Ability from an enemy: each Ability card becomes a random card of any colour or colourless. Fight reward: 3 cards from the same pools.
- [ ] Ability from a character: random non-Basic cards of that character. Same for the reward.
- [ ] Multiplayer: every player sees the same random cards.
- [ ] Copen & Gunvolt: Azure Plasma while Gunvolt is tagged in, Cyborg Metal otherwise.
- [ ] Multiplayer: no desync when swallowing, losing an ability, or being knocked out and revived.

## 3. Visuals

- [ ] An ability icon above every enemy and ally (crossed out when they give nothing), not covering intents, on small and very tall enemies. Only Kirby's player sees them.
- [ ] Ouch! counter above the energy counter: "n/3", red when above 0, faded without an ability, with a tooltip. It doesn't overlap another character's star counter.
- [ ] Kirby's face is his character icon in the top bar, the multiplayer player list, stats, run history and votes.
- [ ] With an ability, its icon shows small on the top right of that icon, in the top bar and the multiplayer player list, in and out of fights. It goes away when the ability is lost, and changes with it.

- [ ] Kirby's own body in fights: blinks, slides on Attacks, inhales on Skills, spins on death. Size and feet position look right.
- [ ] Kirby at the shop and rest site, pink energy counter, Kirby's face as map marker.
- [ ] Pink everywhere: card frames, energy icons and outlines, map drawing, multiplayer targeting line, dialogue, speech bubble, card trail.
- [ ] Hovering the icon above a creature names its ability. It doesn't get in the way of targeting.
- [ ] Compendium > cards: "Copy Ability selection" list under the pools; it scrolls, filters, and resets when another pool is picked or the screen is reopened.

## Decisions I made

- ⚠️ Starting deck (the sheet doesn't give one).
- Swallowing with an ability already: it's replaced and Ouch! stays (otherwise Swallow+'s "Remove 1 Ouch!" would do nothing).
- Swallowing the ability Kirby already has, or an enemy that has none, changes nothing.
- Ouch! counts hits, not damage, and only from attacks. It's a debuff, so Artifact can block it.
- Relic counts any unblocked damage Kirby deals, not only attacks. The count carries over between fights.
- All copies of an Ability card become the same card with an automatic ability.
- Without a replacement, each copy of a card gets its own random card, re-rolled every fight. Common, Uncommon and Rare only, among what the player has unlocked.
- Character abilities use their base ability's cards first (Demon Sword: Sword's), and random ones only if there are none.
- Hands, sounds, card trail, transition and speech bubble colour are the Necrobinder's (the pinkest character), as Kirby has none.
- The compendium list only shows cards chosen for an ability, not the random ones.
- To add replacement cards: `Abilities/CopyAbilities.cs`, e.g. `new("BEAM") { Cards = { [typeof(StrikeKirby)] = typeof(BeamWhip) } }`.
- No ability in the sheet, so nothing: Mysterious Knight, Architect, the three Adversaries, Battle Friends, Fake Merchant, pets.

## Text to write (`localization/eng`)

- `ancients.json`: `0-0r.char`, `0-1r.ancient` (Architect dialogue).
- `characters.json`: `goldMonologue`, `eventDeathPrevention`, `aromaPrinciple`, `bestiaryQuote`, `banter.alive.endTurnPing`, `banter.dead.endTurnPing`.
- `card_keywords.json`: Ability's second sentence, unfinished in the sheet ("It is also protected from ").
