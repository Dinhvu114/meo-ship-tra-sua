using UnityEngine;
using MeoShip.Core;

namespace MeoShip.Audio
{
    /// <summary>
    /// Plays SFX and BGM in response to GameEvents.
    /// Clips are loaded from Resources/Audio (CC0 files, see docs/CREDITS.md);
    /// if a file is missing, the procedurally generated clip is used instead.
    /// Two AudioSources: one for one-shot sound effects, one for the looping music.
    /// Mute state is saved in PlayerPrefs ("muted").
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        private const string MutedKey = "muted";

        [Range(0f, 1f)] [SerializeField] private float sfxVolume = 0.8f;
        [Range(0f, 1f)] [SerializeField] private float musicVolume = 0.35f;

        /// <summary>True when all sound is muted (menu toggle).</summary>
        public bool IsMuted { get; private set; }

        private AudioSource sfxSource;
        private AudioSource musicSource;

        private AudioClip jumpClip, pickupClip, hitClip, stompClip, gameOverClip, clickClip, bgmClip;

        private int lastHp = -1; // -1 = no health event received yet

        private void Awake()
        {
            // Two sources on this object: SFX (one-shots) and music (loop).
            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.playOnAwake = false;
            sfxSource.volume = sfxVolume;

            musicSource = gameObject.AddComponent<AudioSource>();
            musicSource.playOnAwake = false;
            musicSource.loop = true;
            musicSource.volume = musicVolume;

            // Load every clip once at startup (file first, generated clip as fallback).
            jumpClip = LoadClip("jump", ProceduralAudio.CreateJump);
            pickupClip = LoadClip("pickup", ProceduralAudio.CreatePickup);
            hitClip = LoadClip("hit", ProceduralAudio.CreateHit);
            stompClip = LoadClip("stomp", ProceduralAudio.CreateStomp);
            gameOverClip = LoadClip("gameover", ProceduralAudio.CreateGameOver);
            clickClip = LoadClip("click", null); // no generated version: silent if missing
            bgmClip = LoadClip("bgm", ProceduralAudio.CreateBgm);
            musicSource.clip = bgmClip;

            SetMuted(PlayerPrefs.GetInt(MutedKey, 0) == 1);
        }

        private void OnEnable()
        {
            GameEvents.PlayerJumped += OnPlayerJumped;
            GameEvents.CollectiblePicked += OnCollectiblePicked;
            GameEvents.PlayerHealthChanged += OnHealthChanged;
            GameEvents.EnemyStomped += OnEnemyStomped;
            GameEvents.GameStateChanged += OnGameStateChanged;
            Upgrades.Picked += OnUpgradePicked;
        }

        private void OnDisable()
        {
            GameEvents.PlayerJumped -= OnPlayerJumped;
            GameEvents.CollectiblePicked -= OnCollectiblePicked;
            GameEvents.PlayerHealthChanged -= OnHealthChanged;
            GameEvents.EnemyStomped -= OnEnemyStomped;
            GameEvents.GameStateChanged -= OnGameStateChanged;
            Upgrades.Picked -= OnUpgradePicked;
        }

        /// <summary>Mutes/unmutes both sources and remembers the choice in PlayerPrefs.</summary>
        public void SetMuted(bool muted)
        {
            IsMuted = muted;
            sfxSource.mute = muted;
            musicSource.mute = muted;
            PlayerPrefs.SetInt(MutedKey, muted ? 1 : 0);
            PlayerPrefs.Save();
        }

        /// <summary>Loads Resources/Audio/&lt;name&gt;; falls back to the generated clip when the file is missing.</summary>
        private static AudioClip LoadClip(string name, System.Func<AudioClip> fallback)
        {
            AudioClip clip = Resources.Load<AudioClip>("Audio/" + name);
            if (clip != null) return clip;
            return fallback != null ? fallback() : null;
        }

        // ---- Event handlers ----

        private void OnPlayerJumped() => PlaySfx(jumpClip, 0.6f);

        private void OnCollectiblePicked(int value) => PlaySfx(pickupClip);

        private void OnEnemyStomped(Vector3 position) => PlaySfx(stompClip);

        /// <summary>Soft UI click when the player picks an upgrade card.</summary>
        private void OnUpgradePicked(UpgradeType type, int level) => PlaySfx(clickClip);

        /// <summary>Plays the hit sound only when HP goes DOWN (not on heal/reset).</summary>
        private void OnHealthChanged(int currentHp, int maxHp)
        {
            bool damaged = lastHp >= 0 ? currentHp < lastHp : currentHp < maxHp;
            lastHp = currentHp;
            if (damaged) PlaySfx(hitClip);
        }

        /// <summary>Music runs in Menu and Playing; Game Over stops it and plays the sad jingle.</summary>
        private void OnGameStateChanged(GameState state)
        {
            if (state == GameState.GameOver)
            {
                musicSource.Stop();
                PlaySfx(gameOverClip);
            }
            else if (!musicSource.isPlaying)
            {
                musicSource.Play();
            }
        }

        private void PlaySfx(AudioClip clip, float volumeScale = 1f)
        {
            if (clip != null) sfxSource.PlayOneShot(clip, volumeScale);
        }
    }
}
