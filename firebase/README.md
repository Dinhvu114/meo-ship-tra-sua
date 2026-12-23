# Leaderboard database

The online leaderboard lives in Cloud Firestore, project **catship-team**, free Spark plan.
How it works: [docs/ARCHITECTURE.md](../docs/ARCHITECTURE.md#week-3-online-leaderboard-meoshiponline).

| File | What it is |
|---|---|
| `firestore.rules` | Security rules: who may read and write what |
| `rules.test.mjs` | Tests of the rules, sending the same web requests as the game |
| `firebase.json` | Settings of the emulator |

## Test the rules on your computer

The emulator is a copy of Firebase that runs on your computer. Nothing reaches the real list.
It needs [Node.js](https://nodejs.org/) 22 or newer and Java 25 or newer.

```bash
cd firebase
npx firebase-tools emulators:exec --project demo-catship --only auth,firestore "node --test"
```

Play against it with the Mac test build: start the emulator in one Terminal window, then the game in another.

```bash
npx firebase-tools emulators:start --project demo-catship --only auth,firestore
```

```bash
Builds/Mac/MeoShip.app/Contents/MacOS/Catship -leaderboardEmulator
```

## Publish the rules

Changing `firestore.rules` in Git changes nothing online. After the pull request is merged:
[Firebase console](https://console.firebase.google.com/) → **Catship** → **Firestore** → **Rules** → paste the file → **Publish**.

## Settings in the Firebase console

Set by hand on 2026-12-23. Git does not know about them, so update this table when one of them changes.

| Where | Setting |
|---|---|
| **Firestore** | One database, `(default)`, Standard edition, in `asia-southeast1` (Singapore; the location cannot be changed later). No backups: they need the paid plan |
| **Firestore** → **Rules** | The content of `firestore.rules` |
| **Authentication** → **Sign-in method** | Only **Anonymous** is on. Keep its **automatic clean-up off**: it deletes accounts older than 30 days, and a player whose account is gone gets a second row |

## Remove a row or block a player

- Bad nickname or impossible score: **Firestore** → **Data** → `scores` → the document → **Delete document**.
  The phone still has its score, so the row comes back if the account sends a new best score or nickname.
- Block an account for good: **Authentication** → **Users** → find the id (the document id) → **Disable account**, then delete the row.
