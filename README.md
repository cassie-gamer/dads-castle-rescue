# Dad's Castle Rescue

A game for Dad — like Stone Sword Castle, but this time **Dad has to save his child**!

Dad the Brave Knight must climb the castle and rescue light fury from the top of the tallest tower.

## Story

Light fury is waiting at the top of the tallest castle tower, waving for help. Dad puts on his knight armour, grabs his sword, and climbs up to save her — through the Castle Gardens, across the Great Hall, through the Tiger Jungle, over the Castle Moat, and all the way up the Dragon Tower.

## Stages (4 golden keys in each stage — 20 in all)

1. **Castle Gardens** — collect 4 golden keys, then defeat **King Frog** (3 hits, hopping)
2. **The Great Hall** — collect 4 golden keys, then defeat **Lion King** (3 hits, prowling)
3. **Tiger Jungle** — collect 4 golden keys, then defeat **Tiger King** (4 hits, fast dashing)
4. **The Castle Moat** — collect 4 golden keys, then defeat **Shark King** (4 hits, sliding and splashing)
5. **The Dragon Tower** — collect 4 golden keys, then defeat **Dragon King** (5 hits, flying, fire puffs)

Each boss wears a golden crown and has a name-and-hearts health bar. Dad beats a boss with a sword swing (SWORD button / X key) or by jumping on its head.

The door to the next stage — and the win zone at the top — only opens after the keys are collected **AND** the boss is defeated.

## How to play

- **Run:** Arrow keys / A and D, or the on-screen touch buttons
- **Jump:** Space, W, or Up Arrow (or the on-screen JUMP button)
- **Sword:** SWORD button, or the X key — swing at a boss to take away one of its hearts
- **Jump on a boss's head:** that takes away one heart too!
- **Dodge:** rolling barrels — they cost Dad a heart if they bump him
- **Bouncy slimes:** friendly! They only bounce Dad gently and never hurt him
- **Hearts:** grab them to heal a heart
- **Magic shields:** grab one and Dad is protected for a while

## The ending

At the top of the Dragon Tower, Dad finds light fury waving. Hugs, confetti, and a trophy: **"Best Dad in the Whole Kingdom!"**

## How to play it in Unity on Windows

1. Clone this repo: `git clone https://github.com/cassie-gamer/dads-castle-rescue.git`
2. Open the folder in Unity Hub (Unity 6000 / 2022 LTS or newer)
3. Open the first scene and press **Play**
4. Build it for Windows from **File > Build Settings** when you want to play it on your PC

## Scripts

- `Assets/Scripts/DadKnight.cs` — Dad runs, jumps, takes hits, heals, and cheers
- `Assets/Scripts/KeyCollector.cs` — golden keys, hearts, and magic shields
- `Assets/Scripts/BarrelHazard.cs` — rolling barrels and friendly bouncy slimes
- `Assets/Scripts/CastleBoss.cs` — the 5 boss kings: King Frog, Lion King, Tiger King, Shark King, Dragon King
- `Assets/Scripts/CastleLevelManager.cs` — 5 stages, 4 keys per stage, boss battles, rescue and win

## Playable web version

A playable web version of this game is the `dad-s-castle-rescue` web artifact.
