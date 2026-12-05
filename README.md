# Dad's Castle Rescue

A game for Dad — like Stone Sword Castle, but this time **Dad has to save his child**!

Dad the Brave Knight must climb the castle and rescue light fury from the top of the tallest tower.

## Full 3-D nightmare edition

The user asked for it to be scary and 3-D — so it is now a **full 3-D game in a dark haunted castle**, with moonlight, fog, dead trees outside, stone floors, raised castle walls, torch lighting and shadows, and a camera that follows Dad in 3-D.

All 5 boss kings are now huge scary 3-D monsters, so scary they give you nightmares: King Frog (bulging red eyes, needle teeth), Lion King (spiked mane, fangs), Tiger King (saber fangs, dash), Shark King (three rows of razor teeth), Nightmare Dragon King — Strongest of All (colossal, flying, horns, torn wings, glowing fire nostrils). Each wears a golden crown, has claws and a boss health bar, and roars.

**The animals are stronger than ever:** every boss is bigger and faster and takes more hits to beat than before — King Frog 10 hits, Lion King 11 hits, Tiger King 12 hits, Shark King 13 hits — and the Nightmare Dragon King is the strongest of all, stronger than anything else: 20 hits to beat! He still swoops low enough for Dad to reach him with his sword and jump-on-head stomps.

**All creatures are scary too:** the slimes are dark fanged blobs with one giant glowing eye and spikes on their backs (they still only bounce Dad gently and never hurt him), and the barrels are spiked rolling barrels.

**The monsters chase Dad around!** Once a boss fight starts, the boss stops pacing its arena and HUNTS Dad across the whole stage — King Frog hops after him, the Lion King prowls toward him and pounces, the Tiger King's super-dash is aimed right at Dad, the Shark King slides after him, and the Nightmare Dragon King flies after him. The scary slimes chase too: when Dad gets near one, it hops toward him and turns its giant glowing eye on him. Run, Dad, run!

Gameplay stays the same: 5 stages, 4 keys per stage (20 in all), hearts, shields, sword swing or jump-on-head boss battles, and the door only opens after the keys are collected AND the boss is defeated.

**Dad has full health with 10 hearts!** Dad now starts every game — and every retry — with all 10 hearts full, shown as 10 red hearts in the HUD, and heart pickups heal him up toward 10.

**Stage 5 gives Dad 15 hearts instead!** In Stage 5 (The Dragon Tower), Dad's max health rises to 15 hearts, FULL — heart pickups and medkits heal up to 15 there. Stages 1-4 stay at 10 hearts.

**A medkit fully heals Dad!** (the user asked for it — they called it "Medicaid") After Dad defeats a creature, he gets a medkit that fully heals him back to all his hearts: defeating a boss king drops a medkit where the boss fell, and slimes can now be beaten too — 2 sword hits or 2 jump-on-head stomps and a slime pops, dropping a medkit as well. Walk into the medkit and Dad is healed all the way back to a full 10 hearts — or a full 15 hearts in Stage 5!

## Story

Light fury is waiting at the top of the tallest castle tower, waving for help. Dad puts on his knight armour, grabs his sword, and climbs up to save her — through the Castle Gardens, across the Great Hall, through the Tiger Jungle, over the Castle Moat, and all the way up the Dragon Tower.

## Stages (4 golden keys in each stage — 20 in all)

1. **Castle Gardens** — collect 4 golden keys, then defeat scary **King Frog** (10 hits, hopping, bulging red eyes, needle teeth)
2. **The Great Hall** — collect 4 golden keys, then defeat scary **Lion King** (11 hits, prowling, spiked mane, fangs)
3. **Tiger Jungle** — collect 4 golden keys, then defeat scary **Tiger King** (12 hits, fast dashing, saber fangs)
4. **The Castle Moat** — collect 4 golden keys, then defeat scary **Shark King** (13 hits, sliding and splashing, three rows of razor teeth)
5. **The Dragon Tower** — collect 4 golden keys, then defeat scary **Nightmare Dragon King — Strongest of All** (20 hits, flying, horns, torn wings, glowing fire nostrils) — and Dad gets **15 hearts** in this stage!

Each boss wears a golden crown and has a name-and-hearts health bar. Dad beats a boss with a sword swing (SWORD button / X key) or by jumping on its head.

The door to the next stage — and the win zone at the top — only opens after the keys are collected **AND** the boss is defeated.

## How to play

- **Run:** Arrow keys / A and D, or the on-screen touch buttons
- **Jump:** Space, W, or Up Arrow (or the on-screen JUMP button)
- **Sword:** SWORD button, or the X key — swing at a boss to take away one of its hearts
- **Jump on a boss's head:** that takes away one heart too!
- **Dodge:** spiked rolling barrels — they cost Dad a heart if they bump him
- **Scary slimes:** dark fanged blobs with one giant glowing eye and spikes on their backs — they only bounce Dad gently and never hurt him, but when Dad gets close they hop after him and turn to face him. Dad can beat a slime now: 2 sword hits or 2 jump-on-head stomps and it pops, dropping a medkit!
- **Medkit:** after Dad defeats a boss king or a slime, a medkit drops — grab it and Dad is fully healed back to all his hearts (10 hearts — or 15 hearts in Stage 5)!
- **Watch out — the monsters chase you!** Once a boss fight starts, the boss hunts Dad across the whole stage, so keep moving and strike back with your sword!
- **Hearts:** grab them to heal a heart, up to a full 10 hearts — Dad starts every game and every retry with all 10 hearts full (in Stage 5, up to 15 hearts!)
- **Magic shields:** grab one and Dad is protected for a while

## The ending

At the top of the Dragon Tower, Dad finds light fury waving — and the new ending plays! Light fury climbs down from the top of the tower, Dad runs to her and grabs his daughter (she rides on his shoulders!), he carries her to the castle front door, the door slides open, and they walk out together. Then a big **THE END** screen appears with the trophy: **"Best Dad in the Whole Kingdom!"** — and a Play Again button to start the rescue over.

## How to play it in Unity on Windows

1. Clone this repo: `git clone https://github.com/cassie-gamer/dads-castle-rescue.git`
2. Open the folder in Unity Hub (Unity 6000 / 2022 LTS or newer)
3. Open the first scene and press **Play**
4. Build it for Windows from **File > Build Settings** when you want to play it on your PC

## Scripts

- `Assets/Scripts/EndingSequence.cs` — the new ending: after Dad beats the Nightmare Dragon King, light fury climbs down from the top of the tower, Dad grabs his daughter (she rides on his shoulders), he carries her to the castle front door, the door slides open, they walk out together, and then THE END appears with the "Best Dad in the Whole Kingdom!" trophy and a Play Again button
- `Assets/Scripts/DadKnight.cs` — Dad runs, jumps, takes hits, heals, and cheers — now with full health: 10 hearts, starting full every game and every retry, and heart pickups heal up toward 10; a medkit fully heals him back to all his hearts; in Stage 5 he gets 15 hearts instead, full, and heart pickups and medkits heal up to 15 there; and in the ending he can carry light fury on his shoulders (his controls lock while the ending plays)
- `Assets/Scripts/MedKit.cs` — the medkit: after Dad defeats a boss king or a slime, a medkit drops where the creature fell; walk into it and Dad is fully healed back to all his hearts (10 hearts — or 15 hearts in Stage 5)
- `Assets/Scripts/KeyCollector.cs` — golden keys, hearts, and magic shields
- `Assets/Scripts/BarrelHazard.cs` — rolling barrels and friendly bouncy slimes
- `Assets/Scripts/CastleBoss.cs` — the 5 boss kings: King Frog (10 hits), Lion King (11 hits), Tiger King (12 hits), Shark King (13 hits), Nightmare Dragon King — Strongest of All (20 hits), now scary 3-D monsters, bigger and faster than ever — and once a boss fight starts, the boss chases Dad across the whole stage
- `Assets/Scripts/CastleBoss3D.cs` — huge scary 3-D boss monsters with glowing red eyes, fangs, horns, claws and roars; the Nightmare Dragon King is the biggest, fastest and strongest of all — and the bosses chase Dad across the whole stage once the fight starts (frog hops after him, lion pounces, tiger's super-dash is aimed at Dad, shark slides after him, dragon flies after him)
- `Assets/Scripts/ScaryCreatures3D.cs` — dark fanged slimes with a giant glowing eye and spiked barrels; the slimes chase Dad too — when he gets near, they hop toward him and turn to face him; slimes can now be beaten with 2 sword hits or 2 stomps, and a defeated slime drops a medkit that fully heals Dad
- `Assets/Scripts/CastleLevelManager.cs` — 5 stages, 4 keys per stage, boss battles, rescue and win, plus the full 3-D haunted castle scene (moonlight, fog, dead trees) — and in Stage 5 (The Dragon Tower) Dad gets 15 hearts instead of 10, full, with heart pickups and medkits healing up to 15 there; when Dad wins Stage 5 it starts the new ending (EndingSequence): light fury climbs down, Dad carries her to the front door, they walk out together, THE END

## Playable web version

A playable web version of this game is the `dad-s-castle-rescue` web artifact.
