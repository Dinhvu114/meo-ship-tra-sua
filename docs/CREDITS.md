# Credits

## Audio

All sounds and music are **CC0 1.0 (public domain)**: <https://creativecommons.org/publicdomain/zero/1.0/>.
No attribution is required, but we list every source here.

Files live in `Assets/_Game/Resources/Audio/` and are loaded by `AudioManager` with `Resources.Load`.
Sound effects were trimmed, converted to mono WAV and loudness-normalized with `ffmpeg`. The music file is unchanged.

| File | Used for | Original file | Pack / source | Author | License |
|---|---|---|---|---|---|
| `jump.wav` | Cat bounces on a platform | `Audio/phaseJump1.ogg` (trimmed to 0.35 s) | [Digital Audio](https://kenney.nl/assets/digital-audio) | Kenney (kenney.nl) | CC0 |
| `pickup.wav` | Boba cup collected | `Audio/confirmation_001.ogg` | [Interface Sounds](https://kenney.nl/assets/interface-sounds) | Kenney (kenney.nl) | CC0 |
| `stomp.wav` | Enemy stomped | `Audio/drop_002.ogg` | [Interface Sounds](https://kenney.nl/assets/interface-sounds) | Kenney (kenney.nl) | CC0 |
| `hit.wav` | Cat loses a heart | `Audio/impactPunch_medium_000.ogg` | [Impact Sounds](https://kenney.nl/assets/impact-sounds) | Kenney (kenney.nl) | CC0 |
| `gameover.wav` | Game Over jingle | `Audio/Pizzicato jingles/jingles_PIZZI01.ogg` | [Music Jingles](https://kenney.nl/assets/music-jingles) | Kenney (kenney.nl) | CC0 |
| `click.wav` | Upgrade card picked | `Audio/select_001.ogg` | [Interface Sounds](https://kenney.nl/assets/interface-sounds) | Kenney (kenney.nl) | CC0 |
| `bgm.ogg` | Background music (loop) | `flowerbed_fields.ogg` | [Flowerbed Fields [Loop]](https://opengameart.org/content/flowerbed-fields-loop) (OpenGameArt) | Zane Little Music | CC0 |

## Fonts

Both fonts of the game have every Vietnamese letter.

| File | Used for | Source | Author | License |
|---|---|---|---|---|
| `Phudu-Black.ttf` | Titles, buttons and big numbers | [Phudu](https://fonts.google.com/specimen/Phudu) (Google Fonts) | The Phudu Project Authors | SIL Open Font License 1.1 ([copy](../Assets/_Game/Resources/Fonts/Phudu-OFL.txt)) |
| `BeVietnamPro-SemiBold.ttf` | All other text | [Be Vietnam Pro](https://fonts.google.com/specimen/Be+Vietnam+Pro) (Google Fonts) | The Be Vietnam Pro Project Authors | SIL Open Font License 1.1 ([copy](../Assets/_Game/Resources/Fonts/BeVietnamPro-OFL.txt)) |
| `ArtSource/fonts/Baloo2-ExtraBold.ttf` | App Store pictures only, not in the game | [Baloo 2](https://fonts.google.com/specimen/Baloo+2) (Google Fonts) | Ek Type | SIL Open Font License 1.1 ([copy](../ArtSource/fonts/Baloo2-OFL.txt)) |

## Pictures

Every picture in the game is drawn as SVG in code in `ArtSource/art/`. Nothing is taken from other games or asset packs.
