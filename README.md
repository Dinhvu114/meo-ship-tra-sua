# Mèo Ship Trà Sữa

A 2D endless vertical jumper for iOS, made with Unity 6. A cat bounces up the rooftops of a Vietnamese street to deliver bubble tea, dodging dogs and birds.

Final project for the Game Programming course (SOFT4004), CMC University.

| Menu | Gameplay | Upgrade cards | Game Over | Leaderboard |
|:---:|:---:|:---:|:---:|:---:|
| <img src="docs/screenshots/1_menu.png" width="200" alt="Menu"> | <img src="docs/screenshots/2_gameplay.png" width="200" alt="Gameplay"> | <img src="docs/screenshots/3_cards.png" width="200" alt="Upgrade cards"> | <img src="docs/screenshots/4_gameover.png" width="200" alt="Game Over"> | <img src="docs/screenshots/10_leaderboard.png" width="200" alt="Leaderboard with a sample list"> |

- **Engine:** Unity `6000.6.11f1` (Unity 6), C#, Input System, uGUI
- **Platform:** iOS (iPhone), portrait
- **Docs:** [Game scope](docs/SCOPE.md) · [Architecture contract](docs/ARCHITECTURE.md) · [Task board](docs/TASKS.md) · [Playtest plan](docs/PLAYTEST.md) · [Playtest #2](docs/PLAYTEST2.md) · [TestFlight](docs/TESTFLIGHT.md) · [Oral exam questions](docs/QA.md) · [App Store draft (ASO)](docs/ASO.md) · [Marketing plan](docs/MARKETING.md) · [Business plan](docs/BUSINESS.md) · [Icon concepts](docs/aso/icon-concepts.html)
- **Credits:** [Audio (all CC0), fonts and pictures](docs/CREDITS.md)

---

## 1. Getting started

### What you need

| Tool | Notes |
|---|---|
| [Unity Hub](https://unity.com/download) | Sign in with a free Unity account (Personal license) |
| Unity `6000.6.11f1` | Install from Unity Hub. Add the **iOS Build Support** module |
| [Git](https://git-scm.com/) | macOS: run `xcode-select --install` |
| [GitHub CLI](https://cli.github.com/) (optional) | Makes login and pull requests easier: `gh auth login` |
| Xcode (Mac only) | Only needed to run the game on an iPhone |
| CocoaPods (Mac only) | Needed by Firebase for the iPhone build: `brew install cocoapods` |

### Clone and open the project

```bash
git clone https://github.com/Dinhvu114/meo-ship-tra-sua.git
cd meo-ship-tra-sua
```

1. Open **Unity Hub** → **Add** → **Add project from disk** → pick the `meo-ship-tra-sua` folder.
2. Open it with Unity `6000.6.11f1`. The first open takes a few minutes (Unity rebuilds the `Library/` folder).
3. Open `Assets/_Game/Scenes/Main.unity` and press **Play**.
   - Steer with **A/D** or **←/→**, or click and hold the left/right half of the Game view.

### Project menu (`MeoShip` in the Unity menu bar)

| Menu item | What it does |
|---|---|
| **Build Main Scene** | Regenerates the placeholder sprites, prefabs and `Main.unity` from code |
| **Build macOS (test)** | Builds a desktop test version to `Builds/Mac/` |
| **Build iOS (Xcode project)** | Exports an Xcode project to `Builds/iOS/` |

### Test bot (Mac)

The bot plays by itself and writes the results to a log: errors, FPS, memory, platform widths and a two-thumb steering test. Build the Mac version first (**MeoShip → Build macOS (test)**), then run from the repo folder:

```bash
Builds/Mac/MeoShip.app/Contents/MacOS/Catship -autoplay -autoplaySeconds 60 -touchTest -logFile "$PWD/Builds/bot.log"
grep AutoPilot Builds/bot.log
```

To run it on an iPhone, see [Playtest #2](docs/PLAYTEST2.md).

The bot never writes to the real leaderboard, also not on an iPhone: it gets a made-up list and its own best score. To test the leaderboard with real web requests,
start the emulator ([firebase/README.md](firebase/README.md)) and add `-leaderboardEmulator -leaderboardTest online`.
Run the same command with the emulator stopped and `-leaderboardTest offline` to see the game without a network. Then: `grep LeaderboardBot Builds/bot.log`.

### Edit-mode tests

**Window → General → Test Runner → EditMode → Run All** in Unity. They cover the leaderboard logic: ranks, scores waiting to be sent, nicknames, server answers.

### Run on your iPhone

1. In Xcode: **Settings → Accounts → +** and sign in with your Apple ID (free is fine).
2. Put the Firebase config file in place (see *Firebase* below), export the Xcode project (**MeoShip → Build iOS**), then open `Builds/iOS/Unity-iPhone.xcworkspace` (the **workspace**, not the `.xcodeproj`: Firebase comes in through CocoaPods).
3. Select the **Unity-iPhone** target → **Signing & Capabilities** → tick **Automatically manage signing** → pick your **Personal Team**.
4. Plug in your iPhone, tap **Trust**, turn on **Settings → Privacy & Security → Developer Mode**, then press **▶ Run** in Xcode.
5. First launch only: on the iPhone, **Settings → General → VPN & Device Management** → trust your Apple ID.

> Apps signed with a free Apple ID stop opening after 7 days. Run them again from Xcode to reinstall.

### Firebase (Crashlytics, Analytics, leaderboard)

The game sends crash reports and a few play events (`game_start`, `game_over`, `upgrade_picked`) to the Firebase project **catship-team**. It is only on in iPhone builds; the Editor and the Mac test build skip it.
The online leaderboard is in the same project (Cloud Firestore). The Editor and the Mac test build show a made-up list instead. Rules and tests: [firebase/README.md](firebase/README.md).

1. Ask the team to add your Google account to the Firebase project, then in the [Firebase console](https://console.firebase.google.com/) open **Catship → Project settings → Your apps → Catship iOS** and download **GoogleService-Info.plist**.
2. Copy it to `Assets/GoogleService-Info.plist`. It is git-ignored on purpose (the repo is public), so never commit it.
3. Install CocoaPods once (`brew install cocoapods`). The iOS export runs `pod install` by itself.

Code: `Assets/_Game/Scripts/Analytics/FirebaseService.cs`, leaderboard in `Assets/_Game/Scripts/Online/`. The Firebase desktop and Android native files are git-ignored too (too big, not needed for iOS).
> Never commit your own Apple Team ID: each teammate signs with their own.

---

## 2. Project structure

```
Assets/_Game/
  Scripts/
    Core/      shared events and interfaces   (Lead)
    Player/    cat movement, input, health     (Dev A)
    World/     platforms, spawner, camera      (Dev B)
    Enemies/   dog, bird AI, enemy spawner     (Dev C)
    UI/        game flow, score, screens       (Dev D)
    Online/    leaderboard: queue, ranks, web  (Dev D)
    Audio/     sound effects and music         (Dev D)
    Debug/     AutoPilot smoke-test bot        (Lead)
  Tests/       edit-mode tests                 (Lead)
  Editor/      SceneBuilder, BuildTools        (Lead)
  Art/ Prefabs/ Scenes/                        generated by SceneBuilder
ArtSource/     every picture as SVG in code; export.sh writes the PNGs of the game
docs/          scope, architecture, task board, screenshots
firebase/      leaderboard security rules and their tests
tools/         testflight.sh: build the TestFlight package (.xcarchive and .ipa)
```

**Folder ownership rule:** each person only edits their own folder. Need a change in someone else's folder? Ask the owner. This avoids most merge conflicts.

---

## 3. Git workflow

### The golden rules

1. **Never push directly to `main`.** `main` must always open and play without errors.
2. **One task = one branch = one pull request (PR).**
3. **Pull before you start, commit small, push often.**
4. **Someone else reviews your PR before it is merged.**

### The everyday loop

```bash
# 1. Get the latest main
git switch main
git pull

# 2. Create a branch for your task
git switch -c feature/upgrade-cards

# 3. Work in Unity... then check what changed
git status
git diff

# 4. Save a small step (a "commit")
git add Assets/_Game/Scripts/Player
git commit -m "Add double-jump upgrade card"

# 5. Upload your branch to GitHub
git push -u origin feature/upgrade-cards      # first push of this branch
git push                                      # later pushes

# 6. Open a pull request
gh pr create --fill                           # or use the "Compare & pull request" button on GitHub
```

### Branch names

| Prefix | Use for | Example |
|---|---|---|
| `feature/` | new gameplay or screens | `feature/upgrade-cards` |
| `fix/` | bug fixes | `fix/cat-stuck-on-wall` |
| `art/` | sprites, audio, fonts | `art/real-cat-sprite` |
| `docs/` | README, report, task board | `docs/week2-tasks` |

### Commit messages

- Write in English, start with a verb: `Add…`, `Fix…`, `Update…`, `Remove…`.
- One idea per commit. `Fix enemy not despawning below camera` is good. `update` or `stuff` is not.
- Commit often: a commit is a save point you can go back to.

### Keep your branch up to date

While you work, `main` keeps moving. Bring the new changes into your branch at least once a day:

```bash
git switch main
git pull
git switch feature/upgrade-cards
git merge main
```

### Review and merge a pull request

1. On GitHub, open the PR → **Files changed** → read the code, leave comments.
2. The author fixes the comments with new commits on the same branch (`git push` updates the PR).
3. Before merging, the author opens the project and checks the game still runs.
4. Click **Merge pull request** → **Create a merge commit** (not squash).
5. Delete the branch on GitHub, then clean up locally:

```bash
git switch main
git pull
git branch -d feature/upgrade-cards
```

### Fixing a merge conflict

A conflict means two people changed the same lines. Git marks them like this:

```
<<<<<<< HEAD
public float jumpVelocity = 14f;
=======
public float jumpVelocity = 15f;
>>>>>>> main
```

1. Keep the right version (or combine both), and delete the `<<<<<<<`, `=======`, `>>>>>>>` lines.
2. Save, then:

```bash
git add <file>
git commit
```

3. Open Unity and check the game still plays before pushing.

**Conflicts in `.unity` or `.prefab` files** are hard to fix by hand. Instead:
- Take one side: `git checkout --theirs <file>` (main's version) or `git checkout --ours <file>` (your version), then redo your small change in Unity.
- Or regenerate it: **MeoShip → Build Main Scene**.
- Best: agree in the group chat who edits the scene before you start.

### Undo mistakes

| Situation | Command |
|---|---|
| Throw away changes to one file (not committed yet) | `git restore <file>` |
| Unstage a file you added by mistake | `git restore --staged <file>` |
| Fix the message of your last commit (not pushed yet) | `git commit --amend` |
| Undo a commit that is already pushed | `git revert <commit-id>` (creates a new commit that undoes it) |
| See the history | `git log --oneline --graph` |

Never use `git push --force` on `main`.

---

## 4. Unity + Git tips

- **Always commit the `.meta` file together with its asset.** Unity uses `.meta` files to link assets. A missing `.meta` breaks references in scenes and prefabs.
- **Don't commit** `Library/`, `Temp/`, `Logs/`, `UserSettings/` or `Builds/`. `.gitignore` already skips them.
- **Close Unity before** `git pull`, `git switch` or `git merge` when scenes or prefabs change. Then reopen it.
- **Only one person edits `Main.unity` at a time.** Prefer changing code or prefabs over the scene.
- **Big files** (music, large textures over ~50 MB) should not go in normal Git. Ask the Lead before adding them.

---

## 5. Team

| Role | Area |
|---|---|
| Lead | Core contract, scene builder, builds, reviews |
| Dev A | Player |
| Dev B | World |
| Dev C | Enemies |
| Dev D | UI, game flow, audio |

See [docs/TASKS.md](docs/TASKS.md) for who is doing what this week.
