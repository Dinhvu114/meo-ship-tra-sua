# Mèo Ship Trà Sữa — Week 1 Task Board

**Sprint goal:** A playable core loop (Menu → Playing → GameOver → Restart) with jump, gravity, one-way platforms,
HP + knockback, two enemy AIs, score, SFX/BGM, and a first build running on an iPhone.

**Sprint:** Week 1 of 3 · 2026-12-08 → 2026-12-14 (7 days) · Contract: `docs/ARCHITECTURE.md`

**Definition of Done (every task):**
1. Compiles with 0 errors (Lead's batchmode check is green).
2. Runs in the generated scene (Editor or test build) without new console errors.
3. The owner can explain *what* their code does and *how* (asked at the daily stand-up / by the grader).
4. Public API matches the contract exactly; code stays in the owner's folder and `MeoShip.<Area>` namespace.

Status values: `Done` · `In progress` (code written, behaviour not yet verified) · `Todo` · `Blocked`

## Lead — Core, scene, build, tools
| ID | Task | Acceptance criteria | Rubric | Status |
|---|---|---|---|---|
| L-1 | Core contract: `GameEvents`, `GameState`, `IDamageable`, `ScreenBounds`, ARCHITECTURE.md | All 4 devs compile against Core without asking for changes | Completeness | Done |
| L-2 | `SceneBuilder` (menu `MeoShip/Build Main Scene`): placeholder sprites, 4 prefabs (Platform, Boba, Dog, Bird), `Main.unity`, portrait, bundle id `com.cmcgameteam.meoshiptrasua` | One click produces the full scene as specified in the contract | Completeness | Done |
| L-3 | Batchmode compile check | Unity 6000.6.11f1 `-batchmode` reports 0 errors for all areas together | Completeness | Done |
| L-4 | Integration playtest | Full loop Menu → Play → die → Retry works; bugs filed to owners | Control / Physics | In progress |
| L-5 | Install iOS Build Support module + Xcode; team signing | iOS Build Support + Xcode 27.2 installed, license accepted | Completeness | Done |
| L-6 | First iPhone build (menu `MeoShip/Build iOS (Xcode project)` → xcodebuild, automatic signing, team via `-teamId` arg) | Game installs and opens on a real iPhone | Completeness / UI/UX | Done |
| L-7 | `BuildTools`: menu `MeoShip/Build macOS (test)` | macOS test build launches and plays | Completeness | Done |
| L-8 | `AutoPilot` smoke-test bot (`Scripts/Debug/AutoPilot.cs`, only with `-autoplay`, real keyboard input path) | 110 s unattended run ends with 0 errors in player log | Completeness | Done |
| L-9 | Fix AutoPilot screenshot index resetting after scene reload | Shots after Retry no longer overwrite earlier ones | Completeness | Todo |
| L-10 | Debug "reset best score" action | Test runs can clear PlayerPrefs `best_score` | Completeness | Todo |

L-4 note: automated macOS playtest passed (see daily log); manual Editor playtest and on-device playtest still to do.
L-6 note: running on iPhone 13 (free Personal Team). User playtest on device: touch, audio and notch layout OK; retuned build reinstalled.

## Dev A — Player (`Assets/_Game/Scripts/Player/`)
| ID | Task | Acceptance criteria | Rubric | Status |
|---|---|---|---|---|
| A-1 | `PlayerController` public API (`moveSpeed`, `jumpVelocity`, `Body`, `IsFalling`, `HighestY`) | SceneBuilder and World/Enemies code compile against it unchanged | Control | Done |
| A-2 | Steering: A/D, ←/→, hold left/right half of screen (touch + mouse) via Input System | Cat moves at `moveSpeed` with each of the 3 input methods | Control / UI/UX | Done |
| A-3 | `Bounce(multiplier)` sets `linearVelocity.y = jumpVelocity * m`, raises `PlayerJumped` | Landing on a platform bounces the cat upward | Control / Physics | Done |
| A-4 | Freeze until Playing, unfreeze + `Bounce(1f)` on entering Playing | Cat does not fall on the menu; first bounce when Play is pressed | Control | Done |
| A-5 | Screen-edge clamp (replaces screen wrap after playtest); `flipX` by direction | Cat stops at the screen edge, never leaves the screen; sprite faces movement | Control / UI/UX | Done |
| A-6 | `PlayerHealth`: `TakeDamage` (knockback, 1s invincibility, blink), `Kill`, `ResetHealth` | 3 hits → `PlayerDied` once; hits during blink ignored | Physics / Control | Done |
| A-7 | Fall death: `y < ScreenBounds.Bottom - 1` → `Kill()` | Falling below the camera ends the run | Physics | In progress |

A-2 note: keyboard verified by AutoPilot; touch steering smooth and jump feel OK on iPhone 13 (user playtest).
A-5 note: user found screen wrap illogical on device, so Dev A replaced it with a clamp the same day.

## Dev B — World (`Assets/_Game/Scripts/World/`)
| ID | Task | Acceptance criteria | Rubric | Status |
|---|---|---|---|---|
| B-1 | `Platform` with `PlatformEffector2D` one-way collider; bounce when falling/resting | Cat passes up through platforms and bounces on landing | Physics | Done |
| B-2 | Platform types: Normal, Moving (blue, ping-pong), Breakable (brown, bounce once) | All 3 types visible and behave correctly in a 2-minute run | Physics / Idea | Done |
| B-3 | `PlatformSpawner` with `ObjectPool`, `ResetSpawner()` (start platform at y = -3) | Endless platforms; object count stays flat over a 2-minute run | Physics / Completeness | Done |
| B-4 | Difficulty retune: gaps 2.3–3.0 (max reachable 3.0), 2.0–5.5 sideways offset (capped by jump reach), widths 1.4–2.0, 3 gentle onboarding platforms | With no input the cat stays on the start platform; with steering the bot reaches height ~130 | Control / Physics | Done |
| B-5 | Raise `PlatformSpawned(transform, width)` for every non-start platform | EnemySpawner receives events (dogs appear on platforms) | Completeness | Done |
| B-6 | `Collectible` (boba) trigger → `RaiseCollectiblePicked(value)`, deactivate, pooled | Picking a boba adds +50 score | Idea / Sound | Done |
| B-7 | `CameraFollow` (up only, `smooth`) | Camera never moves down; follows cat smoothly | UI/UX | In progress |

B-4 note: retuned after user said it was too easy (auto-bounce climbed without steering); bot: no input → height 1.2, steering → ~130. B-7 note: the climb implies it follows; "never moves down" not checked explicitly.

## Dev C — Enemies (`Assets/_Game/Scripts/Enemies/`)
| ID | Task | Acceptance criteria | Rubric | Status |
|---|---|---|---|---|
| C-1 | `EnemyBase`: kinematic RB + trigger; stomp vs. contact damage; `Despawn()` | Stomp from above kills + bounces; side touch deals 1 damage | Physics / Control | In progress |
| C-2 | `PatrolEnemy` (dog): `Init(platform, width)`, walks edge to edge, follows moving platform | Dog stays on its platform, including Moving ones | Control (AI) | Done |
| C-3 | `ChaserEnemy` (bird): sine bob, drifts toward player x within `detectRange` | Bird reacts only when the cat is within 6 units | Control (AI) | In progress |
| C-4 | `EnemySpawner`: `PlatformSpawned`, none below `startHeight`, chance grows with height, no dog on Breakable | No enemies in first 15 units; more enemies higher up | Control / Physics | In progress |
| C-5 | Pool enemies; despawn below `Bottom - 2`; unsubscribe in `OnDisable` | No leaked enemies or exceptions after Restart | Completeness | Done |

C-1/C-3 note: contact damage verified (HP loss); bird behaviour and bird stomp not yet seen in screenshots.

## Dev D — UI, flow, audio (`Assets/_Game/Scripts/UI/`, `Assets/_Game/Scripts/Audio/`)
| ID | Task | Acceptance criteria | Rubric | Status |
|---|---|---|---|---|
| D-1 | `GameManager`: `StartGame`, `GameOver` (on `PlayerDied`), `Restart` (reload → Playing) | Transitions raise `GameStateChanged`; Retry skips the menu | Completeness / Control | Done |
| D-2 | `ScoreManager`: `floor(HighestY)*10 + boba*50`, best in PlayerPrefs `best_score` | Best score survives closing and reopening the game | Completeness | Done |
| D-3 | `UIManager` builds Canvas (1080x1920, match 0.5) + EventSystem (`InputSystemUIInputModule`) | UI works with mouse and touch; scales on 9:16 and iPhone notch | UI/UX | Done |
| D-4 | Main menu: title, Play, best score, mute toggle | Play starts the run; mute persists (PlayerPrefs `muted`) | UI/UX | Done |
| D-5 | HUD: HP hearts/bar + live score | Hearts drop and flash on each hit; score updates while climbing | UI/UX | Done |
| D-6 | Game over screen: Score, Best, Retry, Menu | Both buttons work; best updates on a new record | UI/UX | Done |
| D-7 | `AudioManager`: procedural SFX (jump, pickup, hit, stomp, game over) + looping BGM | Each event plays its sound; BGM loops cleanly; mute silences all | Sound & effects | Done |

D-3/D-4 note: user confirmed UI is fine on iPhone 13, including the notch. A UI polish pass moves to Week 2.
D-7 note: audio plays on the device (Done for Week 1), but the user finds it generic; real audio assets in Week 2.

## Rubric coverage — exam minimum requirements
| Exam minimum requirement | Satisfied by | Verified? |
|---|---|---|
| Main menu + HP bar | D-3, D-4, D-5, D-6 | Yes (macOS + iPhone 13, notch OK) |
| Controllable character (move / jump / collide) | A-1..A-5, B-1 | Yes (keyboard + touch on iPhone) |
| Basic physics (gravity, collision, knockback) | A-3, A-6, A-7, B-1, B-2, C-1 | Yes |
| Sound (SFX + BGM) | D-7 (+ jump/pickup/stomp events from A-3, B-6, C-1) | Yes on device; sound quality to improve in Week 2 |
| Player interaction / enemy AI | C-1..C-4, B-6 | Dog + boba yes; bird pending |
| Runs on target device (Completeness) | L-2, L-3, L-5, L-6, L-7 | Yes: macOS + iPhone 13 (opens) |

## Risks & blockers
| Risk / blocker | Impact | Mitigation / owner |
|---|---|---|
| Free Personal Team builds expire after 7 days | App stops opening on the iPhone (e.g. before a demo) | Reinstall via BuildTools + xcodebuild within 7 days, and right before grading — Lead |
| Generic procedural audio | Lower Sound & effects score (10%) | Real audio assets in Week 2 |
| Placeholder art only (generated PNGs) | Lower UI/UX & Idea scores | Accepted for Week 1; real art in Week 2 |
| Test builds leave a best score in PlayerPrefs | Misleading Best on demo | L-10 reset action |
| Contract drift (devs renaming public APIs) | SceneBuilder / others fail to compile | L-3 compile check daily; API changes only via Lead |

## Carry over to Week 2
- Switch to URP 2D renderer (not set up yet; 2D lights, post-processing).
- Real art: cat, dog, bird, platforms, boba, backgrounds, UI skin.
- Real audio: replace procedural SFX/BGM (user: sounds generic) with real audio assets.
- UI polish pass (UI/UX is 25% of the grade).
- DOTween juice: squash/stretch on bounce, screen shake on hit, UI tweens, score pop-ups.
- Upgrade cards (pick 1 of 3 power-ups during a run) — main Idea score driver.
- Firebase (Analytics / leaderboard / Remote Config).
- Any Week 1 task not Done by 2026-12-14 (bird / stomp checks C-1, C-3, C-4; A-7; B-7).

## Daily log 2026-12-08
- Integration: all Dev A/B/C/D code written to contract; compiles with 0 errors in Unity 6000.6.11f1 batchmode.
- Lead: SceneBuilder, macOS BuildTools, and AutoPilot smoke-test bot done.
- Automated macOS playtest (110 s): the menu shows. After Play, the cat reached height ~120 in ~45 s. Verified: one-way,
  Moving and Breakable platforms; boba pickup (x10); patrol dogs; HP hearts drop and flash on hit. Death shows Game Over
  (Score/Best/Retry/Menu) and Retry goes straight into Playing. 0 errors/exceptions in the player log.
- Not verified: touch on a device, bird (ChaserEnemy) and bird stomp, audio quality, Vietnamese title on iOS.
- New issues: AutoPilot screenshot index resets after reload (L-9, minor); test runs leave a best score (L-10);
  URP still pending (Week 2).
- 2026-12-08 — first build running on iPhone 13 (iOS Build Support + Xcode 27.2 installed; free Personal Team signing).
- 2026-12-08 — iPhone 13 user playtest: touch, audio, UI/notch OK. It felt too easy and screen wrap felt illogical, so the same day the wrap was replaced with an edge clamp (A-5) and the platforms were retuned (B-4). The retuned build was reinstalled and launched on the iPhone.
