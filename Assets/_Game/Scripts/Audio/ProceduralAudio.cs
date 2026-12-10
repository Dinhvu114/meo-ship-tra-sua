using UnityEngine;

namespace MeoShip.Audio
{
    /// <summary>
    /// Generates placeholder sound effects and music in code with AudioClip.Create (44100 Hz, mono).
    /// HOW: we fill a float[] buffer with samples in [-1, 1] (sine / triangle waves, noise),
    /// shape the volume with an envelope (fade in/out), then copy the buffer into an AudioClip.
    /// </summary>
    public static class ProceduralAudio
    {
        public const int SampleRate = 44100;

        // Fixed seed so the noise sounds the same every run.
        private static readonly System.Random Rng = new System.Random(1234);

        // =====================================================================
        //  Sound effects
        // =====================================================================

        /// <summary>Jump: short chirp whose pitch rises from 420 Hz to 900 Hz.</summary>
        public static AudioClip CreateJump()
        {
            float[] data = Buffer(0.15f);
            Sweep(data, 0, data.Length, 420f, 900f, 0.5f);
            return ToClip("sfx_jump", data);
        }

        /// <summary>Pickup: two quick bright tones (B5 then E6), like a "bling".</summary>
        public static AudioClip CreatePickup()
        {
            float[] data = Buffer(0.28f);
            AddTone(data, 0.00f, 0.08f, 987.8f, 0.45f, Wave.Sine);
            AddTone(data, 0.07f, 0.21f, 1318.5f, 0.45f, Wave.Sine);
            return ToClip("sfx_pickup", data);
        }

        /// <summary>Hit: a burst of white noise plus a low 110 Hz tone, both fading out fast.</summary>
        public static AudioClip CreateHit()
        {
            float[] data = Buffer(0.28f);
            for (int i = 0; i < data.Length; i++)
            {
                float t = (float)i / SampleRate;
                float noise = (float)(Rng.NextDouble() * 2.0 - 1.0) * Mathf.Exp(-t * 18f);
                float low = Mathf.Sin(2f * Mathf.PI * 110f * t) * Mathf.Exp(-t * 8f);
                data[i] = 0.45f * noise + 0.5f * low;
            }
            FadeEdges(data);
            return ToClip("sfx_hit", data);
        }

        /// <summary>Stomp: a "thump" — pitch drops quickly from 180 Hz to 55 Hz, with a tiny noise click at the start.</summary>
        public static AudioClip CreateStomp()
        {
            float[] data = Buffer(0.2f);
            Sweep(data, 0, data.Length, 180f, 55f, 0.8f);
            int clickLength = SampleRate / 100; // 10 ms
            for (int i = 0; i < clickLength && i < data.Length; i++)
                data[i] += (float)(Rng.NextDouble() * 2.0 - 1.0) * 0.3f * (1f - (float)i / clickLength);
            return ToClip("sfx_stomp", data);
        }

        /// <summary>Game over: four descending notes (G4, E4, C4, G3) — a little "wah wah".</summary>
        public static AudioClip CreateGameOver()
        {
            float[] notes = { Midi(67), Midi(64), Midi(60), Midi(55) };
            const float step = 0.22f;
            float[] data = Buffer(step * notes.Length + 0.3f);
            for (int n = 0; n < notes.Length; n++)
            {
                float length = n == notes.Length - 1 ? 0.5f : step;
                AddTone(data, n * step, length, notes[n], 0.45f, Wave.Triangle);
            }
            return ToClip("sfx_gameover", data);
        }

        // =====================================================================
        //  Music
        // =====================================================================

        /// <summary>
        /// Cozy looping BGM: 4 bars at 120 BPM = exactly 8 seconds.
        /// Melody = C major pentatonic (C D E G A) in eighth notes, triangle wave.
        /// Bass = soft sine following the chords C – Am – F – G (root, then fifth, each a half note).
        /// The buffer length is exactly 4 bars, so it loops seamlessly.
        /// </summary>
        public static AudioClip CreateBgm()
        {
            const float bpm = 120f;
            const float beat = 60f / bpm;     // 0.5 s
            const float eighth = beat / 2f;   // 0.25 s
            const int bars = 4;

            float[] data = Buffer(bars * 4 * beat); // 8 s

            // MIDI notes, -1 = rest. 8 eighth notes per bar.
            int[] melody =
            {
                72, 76, 79, 76, 81, 79, 76, -1,   // bar 1 (C)
                76, 79, 81, 84, 81, 79, 76, 74,   // bar 2 (Am)
                72, 74, 76, 79, 76, 74, 72, 69,   // bar 3 (F)
                67, 69, 72, 74, 76, 74, 72, -1,   // bar 4 (G)
            };
            for (int i = 0; i < melody.Length; i++)
            {
                if (melody[i] < 0) continue;
                AddTone(data, i * eighth, eighth * 0.9f, Midi(melody[i]), 0.22f, Wave.Triangle);
            }

            // Bass roots per bar (MIDI): C3=48, A2=45, F2=41, G2=43.
            int[] bassRoots = { 48, 45, 41, 43 };
            for (int bar = 0; bar < bars; bar++)
            {
                float barStart = bar * 4 * beat;
                AddTone(data, barStart, 2 * beat * 0.95f, Midi(bassRoots[bar]), 0.28f, Wave.Sine);
                AddTone(data, barStart + 2 * beat, 2 * beat * 0.95f, Midi(bassRoots[bar] + 7), 0.22f, Wave.Sine);
            }

            Normalize(data, 0.6f);
            return ToClip("bgm_cozy", data);
        }

        // =====================================================================
        //  Building blocks
        // =====================================================================

        private enum Wave { Sine, Triangle }

        /// <summary>Empty buffer for a given duration in seconds.</summary>
        private static float[] Buffer(float seconds)
        {
            return new float[Mathf.CeilToInt(seconds * SampleRate)];
        }

        /// <summary>Converts a MIDI note number to a frequency (A4 = 69 = 440 Hz).</summary>
        private static float Midi(int note)
        {
            return 440f * Mathf.Pow(2f, (note - 69) / 12f);
        }

        /// <summary>One oscillator sample for a phase in cycles (0..1 = one period).</summary>
        private static float Oscillator(Wave wave, float phase)
        {
            if (wave == Wave.Sine) return Mathf.Sin(2f * Mathf.PI * phase);
            float frac = phase - Mathf.Floor(phase);
            return 4f * Mathf.Abs(frac - 0.5f) - 1f; // triangle: softer than square, brighter than sine
        }

        /// <summary>
        /// Adds (mixes) a note into the buffer. Envelope: 5 ms fade-in, then exponential decay,
        /// plus a 10 ms fade-out at the end so there are no clicks.
        /// </summary>
        private static void AddTone(float[] data, float startTime, float duration, float frequency, float volume, Wave wave)
        {
            int start = Mathf.RoundToInt(startTime * SampleRate);
            int length = Mathf.RoundToInt(duration * SampleRate);
            int attack = SampleRate / 200;   // 5 ms
            int release = SampleRate / 100;  // 10 ms

            for (int i = 0; i < length; i++)
            {
                int index = start + i;
                if (index >= data.Length) break;

                float t = (float)i / SampleRate;
                float env = Mathf.Exp(-t * 3f / Mathf.Max(duration, 0.01f)); // decays to ~5% at the end
                if (i < attack) env *= (float)i / attack;
                if (i > length - release) env *= (float)(length - i) / release;

                data[index] += Oscillator(wave, frequency * t) * env * volume;
            }
        }

        /// <summary>
        /// Writes a sine whose pitch glides from fromHz to toHz. The phase is accumulated sample by sample
        /// (phase += freq / sampleRate) so the glide is smooth. Volume decays linearly to 0.
        /// </summary>
        private static void Sweep(float[] data, int start, int length, float fromHz, float toHz, float volume)
        {
            float phase = 0f;
            for (int i = 0; i < length && start + i < data.Length; i++)
            {
                float k = (float)i / length;              // 0 → 1 over the sweep
                float freq = Mathf.Lerp(fromHz, toHz, k);
                phase += freq / SampleRate;
                float env = (1f - k) * Mathf.Min(1f, i / (SampleRate * 0.005f));
                data[start + i] += Mathf.Sin(2f * Mathf.PI * phase) * env * volume;
            }
        }

        /// <summary>Short fade at both ends to avoid pops.</summary>
        private static void FadeEdges(float[] data)
        {
            int fade = Mathf.Min(SampleRate / 200, data.Length / 2);
            for (int i = 0; i < fade; i++)
            {
                float k = (float)i / fade;
                data[i] *= k;
                data[data.Length - 1 - i] *= k;
            }
        }

        /// <summary>Scales the buffer so its loudest sample equals peak (prevents clipping when notes overlap).</summary>
        private static void Normalize(float[] data, float peak)
        {
            float max = 0f;
            for (int i = 0; i < data.Length; i++) max = Mathf.Max(max, Mathf.Abs(data[i]));
            if (max <= 0f) return;
            float gain = peak / max;
            for (int i = 0; i < data.Length; i++) data[i] *= gain;
        }

        /// <summary>Copies the samples into a new mono AudioClip.</summary>
        private static AudioClip ToClip(string name, float[] data)
        {
            for (int i = 0; i < data.Length; i++) data[i] = Mathf.Clamp(data[i], -1f, 1f);
            AudioClip clip = AudioClip.Create(name, data.Length, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
