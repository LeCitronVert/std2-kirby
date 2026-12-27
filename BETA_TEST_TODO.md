# Beta test checklist: Kirby

It compiles (0 errors, 0 warnings, every localization key present). First in-game run done; the newer items below are untested.

## 0. Setup

- [ ] Run the **Deploy to game** config in Rider: it builds, exports the `.pck` with MegaDot and installs both.
- [ ] Kirby shows up on character select: 50 HP, pink name. His button and the screen show him with his bindle in front of the lake, clear of the info panel and the buttons.
- [ ] Starting deck: 4 Strike, 4 Defend, 1 Inhale, 1 Slide Kick. Starting relic: Wrap Star.

## 1. Cards

- [ ] **Strike** 6 (9) damage, **Defend** 5 (8) Block, both with the Ability keyword.
- [ ] **Slide Kick**: 3 (6) damage, 2 (5) Block, removes 1 Ouch!.
- [ ] **Inhale**: Innate. The frontmost enemy flies into Kirby's mouth, can't be targeted or hit, and Swallow and Star Bullet go to the hand (upgraded if Inhale is).
- [ ] Inhaling the only enemy doesn't end the fight.
- [ ] Turn ends without using them: the enemy is freed before it acts, takes its turn, and both cards Exhaust from any pile.
- [ ] **Swallow**: frees the enemy, gives its ability, Exhausts Star Bullet. Upgraded: removes 1 Ouch!.
- [ ] **Star Bullet**: 3 (4) to the freed enemy, then 6 (8) to the first other enemy; alone, it takes both.
- [ ] An inhaled enemy that dies (poison, etc.): both cards Exhaust.

## 2. Copy Abilities and Ouch!

- [ ] Swallowing an enemy gives "(name) Ability" with its icon. An enemy without one of its own ("?") gives a random one, never the one Kirby has.
- [ ] Unblocked attack damage with an ability: +1 Ouch! per hit. Without one: none.
- [ ] At 3 Ouch!: the ability, Ouch! and the cards all go back to normal.
- [ ] The ability and Ouch! are still there in the next fight, and after Save & Quit then Continue.
- [ ] **Wrap Star**: every 3 instances of unblocked damage, removes 1 Ouch!. **Star Warrior Ship** removes all.
- [ ] Next to an unknown modded character: Strike, Defend and Inhale become cards of that character, and change back when the ability is lost. Upgrades are kept.
- [ ] End a fight with such an ability: one more card reward, with that character's cards.
- [ ] Ability from an enemy: each Ability card becomes a random card of any colour or colourless. Fight reward: 3 cards from the same pools.
- [ ] Ability from a character: random non-Basic cards of that character. Same for the reward.
- [ ] Multiplayer: every player sees the same random cards, and the same ability from a "?" enemy.
- [ ] Copen & Gunvolt: Azure Plasma while Gunvolt is tagged in, Cyborg Metal otherwise.
- [ ] Multiplayer: no desync when swallowing, losing an ability, or being knocked out and revived.

## 3. Visuals

- [ ] An ability icon above every enemy and ally ("?" for a random one, crossed out for allies that give nothing), not covering intents, on small and very tall enemies. Only Kirby's player sees them.
- [ ] Ouch! counter above the energy counter: "n/3", red when above 0, faded without an ability, with a tooltip. It doesn't overlap another character's star counter.
- [ ] Kirby's face is his character icon in the top bar, the multiplayer player list, stats, run history and votes.
- [ ] With an ability, its icon shows small on the top right of that icon, in the top bar and the multiplayer player list, in and out of fights. It goes away when the ability is lost, and changes with it.

- [ ] Kirby's own body in fights: blinks, slides on Attacks, waves on Skills. Size and feet position look right (also at the shop and rest site).
- [ ] **Inhale**: streaks of air, the enemy shrinks into Kirby's mouth, and he stays puffed up while he holds it. Its health bar and intent stay visible. Try small, huge and multi-part enemies.
- [ ] **Swallow**: he gulps, the enemy comes back to its exact place and size, then he changes body. **Star Bullet** and the end of the turn: he spits it out.
- [ ] Inhaling again right after freeing, dying with an enemy in his mouth, and fast mode: the enemy always comes back.
- [ ] Every ability changes Kirby's body, with its own idle, attack, skill, hit and death; back to pink when it's lost. Still there at the start of the next fight.
- [ ] Character abilities are recoloured (Demon Sword red, Poison Ninja green...). Characters from unknown mods: Copy's body.
- [ ] Multiplayer: the other players see all of it. Kirby gets up when revived.
- [ ] Kirby at the shop and rest site, pink energy counter, Kirby's face as map marker.
- [ ] Pink everywhere: card frames, energy icons and outlines, map drawing, multiplayer targeting line, dialogue, speech bubble, card trail.
- [ ] Hovering the icon above a creature names its ability. It doesn't get in the way of targeting.
- [ ] Clicking that icon opens a screen with the deck's Ability cards (grouped, "x4") and what each becomes; random ones cycle through the possible cards. Back button and Escape close it. A "?" or crossed out icon does nothing.
- [ ] That screen: upgraded cards show upgraded replacements, the wheel scrolls over cards, and opening it in multiplayer changes nothing for the others (same random cards after swallowing).
- [ ] Compendium > cards: "Copy Ability selection" list under the pools; it scrolls, filters, and resets when another pool is picked or the screen is reopened.

## 4. Cards from the sheet, 2026-12-27 pass

- [ ] Every new card: art, text, upgrade, cost. X cards with X = 0 too.
- [ ] **Swallow+** heals 1 HP (no longer removes Ouch!).
- [ ] **Flattened**: the enemy's intent drops by 3 per hit, 1 stack lost per attack. **Burnt**: +1 per hit taken, 1 stack lost at the end of its turn.
- [ ] **Giant Swing** and **Stone Smash** only hit the right enemies: those showing an attack intent.
- [ ] **Vulcan Jab** comes back to the hand. **Final Cutter** applies Vulnerable only to enemies whose Block it broke.
- [ ] **Twinkle Star**, **Normal Beam**: the number shown in combat is right. Normal Beam can't be played without an ability, and takes it away.
- [ ] **Smash Shield**: enemy intents drop by 20 x (X + 1)%, through the enemies' turn (two of them when upgraded).
- [ ] **Super Inhale**, **Hypernova Inhale**: every enemy flies in, all come back in place. **Mix** offers 3 abilities, **Hyper Swallow** theirs (a grid from 4 on), **Blaster Bullet** and **Hyper Bullet** hit everyone.
- [ ] Archaic Tooth turns Inhale into Hypernova Inhale. It has its own replacement, apart from Inhale's: for now a random card with every ability (of the character, for a character's ability).
- [ ] **Air Drop**: +3 to each hit of the next Spitting card. **Landia**: copies the hits of Star, Blaster and Hyper Bullet and Team Attack, for 4 turns.
- [ ] **Wheelie Rider**: his body and icon, 1 damage at most, +1 Ouch! after each enemy turn. Afterwards the previous ability, its Ouch! and its cards are back; same when the fight ends first (also check the reward), and with no ability before.
- [ ] Swallowing, or playing Normal Beam, while on Wheelie Rider.
- [ ] **Power Combo**: a new ability takes half of the Ability cards, the other half keeps the previous one's, Ouch! goes to 0. Losing them changes every card back.
- [ ] **Ability Attack / Skill / Power**: not in the draw pile without an ability; they arrive in the discard pile (draw pile if upgraded) as a card of that type and rarity, and leave again when it's lost. Save & Quit in the middle.
- [ ] The forecast screen shows the right cards for them.
- [ ] Once an ability has its replacements: every Ability card of a slot becomes the same card, on the forecast screen too.
- [ ] Multiplayer: **Smooch!**, **Piggyback** (energy, card, Team Attack every turn, 2 less damage, a rider or mount dying, 3+ players), **Team Attack** played by a character who isn't Kirby. No desync with Mix, Hyper Swallow and Power Combo.

## 5. Game over animation and console command, 2026-12-27

- [ ] Kirby dies in a fight (`die` in the console): he spins in a loop, bumps up, then falls off the bottom of the screen, in front of the game over screen.
- [ ] Same with an ability (its own sprites), and when dying in the shop, at a rest site and in an event.
- [ ] Revived in a fight (Lizard Tail or similar): he's back at his place, idle, even if he was still falling.
- [ ] Multiplayer: one Kirby dies, the others play on; he comes back at his place if revived.
- [ ] `ability BEAM` in a fight gives the ability at once; Tab completes the IDs. A typo says it's not found.
- [ ] `ability BEAM` outside of a fight: he has it at the start of the next one.
- [ ] Multiplayer: `ability` gives it to the player who typed it, on every screen.

## 6. Characters' replacements and gauges, 2026-12-27

- [ ] The game's log has no "Dragon Sword's gauge" or interop error at startup.
- [ ] Dragon Fighter, Azure Plasma, Cyborg Metal and Dragon Sword (`ability DRAGON_FIGHTER`...): the ten slots become the sheet's cards, in the fight and in the preview.
- [ ] Azure Plasma: 100 EP at once; EP cards spend them; Overheating loses the ability, and the card that caused it changes back once played (Ability Attack / Skill leave the fight).
- [ ] Azure Plasma: Hypernova Inhale becomes Lock-On Flashfield Lv.5 (Lv.6 if upgraded). Losing the ability gives back a Hypernova Inhale with its own upgrades only.
- [ ] Cyborg Metal: the Kudos display shows, capped at 300, from the first turn of the next fights too. Gone with the ability.
- [ ] Dragon Sword: 50% gauge with Midgardsormr, plus Midgardsormr Zero with a Hypernova Inhale. Shapeshift, revert, and lose the ability while shapeshifted.
- [ ] Dragon Sword with a Dragon in the deck: both can be chosen, and the gauge isn't smaller than before.
- [ ] Other characters' abilities: Ability Attack / Skill / Power and the other slots always give the same card in every fight.
- [ ] Without the other mods: these abilities still work, with random cards and no gauge.
- [ ] Multiplayer: no desync with each of the four abilities, shapeshifting included.

## Decisions I made

### Characters' replacements and gauges, 2026-12-27

- "Lethal Strategy" is Lethal Stratagem, "Mystic Noct" is Mistic Noct, and Azure Plasma's "Defend" is the Copen/Gunvolt mod's.
- Nothing found for a slot (mod or card missing, no rule matches, empty row): any Common, Uncommon or Rare card, picked with the run's shared random numbers. Characters' abilities pick from that character, the others from everyone and colourless.
- ⚠️ That now includes Ability Attack / Skill / Power, which used to keep their type and rarity.
- "Always the same": the first by ID, among the player's unlocked cards. Powers: the one with the fewest hover tips and values that aren't the base game's, then the first by ID.
- Azure Plasma's EP are the other mod's Septimal Gift: they also absorb unblocked damage, don't come back over time, and their text says they're from an ally. The arc only starts to empty under 50. Full again at each fight.
- ⚠️ Dragon Sword's energy starts empty and fills like for other characters in the Euden mod (1% per hit dealt or taken, 5% per death). It's kept between fights.
- Midgardsormr is always added, on top of the deck's Dragons. A whole gauge of his own (relic or Dragon in the deck) isn't reduced to 50%.
- Losing Dragon Sword ends the shapeshift, unless there's a Dragon in the deck.
- With Power Combo, Overheating loses both abilities if one is Azure Plasma, like Ouch! does.
- A card that was being played when the ability was lost now changes back right after (all abilities).

### Game over animation and console command, 2026-12-27

- The bump takes 0.4 s and the fall 1 s: the `die` animation in `kirby_character.tscn` (and `kirby_merchant.tscn` for the shop).
- Each ability loops its own spinning frames; the lying down ones are gone. Sleep and Cook have no spin, they loop their first frames.
- `ability` keeps the current Ouch! count outside of a fight.

### Ten replacement slots per ability, 2026-12-27

- The nine Ability Attack / Skill / Power cards (with + and X) are now three Commons, each with its own slot.
- Each ability replaces Strike, Defend, Inhale, Hypernova Inhale, Ability Attack, Ability Skill, Ability Power, other Attacks, other Skills and other Powers, instead of each card. No card uses "other Powers" yet. Super Inhale and Hyper Swallow with the other Skills; Hyper Bullet with the other Attacks.
- A slot without a replacement still gives random cards, each copy its own.
- Characters' abilities still take the slots they don't fill from the ability they're based on.

### Cards from the sheet, 2026-12-27 pass

- Answered by you: Super Inhale costs 2, Smash Shield is 20% x (X + 1), Wheelie Rider gives the old ability back. (Ability cards without a replacement: any card since, see above.)
- Spitting (not defined in the sheet): Star Bullet, Blaster Bullet, Hyper Bullet and Team Attack. Hyper Bullet doesn't say it in the sheet.
- Burnt adds 1 whatever its amount (the amount is how long it lasts), to attack damage only. Flattened: same, 3 per hit.
- Air Drop: a card counts as one attack, all its hits get the bonus. Playing it twice affects the next 2, not one twice as much.
- Landia repeats the damage each hit really dealt (Block included). The turn she's summoned counts. It counts as Kirby's damage for Wrap Star.
- Wheelie Rider: Ouch! comes after the enemies' turn, and unblocked hits still give some too. Works without an ability. Gaining an ability gets him off.
- Power Combo: half is rounded up, even for the first ability. Both abilities share Ouch! and are lost together, Normal Beam included. Only the newest one carries over and gives the reward. His body shows the newest one.
- Ability Attack and co.: starting a fight with an ability, they are in the draw pile from the start.
- Hyper Bullet: all enemies come out, then each one hits the frontmost other one (itself when it's alone).
- Mix never offers characters' abilities, nor the one Kirby has. Hyper Swallow rolls "?" enemies before the choice.
- Piggyback: on a player who rides someone, Kirby gets on whoever carries them. Unplayable while carrying someone. The energy and card don't add up with several riders. The copies given to the others aren't upgraded.
- Ability cards created or drawn from nowhere while Kirby already has an ability don't change until the next one.

### Earlier

- ⚠️ Starting deck (the sheet doesn't give one).
- Swallowing with an ability already: it's replaced and Ouch! stays (only Power Combo resets it).
- Swallowing the ability Kirby already has changes nothing.
- "?" can give any ability that isn't a character's, Metal included (its only source).
- Ouch! counts hits, not damage, and only from attacks. It's a debuff, so Artifact can block it.
- Relic counts any unblocked damage Kirby deals, not only attacks. The count carries over between fights.
- All copies of an Ability card become the same card with an automatic ability.
- Without a replacement, each copy of a card gets its own random card, re-rolled every fight. Common, Uncommon and Rare only, among what the player has unlocked.
- Character abilities use their base ability's cards first (Demon Sword: Sword's), and random ones only if there are none.
- Hands, sounds, card trail, transition and speech bubble colour are the Necrobinder's (the pinkest character), as Kirby has none.
- An inhaled enemy's health bar and intent stay visible, as it still acts at the end of the turn.
- Star Bullet's hits have no attack animation of their own: spitting is the attack.
- Copy has no hit or death sprites, and Cook, Copy, Crash, Ghost, Jet, Mike, Sleep, UFO and Wing no inhale ones: they use plain Kirby's (in the ability's colour).
- Shop and rest site: always plain Kirby, even with an ability.
- Frames are picked in `tools/kirby_bodies.json` (rectangles on the sheets); run `tools/build_assets.py` after changing them.
- The preview shows the deck, not the cards in the fight, and never says which random card will come: that would mean rolling it early.
- The compendium list only shows cards chosen for an ability, not the random ones.
- To add replacement cards: `Abilities/CopyAbilities.cs`, e.g. `new("BEAM") { Cards = { [AbilitySlot.Strike] = "MODID-BEAM_WHIP" } }`.
- No ability in the sheet, so "?" when they're enemies (as are other mods' enemies), nothing for allies: Mysterious Knight, Architect, the three Adversaries, Battle Friends, Fake Merchant, pets.

## Text to write (`localization/eng`)

- `ancients.json`: `0-0r.char`, `0-1r.ancient` (Architect dialogue).
- `characters.json`: `goldMonologue`, `eventDeathPrevention`, `aromaPrinciple`, `bestiaryQuote`, `banter.alive.endTurnPing`, `banter.dead.endTurnPing`.
- `card_keywords.json`: Ability's second sentence, unfinished in the sheet ("It is also protected from ").
