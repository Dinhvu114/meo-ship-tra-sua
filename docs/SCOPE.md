# Mèo Ship Trà Sữa — Game Scope

What the game is, what we build in 3 weeks, and what we deliberately leave out.
If a feature is not listed under **In scope**, ask the team before building it.

## Pitch

A cat jumps up the rooftops of a Vietnamese street to deliver bubble tea, dodging dogs and birds.
Steer-only controls, 1–2 minute runs. After each run the player picks 1 of 3 upgrade cards (higher jump, extra HP, coin magnet...).

- **Genre:** 2D endless vertical jumper, cozy art style, roguelite upgrades
- **Platform:** iOS (iPhone), portrait 9:16
- **Engine:** Unity 6 (`6000.6.11f1`), C#
- **Team:** 4 members (Gameplay Lead, Systems Engineer, Artist & UX, Producer)
- **Length:** 3 weeks, ends with a demo, a report, slides and Q&A

## Core loop

1. Tap **Play** on the menu.
2. The cat bounces automatically when it lands on a platform. The player only steers left or right.
3. Climb as high as possible, collect boba cups, avoid or stomp enemies.
4. Lose all 3 HP or fall below the screen: **Game Over**, then **Retry**.
5. Beat your best score (max height + boba bonus).

## Rules (as built)

| Element | Rule |
|---|---|
| Controls | Keyboard A/D or ←/→, or hold the left/right half of the screen |
| Screen edges | The cat is blocked by the edges (no wrap-around) |
| Camera | Only moves up. Falling below it means death |
| Health | 3 HP. A hit costs 1 HP, knocks the cat back and gives 1 s of invincibility |
| Dog | Patrols one platform |
| Bird | Chases the cat horizontally |
| Stomp | Landing on an enemy from above kills it and bounces the cat |
| Boba cup | Bonus score |
| Score | Max height + boba bonus. Best score is saved on the device |

## In scope

### Week 1: core game (done)
- Player movement, touch controls, HP, knockback
- Platforms, endless spawner, camera follow (spacing retuned after the first playtest)
- Enemy AI: patrolling dog, chasing bird, stomp
- Menu, HUD with HP bar, Game Over, best score
- Placeholder sound effects and music
- First build on a real iPhone
- GitHub repo, README and team Git workflow

### Week 2: make it fun and good-looking
- **Upgrade cards:** pick 1 of 3 power-ups. This is the main idea of the game.
- Real art: cat, enemies, platforms, background, UI skin
- Real sound effects and music to replace the generated ones
- URP 2D, particles, screen shake, squash and stretch
- UI/UX polish pass
- Firebase Crashlytics and Analytics (crash-free rate, session length, retention)
- Playtest #1 with classmates
- ASO mockup (icon, screenshots, description) and a marketing / school event plan

### Week 3: make it stable and present it
- Playtest #2 and bug fixing
- Performance and stability (target: crash-free, no hangs)
- Final report, slides, Q&A rehearsal

## Out of scope

- Publishing on the App Store or having real players
- Android build
- Multiplayer, online leaderboard, accounts
- In-app purchases and ads
- Story mode or hand-made levels (the level is endless and generated)
- More enemy types beyond the dog and the bird

## Stretch (only if Week 2 is done early)

- Rain as a weather hazard (mentioned in the pitch, not planned)
- More upgrade cards
- Firebase Remote Config for tuning without a new build

## How the game is graded

| Part | Weight | What it covers |
|---|---|---|
| Code | 50% | "What" and "how" questions on our code, UI/UX testing |
| Production | 50% | Stability (crash rate ≤ 0.02, hangs), retention and engagement, SEO, event marketing, ASO |

The exam's minimum requirements (main menu and HP bar, controllable character, basic physics, sound, enemy AI,
runs on the target device) are all covered in Week 1. See the rubric table in [TASKS.md](TASKS.md).

## Related docs

- [ARCHITECTURE.md](ARCHITECTURE.md): code structure and public APIs
- [TASKS.md](TASKS.md): Week 1 task board, risks, carry-over to Week 2
- Team task board: Google Sheet "Mèo Ship Trà Sữa – Task Board"
