# Beta test checklist: Kirby

It compiles (0 errors, 0 warnings, every localization key present). First in-game run done; the newer items below are untested.

## 0. Setup

- [ ] Run the **Deploy to game** config in Rider: it builds, exports the `.pck` with MegaDot and installs both.
- [ ] Kirby shows up on character select: 60 HP, pink name. His button and the screen show him with his bindle in front of the lake, clear of the info panel and the buttons.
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
- [ ] The ability and Ouch! are gone after the fight: the next one starts without them. The card reward still comes, also after Save & Quit on the rewards then Continue. An Ability Star used between fights gives its ability in the next one.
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
- [ ] Every ability changes Kirby's body, with its own idle, attack, skill, hit and death; back to pink when it's lost and at the end of the fight.
- [ ] Character abilities are recoloured (Demon Sword red, Poison Ninja lime green...) with the palettes of the Super Star Ultra sheet: hats keep their colours, feet match. Error Beam can be told apart from Beam. Characters from unknown mods: Copy's body.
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
- [ ] `ability NONE` in a fight: the ability, its Ouch! and its cards go, Wheelie Rider too. Outside of a fight, the next one starts without the ability. Without an ability, it says so.
- [ ] Multiplayer: `ability` gives it to the player who typed it, on every screen.

## 6. Characters' replacements and gauges, 2026-12-27

- [ ] The game's log has no "Dragon Sword's gauge" or interop error at startup.
- [ ] Dragon Fighter, Azure Plasma, Cyborg Metal and Dragon Sword (`ability DRAGON_FIGHTER`...): the ten slots become the sheet's cards, in the fight and in the preview.
- [ ] Azure Plasma: 100 EP at once; EP cards spend them; Overheating loses the ability, and the card that caused it changes back once played (Ability Attack / Skill leave the fight).
- [ ] Azure Plasma: Hypernova Inhale becomes Lock-On Flashfield Lv.5 (Lv.6 if upgraded). Losing the ability gives back a Hypernova Inhale with its own upgrades only.
- [ ] Cyborg Metal: the Kudos display shows, capped at 300, also from the first turn (Ability Star used before the fight). Gone with the ability.
- [ ] Dragon Sword: 50% gauge with Midgardsormr, plus Midgardsormr Zero with a Hypernova Inhale. Shapeshift, revert, and lose the ability while shapeshifted.
- [ ] Dragon Sword: Dark Dementia then an Attack reveals the enemy's Overdrive Gauge and drains it. Then Break, and the gauge coming back.
- [ ] Another character with Gauge Shredder (e.g. Dark Dementia from another source) reveals the gauge too; without any, they don't.
- [ ] Dragon Sword with a Dragon in the deck: both can be chosen, and the gauge isn't smaller than before.
- [ ] Other characters' abilities: Ability Attack / Skill / Power and the other slots always give the same card in every fight.
- [ ] Without the other mods: these abilities still work, with random cards and no gauge.
- [ ] Multiplayer: no desync with each of the four abilities, shapeshifting included.

## 7. BeAm AtTaCk, death jingle, new replacements, 2026-12-28

- [ ] **Deploy to game** again: there are new sounds, a video and a 3D model in the `.pck`.
- [ ] **BeAm AtTaCk**: 40 to all enemies, 80 outside of Elite and Boss fights, 80 to Minions within them. Its sound plays. The number shown on each target is right.
- [ ] Its art changes after the 1st and the 2nd use, on every copy in the deck; another player's copies don't change.
- [ ] **BeAm AtTaCk** fires Hyperbeam's beam from Kirby, who waves, and each enemy is hit as it reaches them. Only the card's own sound plays, not the Defect's; Hyperbeam itself still has its sound.
- [ ] 3rd use: the beam plays fully (without damage), fade to black, the video with its sound, then the fight is back: a few cubes are thrown at Kirby one by one, then all of them. They bounce off him, the floor and each other, and he flinches. Then he dies, with the cubes still moving. The fight's music comes back.
- [ ] Each cube bounce makes the game's blunt hit sound, louder for faster ones. Not too loud when they all fall at once.
- [ ] Volume of the card's sound, the video and the jingle, next to the game's own sounds.
- [ ] Same with a revive (Lizard Tail or similar): he survives, and the card still deals its damage.
- [ ] Dying to it: the cubes, then his fall and the game over screen, in that order.
- [ ] That game over screen says "Kirby was gotten, this time." In multiplayer, only for the player it killed; dying to an enemy after being revived shows the usual text.
- [ ] The count is still there in the next fight and after Save & Quit. It drops by 1 at the start of each Elite and Boss fight, and after 8 fights in a row without using it (6 with an upgraded copy in the deck, which also takes 1 off at the end of Elite and Boss fights).
- [ ] Multiplayer: two Kirbys have separate counts. Everyone sees the sequence, nobody desyncs.
- [ ] **Ouchie Ouch!**: the counter shows "n/5" (6 if upgraded), and the ability is lost at that number. Two copies add up.
- [ ] **Tough Guard**: 4 (5) Block, +3 (4) per Ouch!; the number shown in combat is right.
- [ ] Kirby's death jingle plays when he dies, in place of the game over sound. In multiplayer, everyone hears it.
- [ ] The game's log has no interop error about `ShionTheBruiser` at startup.
- [ ] Silly Paint, Blood Ninja and Spire U.F.O. (`ability SILLY_PAINT`...): the ten slots become the sheet's cards, in the fight and in the preview.
- [ ] Silly Paint: the cards of the fight get Novel, and it works for Kirby. Blood Ninja: 1 Blood per unblocked hit. Spire U.F.O.: 3 Stars, then 1 per card left in hand at the end of the turn.

## 8. Start-of-run transition, 2026-12-28

- [ ] Starting a run as Kirby: the screen, menus included, is sucked out to the left, harder and harder. All black, then Kirby's outline and face appear, he waves, and runs off to the right. Then the run starts as usual.
- [ ] Same when continuing a run from the main menu, and with a random character that ends up being Kirby. Not with other characters.
- [ ] In a window that isn't 16:9 too. With the Instant speed, there's no transition.
- [ ] Multiplayer: only for the player who is Kirby; the run starts normally for everyone.

## 9. New cards and potions, 2026-12-28

Needs a Deploy to game: the new images are in the .pck. None of this has been run in the game yet.

- [ ] **Air Bullet** (all sources): hits the frontmost enemy that isn't inhaled, moves on to the next one when it dies, ends up in the Exhaust Pile. Air Drop and Big Lungs boost it.
- [ ] **Mint Leaf**: plays 1 (2) at the start of each turn. **Back at Ya!**: 1 (+) next turn per hit of an attack, blocked ones too. **Float**: Block, then 1 next turn. **Fury Bullet**: 1 (+) per Ouch!. **Balloon Bullet**: 1 (+) per living enemy, inhaled ones too.
- [ ] **Mega Air Bullet**: 1 (+) with a random enchantment per Attack played; none from an Air Bullet. An upgraded and a normal one together give one of each.
- [ ] **Big Exhale**: plays every Air Bullet of the Exhaust Pile, upgraded if it is. The count on the card is right.
- [ ] **Spit Take, Star Spit, Star Barrage, Recoil, Payback, Tackle**: numbers and previews. Recoil's Block is the unblocked damage only. Tackle changes with a Copy Ability.
- [ ] **Mouthful**: energy and card only if something was inhaled this turn; it glows then.
- [ ] **Star Rod**: 3 different debuffs per unblocked Spitting hit; playing a second one makes it 2 of each.
- [ ] **Guard**: the next Ouch! isn't gained; gone after the enemies' turn. **A ... Little... Nap...**: half damage, 2 Ouch! per hit. With Wheelie Rider's Ouch! too.
- [ ] **Ability Star**: greyed out without a Copy Ability. **Return to Sender**: asks only with a Copy Ability and a surviving target; skipping keeps it.
- [ ] **Easy Come, Easy Go**: on losing it at the maximum Ouch!, Normal Beam, Ability Star, Return to Sender, Call Friend!, Friend of Darkness. Not on Swallow, Bubble Stash.
- [ ] **Bubble Stash**: bank, then take out, then swap; the Ouch! follows. Shown on the card. Kept in the next fights and after Save & Quit. Greyed out on Wheelie Rider, or with nothing to bank or take out. With Power Combo.
- [ ] **Super Abilities**: only the cards changed by a Copy Ability (or Friend of Darkness) are played again.
- [ ] **Friend of Darkness**: the ability goes; every card drawn becomes an ability's card with an enchantment and keeps its upgrades. Swallow, Mix and the potions give no ability. All back to normal in the next fight, without an ability.
- [ ] **Call Friend!**: another Kirby in front, dressed as the ability, in a colour nobody has, facing right, with Kirby's current and maximum HP. He takes attack damage left after Block (what's too much for him goes through), and plays a card of the ability after each of yours. Two friends at once don't make each other play.
- [ ] **Call Friend!**: out of the next 5 (3) fights, with the count on the deck's card; after Save & Quit too.
- [ ] **Shop**: 3 Ability Stars on a second row, 2 of enemies' abilities and 1 of a character's; nothing overlaps; buying them, controller navigation, The Courier's refill. Other characters' shops are unchanged.
- [ ] **Ability Stars, Mix Ability Star, Copy Ability Essence**: in a fight and outside of one, with and without Ouch!, and on Wheelie Rider. The choice screens open outside of fights too. Mix Ability Star is a magenta and yellow swirl.
- [ ] Multiplayer, **Hey, Buddy!**: the player flies into Kirby's mouth and he puffs up; they can still play cards, Powers included. Back at the end of the turn, or with **Copy Buddy** (their character's ability, 10 (15) Block each) or **Buddy Bullet** (3 (5) damage to the first enemy, 1 more to each next one). Two Kirbys on the same player; the inhaled player dying.
- [ ] **Enchanted Ability cards**: changed by a Copy Ability, they keep their enchantment (and upgrades), also from one ability to another, and in the preview screen. Swift used up on the changed card is still used up once it changes back.
- [ ] Multiplayer: random enchantments, debuffs, friend's cards and Friend of Darkness's cards are the same for everyone; the friend's place and colour.

## 10. New Copy Abilities, 2026-12-28

Needs a Deploy to game: new images. Each one can be tried with `ability DEMON_SWORD`, `POISON_NINJA`, `STARRY_UFO`, `ERROR_BEAM`, `BONE_SUPLEX`, `FOOLISH_CUPID` or `PAINT`.

- [ ] All seven: the ten slots become the sheet's cards, in the fight and in the preview. Also with an Ability Star used before the fight.
- [ ] **Starry U.F.O.**: 1 Star per card played (The Sealed Throne). It stops when the ability is lost, but a played Sealed Throne stays.
- [ ] **Error Beam**: 3 Orb Slots and a Lightning Orb, shown above Kirby in the right place. Also at the very start of a fight.
- [ ] **Bone Suplex**: Osty comes with 6 HP, well placed next to Kirby, also at the very start of a fight and with a friend from Call Friend! there.
- [ ] **Foolish Cupid**: the Arrow is shown; Foolish Shot, Divine Shot and Repeat Shot use it, and it comes back as it does for the Fool.
- [ ] **Paint Charge**: 5 (8) Paint Charge, 3 (5) Block, 1 card. **Paint Blast**: 10 plus the Paint Charge to ALL enemies, twice the Paint Charge if upgraded; the number shown is right. The Paint Charge is gone afterwards, also when the card is played without Paint. The drops and splats look good.
- [ ] **Paint Blast**: Paint is lost and the cards change back, that one included. Not lost when he has another ability.
- [ ] Multiplayer: same orbs, Osty, arrows and Stars for everyone.

## 11. Needle, 2026-12-28

Needs a Deploy to game: new images. `ability NEEDLE`, or inhale a Toadpole or a Spiny Toad.

- [ ] The ten slots become the sheet's cards, in the fight and in the preview. An upgraded card whose replacement has no upgrade is still upgraded when it changes back.
- [ ] **Hyper Needle**, **Needle Burst**, **Rolling Needle**, **Needle Guard**: the number shown follows the Thorns, and is right with 0 Thorns. Rolling Needle hits X times.
- [ ] **Needle Defend**: 6 (8) Block, 3 more from 5 Thorns.
- [ ] **Counting Needles**: 1 (2) Thorns at the start of each turn. Playing it twice adds up.
- [ ] **Falling Spine**: the Strength is back after the enemy's turn. Nothing is applied with 0 Thorns.
- [ ] **Wall Stick**: an enemy's attack uses up all the Thorns and gives it as much Poison. On a multi-hit attack, only the first hit does. If its Block stops the Thorns' damage, or if they kill it, they're kept.
- [ ] Multiplayer: same Thorns, Poison and Strength for everyone.

## 12. Abilities end with the fight, and Cutter, 2026-12-28

Needs a Deploy to game: new images. `ability CUTTER`, or inhale an Axe Ruby Raider, Exoskeleton, Kin Follower, Nibbit or Scroll of Biting.

- [ ] Win with an ability: he's pink again, the additional card reward is from that ability, and the next fight starts without it. Also with Wheelie Rider (the previous ability's reward) and in multiplayer.
- [ ] Save & Quit on the rewards, then Continue: the reward is still there.
- [ ] An Ability Star used between fights works in the next one, and only there. A banked ability (Bubble Stash) is still kept.
- [ ] Cutter: nine slots become the sheet's cards; Defend stays the same, also in the preview.
- [ ] **Boomerang**: the cards say Weak first, then switch at each card played (any card), and apply what they say. "Boomerang 2" outside of a fight.
- [ ] **Cutter Boomerang** and **Hyper Boomerang**: 2 hits on ALL enemies, Boomerang once at the end. The blade flies out and back, for each hit.
- [ ] **Sweep Cutter**: 1 more hit on Cutter Strike too. **Cleaving Cutter**: the Boomerang number goes up on the cards.
- [ ] **Revv Up**: the next Attack hits 2 (4) more times, then it's gone. Two of them add up. With Rolling Needle or another X card.
- [ ] **Cutter Dash**: Block equal to the Weak, which goes. Also if the attack kills.
- [ ] **Sharp Cutter**: the number shown goes up when aiming at a Vulnerable enemy.
- [ ] **Mince Meat**: the Strength is back after 2 (3) of the enemy's turns. The Vulnerable stays. Two of them end separately.
- [ ] Multiplayer: each Kirby's Boomerang follows their own cards, and everyone sees the same debuffs.

## 13. Fighter, 2026-12-28

Needs a Deploy to game: new images. `ability FIGHTER`, or inhale a Brute Ruby Raider, Punch Construct or Seapunk.

- [ ] The ten slots become the sheet's cards, in the fight and in the preview.
- [ ] **Mighty**: with 2 Strength, Smash Punch deals 9 + 4; with 3 Vigor as well, 9 + 10. The number on the card is the damage dealt. The keyword is shown once, with its tooltip. Every hit of Mega Force Blast and Rising Break gets it, and the Vigor is gone after the card.
- [ ] **Force Blast**, **Giga Force Blast**: one hit of 7 (8) or 10 (12) per energy. The "Deals" number follows the energy, also with Chemical X.
- [ ] **Foe Grab**, **Judo Throw**: the Strength is back after the enemy's turn (2 turns upgraded). Two of them end separately. Judo Throw: nothing if it's all blocked.
- [ ] **Mince Meat** (Cutter) still works: its power now shares its code with these two.
- [ ] **Somersault Kick**: the enemy loses 1 (2) Strength and Kirby gains it, for good.
- [ ] **Fighter's Grit**, **Star Power**: each turn's Strength and Vigor.
- [ ] The fire shots fly to the enemy and go out; Rising Break's flames rise on it, 3 times.
- [ ] Multiplayer: same damage and Strength for everyone.

## 14. Rest site, 2026-12-28

- [ ] Kirby sleeps at rest sites with his nightcap, breathing slowly in a loop, well placed on the ground. Also in multiplayer, on both sides of the fire.

## 15. Animal, 2026-12-28

Needs a Deploy to game: new images. `ability ANIMAL`, or inhale a Mawler, Test Subject, Tracker Ruby Raider, Tunneler or Two-Tailed Rat.

- [ ] The slots become the sheet's cards, in the fight and in the preview. "Other Attacks" stay the same, also when Kirby goes straight from another ability to Animal.
- [ ] **Animal Strike**, **Drill Attack**, **Hyper Drill**: the right number of hits, Strength counts on each one, different claw marks from one hit to the next.
- [ ] **Dig**: 3 (4) separate gains of 2 Block, so Dexterity counts on each one.
- [ ] **Scratch**: 1 damage, or 15 (18) with 5 Strength or more, plus the Strength. It glows gold then, and the "Deals" number is right.
- [ ] **Animal Strength**: 3 (5) Strength, gone at the end of the third turn. Two of them end separately.

## 16. Rarities of the abilities' cards, 2026-12-28

- [ ] In the compendium, each ability's cards have the rarity of what they replace: Strike, Defend and Inhale Common, Hypernova Inhale Ancient, "Other" ones Uncommon, Ability Attack / Skill / Power Rare.
- [ ] The Ancient ones (Giga Force Blast, Hyper Boomerang, Hyper Drill, Needle Burst) look right in the Ancient frame, like Hypernova Inhale: their art is the normal size.
- [ ] They still never show up in card rewards, shops, Dusty Tome or random card effects. Only in the ability's own reward after a fight.

## 17. Stone, 2026-12-28

Needs a Deploy to game: new images. `ability STONE`, or inhale a Bowlbug (Rock), Bygone Effigy, Devoted Sculptor or Fossil Stalker.

- [ ] The slots become the sheet's cards, in the fight and in the preview. Strike and "Other Attacks" stay the same, Ability Attack stays out of the fight. Also when the fight starts with Stone (Stone Ability Star used before it).
- [ ] **Stone Uppercut**, **Mighty Uppercut**: the Block first, then damage equal to all of it. The "Deals" number is right before playing it, also with Dexterity or Frail. A stone or golden fist comes up under the enemy.
- [ ] **Stone Sculpture**: attacks deal 0 until the end of the enemies' turn, and the intents show 0. No Ouch!. Upgraded: no Exhaust.
- [ ] **Hard as Stone**: each hit deals 1 (2) less, stacks, never below 0. Its icon is Kirby as a rock.
- [ ] **Turbo Stone**: the Block is gone, and gives as much Vigor. Upgraded: no Exhaust.

## 18. Balance pass, 2026-12-30

- [ ] **Foe Grab**: 4 Strength this turn (for 2 turns). **Fighter's Grit**: costs 2, gives 2 (3) Strength each turn.
- [ ] Ability's own reward: mostly Commons after a normal fight, Rares first after a Boss, never the Hypernova Inhale replacement. Try Paint (only 2 cards), Stone, and a character's ability.
- [ ] Save & Quit on that reward, then Continue: same cards.

## 19. Beam, 2026-12-30

Needs a Deploy to game: new images. `ability BEAM`, or inhale a Shrinker Beetle, Cubex Construct, Kin Priest, Fabricator, The Lost or Turret Operator.

- [ ] The ten slots become the sheet's cards, in the fight and in the preview. Error Beam (the Defect's) uses them too.
- [ ] **Beam Strike**, **Beam Blast**, **Cycle Beam**, **Beam Revolution**: the effects land with the damage, face the right way, and aren't too big or slow (9 hits for Beam Blast).
- [ ] **Capture Beam**: the enemy can't be picked, with the mouse and with a controller, its intent shows half the damage, and it's over after the enemies' turn. On the only enemy: targeted cards can't be played, without getting stuck.
- [ ] **Beam Charge**, **Ultra Charge**: the numbers on Attacks go up, and only the next one uses it.
- [ ] **Ultra Charge** on a normal attack, a random one (Beam Blast, Star Barrage), Cycle Beam, and Beam Strike (Burnt on everyone).
- [ ] **Beam Revolution**: X = 3 deals 9, 10, 11 (9, 11, 13) and gives 1, 2, 3 (1, 3, 5) Burnt, plus the 1 damage of Burnt from the second hit. Also X = 0, and with Vigor.
- [ ] **Cycle Beam**: the enemies behind take each hit's unblocked damage. Upgraded: also what Block stopped.
- [ ] **Flare Beam**: the next Attack is played twice. Two of them: the next 2 Attacks.
- [ ] **Wave Beam**: 5 turns, the one it's played in included. Two of them add up.
- [ ] **Beam Whip**: Strength, Artifact, Thorns, Plating... go away. Against Phantasmal Gardeners, The Insatiable, Lagavulin Matriarch and minions, their special buffs stay and the fight works as usual. In multiplayer, everyone sees the same buff go.

## 20. Inhaled enemies and area attacks, 2026-12-30

- [ ] With an enemy in Kirby's mouth, attacks on ALL enemies (Final Cutter, Star Spit) and random ones (Star Barrage) only hit the others. With no other enemy: the card is played, hits nothing, and the fight goes on.
- [ ] **Star Bullet**, **Blaster Bullet**, **Hyper Bullet** and **Team Attack** still hit the enemies they let out.
- [ ] Enemies' attacks still hit an inhaled player (Hey, Buddy!).
- [ ] With the Shion mod: Abby gives Cutter in Shadow Resurgence. Trixie gives Mirror in the Author Trial: only Super Inhale and Hypernova Inhale should reach her. She comes back in place, and the fight still ends when the hats are gone.

## 21. Bomb, 2026-12-30

Needs a Deploy to game: new images. `ability BOMB`, or inhale a Gas Bomb, Living Fog or Magi Knight.

- [ ] The slots become the sheet's cards, Defend stays, in the fight and in the preview.
- [ ] **Bomb list**: over Kirby's head, one bomb per bundle, the countdown on it and "x3" above. Red at 1. Readable, nothing under it is hard to click, and hovering it tells the damage. With 5 bundles or more: a second row. While riding, and with Kirby's mouth full.
- [ ] Enemies' bombs show at their feet, on small and tall enemies, without hiding their health bar.
- [ ] Bombs gained this turn explode at the end of the next one: 2 damage and 1 Burnt each. Block stops the damage, not the Burnt. No Ouch!.
- [ ] Two bundles that explode on the same turn, the first one killing the enemy, then Kirby.
- [ ] **Bomb Throw** with older bombs: uses the oldest bundle, and leaves the new one.
- [ ] **Bomb Bowl** can't be played with fewer than 3 Bombs. **Bombs Away!** can't without any.
- [ ] **Bombs Away!**: every enemy gets as many as Kirby had, and he gets them back with a new countdown (not when upgraded). In multiplayer, allies get none.
- [ ] **Chain Bomb** with X = 0, and upgraded.
- [ ] **Longer Fuse**: the next Bombs start at 3 (4). **Beautiful Fireworks**: 4 per Bomb, on Kirby too.
- [ ] Losing the ability keeps the Bombs. The explosion's sound and size are fine.
- [ ] Multiplayer: everyone sees the same bombs and countdowns.

## 22. Cook, 2026-12-30

Needs a Deploy to game: new images. `ability COOK`, or inhale a Bowlbug (Egg or Nectar), Snapping Jaxfruit, Tough Egg or The Insatiable.

- [ ] Inhale becomes **Cook**, Hypernova Inhale **Cook and a takeout!**. Every other card stays, in the fight and in the preview.
- [ ] The damage and heal on the card go up by 1 with each card Kirby plays, wherever the card is. Other players' cards don't count.
- [ ] Strength raises the damage, not the heal. Upgraded: Retain.
- [ ] Both Exhaust, then the ability is gone: Kirby is back to normal, and his other Cook cards are Inhale again. Without an ability (card kept in the deck): they work and only Exhaust.
- [ ] Kept in the deck as a reward: the count starts from 0 in each fight.
- [ ] The pot is in the middle of the enemies, with the right size and speed, with 1 and with 4 enemies.
- [ ] Killing the last enemy with it still heals, and still gives Leftovers.
- [ ] **Leftovers**: right amount of Block, on Kirby and on an ally. X in the potion lab. Full potion slots: nothing is given, no error.
- [ ] Save & Quit with one or two Leftovers of different amounts, then Continue: same amounts. In multiplayer too, for every player.

## 23. Ability Star at the end of a fight, 2026-12-30

- [ ] Ending a fight with an ability: its card reward, and its Ability Star as a potion reward, next to the fight's own potion if there's one. Also with a character's ability.
- [ ] Without an ability at the end (lost to Ouch!, discarded, Cook as the last blow): neither.
- [ ] Full potion slots: it stays on the rewards screen until a slot is freed, or can be skipped.
- [ ] Save & Quit on the rewards, then Continue: it's there once.

## Decisions I made

### Ability Star at the end of a fight, 2026-12-30

- "That ability's copy essence" is its Ability Star: Copy Ability Essence lets you choose any ability.
- With Power Combo, only the newest ability gives one, like the card reward.

### Cook, 2026-12-30

- The card counts all plays of its owner's cards since it's in the fight, also while it's in the draw or discard pile. Playing it twice (a replay): the second one counts the first.
- Both cards Exhaust and discard the ability, asked on 2026-12-30. They can be played without an ability. As with Normal Beam, ending the fight with them loses the ability's card reward.
- The card that gave the ability (Swallow...) already counts as 1.
- The heal isn't raised by Strength and the like, only the damage. It's the same whatever the number of enemies.
- Leftovers has the whole heal as Block, even when Kirby was almost at full HP. Players who are knocked out don't get one. With a count of 0, nobody does.
- Leftovers can be used on any player, in combat only. It's a Token: never in rewards or the shop.

### Bomb, 2026-12-30

- The Bombs of a bundle explode as one hit, so flat reductions count once per bundle.
- Bombs are neither a buff nor a debuff: Artifact doesn't block them, Beam Whip doesn't remove them. They aren't in the usual row of icons: the bomb list replaces it.
- Burnt from an explosion doesn't go down at the end of that same turn. Otherwise 1 Bomb would give none.
- Longer Fuse only changes the Bombs gained after it, and only Kirby's own. Two of them add up. Two Beautiful Fireworks don't.
- Chain Bomb applies its Bombs as one bundle, after its hits.
- The damage of his own Bombs doesn't count for Wrap Star.
- The sheet's "BOMB!" token isn't a card: the bomb list and the explosion do its job.

### Beam, 2026-12-30

- "Next attack" is the next Attack card, without a time limit. With Flare Beam, only the first of the two plays gets Beam Charge or Ultra Charge.
- Beam Charge and Ultra Charge: two of the same add up (60%), one of each multiply.
- Ultra Charge changes who takes the damage. What the card does besides (a debuff on its target) stays on its target, except for Beam's own cards. Each hit of a random attack hits everyone. Omnislice and the few cards that don't use the game's usual attack aren't changed.
- Capture Beam lasts through the enemies' coming turn. "Can't be targeted" is the game's own rule: attacks on all, random or the frontmost enemies still hit it. Artifact blocks it.
- Cycle Beam is an Attack, since it deals damage, though the sheet says Skill. The echo comes after each hit, and isn't raised again by Strength, Vulnerable...
- Beam Blast and Beam Revolution apply Burnt after each hit, so the next hits already get its 1 damage.
- Beam Whip works on every enemy the attack hits, once per attack, and takes the whole stack. It never removes the buffs that the enemies' own logic needs (list in `BeamWhipPower.cs`), such as Minion, Sandpit, Skittish, Asleep or a stolen card.

### Balance pass, 2026-12-30

- The ability's reward uses the rarity odds of the fight's normal reward, without changing the luck of the normal ones. Rarities are those of the slots, for the characters' cards too. When none is left of the rolled rarity: a lower one first, then a higher one.
- Friend of Darkness, Call Friend! and the compendium still include the Ancient ones.

### Stone, 2026-12-28

- Stone Sculpture lasts through the enemies' coming turn, like the other "this turn" protections.
- Stone Sculpture and Hard as Stone work on all damage, not only attacks: also poison and the damage of Kirby's own cards.
- Hard as Stone's reduction comes before multipliers, as the game does: with Vulnerable, a hit of 10 becomes (10 - 1) x 1.5.
- "Unchanged" for Ability Attack: it stays out of the fight, as without an ability. It has no effect of its own.

### Rarities of the abilities' cards, 2026-12-28

- A card with several slots takes the rarity of the first one in the tab: Animal Strength is Rare, Needle Charge, Paint Charge and Paint Blast are Common.
- Cards of the game and of other mods keep their own rarity.

### Animal, 2026-12-28

- Animal Strength's 3 turns include the one it's played in. It's a Power card, as in the sheet, so it's gone for the fight once played.
- Drill Attack and Hyper Drill are Attacks, since they deal damage. The sheet's Type column says Skill, as for the Inhales they replace.
- Upgraded Scratch: only the additional damage goes up (17), the 1 damage stays.

### Fighter, 2026-12-28

- Mighty counts the Strength and Vigor a second time, on top of their usual bonus, for each hit. Negative Strength only counts once.
- Force Blast's Mighty is added once, not for each energy: it's one hit.
- Judo Throw is an Attack, since it deals damage, though it's in the "Other Skills" slot.
- Somersault Kick gives Kirby the Strength even if the enemy's Artifact stops the loss.
- Sheet's "Sommersault Kick" is spelled "Somersault Kick" in the game.

### Abilities end with the fight, and Cutter, 2026-12-28

- The Ouch! count ends with the ability. The card reward stays. Bubble Stash's banked ability is still kept between fights, as you chose for that card.
- Boomerang starts with Weak in each fight, and is applied once per card, not per hit. It counts cards played by effects too.
- Sweep Cutter upgraded costs 1 ("-1" in the sheet).
- Cutter Dash's Block counts Dexterity, as other cards' do. It's gained even if the attack kills the enemy.
- Revv Up is for the whole next Attack card, and is used up by it even if it doesn't hit.
- Mince Meat uses the Vulnerable it has when played.

### Needle, 2026-12-28

- The sheet's "Type" is the replaced card's: cards that deal damage are Attacks, Needle Charge is a Skill, also in place of a Strike.
- Hyper Needle, Needle Burst, Rolling Needle, Needle Guard and Wall Stick can't be upgraded: the sheet gives them no upgrade.
- The attacks' damage counts as attack damage, so Strength, Vulnerable, etc. change it, like Body Slam's.
- Wall Stick needs damage that isn't blocked, and uses up all the Thorns, whatever gave them.

### New Copy Abilities, 2026-12-28

- Error Beam's slots and orb, Bone Suplex's Osty and Foolish Cupid's Arrow come each time he gains the ability (also at the start of a fight), and stay if he loses it, like Spire U.F.O.'s Stars. The Sealed Throne only lasts as long as Starry U.F.O.
- Sheet's "Thunder orb" is a Lightning Orb.
- Paint Charge and Paint Blast cost 1, whatever card they replace. For free, a hand of Paint Charges would draw the whole deck. Paint Charge is a Skill, Paint Blast an Attack.
- Paint Blast uses up all the Paint Charge (balance pass, 2026-12-30). With Power Combo, it loses both abilities, as any loss does.
- In the sheet, a green tab is an ability that's in the mod.

### New cards and potions, 2026-12-28

- Bubble Stash keeps the banked ability between fights and gives no card reward for it. What's banked can be taken out without having an ability, and an ability can be banked with nothing to take out. A banked Ouch! count above the current limit is lowered to 1 under the maximum.
- Mega Air Bullet ignores Air Bullets. Attacks that a friend plays count, as they are yours.
- Friend of Darkness discards the current ability, and blocks new ones until the end of the fight. Every card drawn is changed each time, statuses and curses too.
- Random enchantments (`Abilities/RandomEnchantment.cs`): the game's own list for Blitz mode's shops: Sharp 2, Nimble 3, Adroit 3, Steady 1, Swift 2, Vigorous 5. The others do nothing in a fight or need special cards.
- Back at Ya! counts each hit, not each attack.
- A ... Little... Nap... and Guard last until the end of the enemies' turn. Two Naps: 25% damage and 4 times the Ouch!. Guard prevents a doubled Ouch! entirely.
- Easy Come, Easy Go also counts getting off Wheelie Rider. Replacing or banking an ability doesn't.
- Call Friend! needs a Copy Ability. The friend's cards aren't upgraded, cost nothing, are really played by Kirby (his Strength...), and leave the fight afterwards. The fights it sits out are counted from the next one.
- Friends' colours: the 8 palettes of the sprite sheet. Abilities drawn in their own colours (Metal, Stone, Ghost, Mirror) and characters' abilities without a palette look the same on every Kirby.
- Ability Stars cost the same as a Common potion, are never rolled elsewhere, and use the ability's icon. The shop doesn't offer the ability he has. The Courier replaces one with another of the same kind.
- Mix Ability Star never offers characters' abilities, like Mix. Copy Ability Essence lists everything, except characters whose mod isn't there.
- An inhaled player can still be hit and targeted, unlike an enemy: the game gives no powers to who can't be hit, so their own Power cards would do nothing. Kirby can't use Hey, Buddy! from another Kirby's mouth.
- Copy Buddy on another Kirby gives only the Block, as their icon shows. Hey, Buddy! doesn't count as inhaling an enemy for Mouthful.
- A changed card keeps its enchantment only if the game allows it there (no Sharp on a Skill). Otherwise it's back when the card changes back. Friend of Darkness still replaces it with a random one, as a card can only have one.
- Sheet's "Super Abilites" and "Ballon Bullet" are spelled "Super Abilities" and "Balloon Bullet" in the game.

### Start-of-run transition, 2026-12-28

- It lasts about 3.5 s, instead of the game's 0.8 s. The times are at the top of `Visuals/VacuumTransition.cs`.
- The waving arm is drawn by `tools/build_assets.py`: the sheet only has one frame of him with an arm up. The sound is still the Necrobinder's.

### BeAm AtTaCk, death jingle, new replacements, 2026-12-28

- In the sheet's note, "8 (6)" and "(and end)" are read as normal (upgraded). "Upgraded" means at least one upgraded copy in the deck.
- The fatal use fires the beam, but kills before dealing damage: enemies only take it if Kirby is revived. It's a normal death, so revives work.
- A card played twice by an effect counts as one use.
- The sequence can't be skipped (about 20 s), and every player sees it.
- Novel and the 3 Stars are given each time he gains the ability, but not when getting off Wheelie Rider.
- The texts about losing the ability now say "At the maximum Ouch! (normally 3)".
- "Kirby was gotten, this time." replaces the line about what killed him, not the banner or the first random quote. The run history still shows the encounter's line.
- "Call Helper!" isn't made: the sheet only has its name.
- The cubes have their own small physics (`Visuals/CubeArena.cs`): the game turns Godot's off.
- At most one bounce sound every 45 ms: there are hundreds of bounces.
- Media are converted and made louder by `tools/build_media.py` (needs ffmpeg).

### Kirby's palettes, 2026-12-28

- Ten character abilities use the palettes at the bottom of the main Kirby sheet: Fire (Demon Sword), Plasma (Poison Ninja), Beam (Foolish Cupid, Blood Ninja, Dragon Sword), Player 2 (Error Beam), Ninja (Dragon Fighter, Bone Suplex), Ice (Silly Paint, Azure Plasma).
- Starry U.F.O. (orange), Spire U.F.O. and Cyborg Metal (gray) keep their generated colours: the sheet has no close palette.
- The rings around the ability icons keep their colours.
- To change one: `VARIANT_PALETTES` in `tools/build_assets.py`, then run it again.

### Characters' replacements and gauges, 2026-12-27

- "Lethal Strategy" is Lethal Stratagem, "Mystic Noct" is Mistic Noct, and Azure Plasma's "Defend" is the Copen/Gunvolt mod's.
- Nothing found for a slot (mod or card missing, no rule matches, empty row): any Common, Uncommon or Rare card, picked with the run's shared random numbers. Characters' abilities pick from that character, the others from everyone and colourless.
- ⚠️ That now includes Ability Attack / Skill / Power, which used to keep their type and rarity.
- "Always the same": the first by ID, among the player's unlocked cards. Powers: the one with the fewest hover tips and values that aren't the base game's, then the first by ID.
- Azure Plasma's EP are the other mod's Septimal Gift: they also absorb unblocked damage, don't come back over time, and their text says they're from an ally. The arc only starts to empty under 50. Full again at each fight.
- ⚠️ Dragon Sword's energy starts empty and fills like for other characters in the Euden mod (1% per hit dealt or taken, 5% per death). It's kept between fights.
- Midgardsormr is always added, on top of the deck's Dragons. A whole gauge of his own (relic or Dragon in the deck) isn't reduced to 50%.
- Any character's Gauge Shredder now reveals the enemies' Overdrive Gauges (changed in the Euden mod, which has to be rebuilt). They keep that mod's hidden drain bonus on top.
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
- Power Combo: half is rounded up, even for the first ability. Both abilities share Ouch! and are lost together, Normal Beam included. Only the newest one gives the reward. His body shows the newest one.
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
