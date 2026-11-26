using System;
using System.Collections.Generic;
using UnityEngine;

namespace SunnyFarm
{
    /// <summary>
    /// All audio is synthesized at runtime (no licensed sound files).
    /// </summary>
    public static class Sound
    {
        const int Rate = 44100;
        static AudioSource sfx;
        static AudioSource ambient;
        static readonly Dictionary<string, AudioClip> Clips = new Dictionary<string, AudioClip>();
        static bool muted;
        static bool ambientStarted;

        public static void Init(bool startMuted)
        {
            if (sfx != null) { SetMuted(startMuted); return; }

            var go = new GameObject("Sound");
            UnityEngine.Object.DontDestroyOnLoad(go);
            sfx = go.AddComponent<AudioSource>();
            sfx.playOnAwake = false;
            sfx.spatialBlend = 0f;
            sfx.volume = 0.7f;

            ambient = go.AddComponent<AudioSource>();
            ambient.playOnAwake = false;
            ambient.spatialBlend = 0f;
            ambient.loop = true;
            ambient.volume = 0.13f;

            muted = startMuted;
            sfx.mute = muted;
            ambient.mute = muted;
        }

        public static bool Muted { get { return muted; } }

        public static void SetMuted(bool m)
        {
            muted = m;
            if (sfx != null) sfx.mute = m;
            if (ambient != null) ambient.mute = m;
        }

        public static void StartAmbient()
        {
            if (ambient == null || ambientStarted) return;
            ambientStarted = true;
            if (ambient.clip == null) ambient.clip = BuildAmbient();
            ambient.Play();
        }

        public static void Play(string id, float volume = 1f)
        {
            if (muted) return;
            StartAmbient();
            if (sfx == null) return;
            AudioClip clip;
            if (!Clips.TryGetValue(id, out clip) || clip == null)
            {
                clip = BuildSfx(id);
                if (clip == null) return;
                Clips[id] = clip;
            }
            sfx.PlayOneShot(clip, volume);
        }

        static AudioClip BuildSfx(string id)
        {
            float[] data;
            switch (id)
            {
                case "click": data = Blip(0.055f, 720f, 0.20f, 48f); break;
                case "plant": data = PlantSfx(); break;
                case "harvest": data = Notes(new[] { 523.25f, 659.25f, 783.99f }, 0.10f, 0.30f, 26f); break;
                case "coin": data = CoinSfx(); break;
                case "feed": data = Blip(0.12f, 320f, 0.26f, 22f); break;
                case "collect": data = CollectSfx(); break;
                case "craft": data = Notes(new[] { 440f, 554.37f, 659.25f }, 0.11f, 0.28f, 18f); break;
                case "order": data = Notes(new[] { 392f, 523.25f, 659.25f, 783.99f }, 0.13f, 0.55f, 10f); break;
                case "level": data = Notes(new[] { 523.25f, 659.25f, 783.99f, 1046.5f }, 0.14f, 0.8f, 7f); break;
                case "gem": data = GemSfx(); break;
                case "error": data = ErrorSfx(); break;
                case "open": data = Blip(0.09f, 520f, 0.16f, 28f); break;
                case "close": data = Blip(0.07f, 380f, 0.14f, 32f); break;
                default: data = Blip(0.08f, 600f, 0.18f, 30f); break;
            }
            if (data == null || data.Length == 0) return null;
            var clip = AudioClip.Create("sfx_" + id, data.Length, 1, Rate, false);
            clip.SetData(data, 0);
            return clip;
        }

        static float[] Blip(float dur, float freq, float amp, float decay)
        {
            int n = Mathf.CeilToInt(dur * Rate);
            var d = new float[n];
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)Rate;
                float env = Mathf.Min(1f, t / 0.006f) * Mathf.Exp(-decay * t);
                d[i] = Mathf.Sin(2f * Mathf.PI * freq * t) * env * amp;
                d[i] += Mathf.Sin(2f * Mathf.PI * freq * 2f * t) * env * amp * 0.25f;
            }
            return d;
        }

        static float[] PlantSfx()
        {
            int n = Mathf.CeilToInt(0.24f * Rate);
            var d = new float[n];
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)Rate;
                float sweep = Mathf.Lerp(220f, 90f, Mathf.Clamp01(t / 0.16f));
                float env = Mathf.Exp(-16f * t) * Mathf.Min(1f, t / 0.004f);
                d[i] = Mathf.Sin(2f * Mathf.PI * sweep * t) * env * 0.35f;
            }
            return d;
        }

        static float[] CoinSfx()
        {
            int n = Mathf.CeilToInt(0.30f * Rate);
            var d = new float[n];
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)Rate;
                float env = Mathf.Exp(-11f * t) * Mathf.Min(1f, t / 0.003f);
                d[i] = Mathf.Sin(2f * Mathf.PI * 1180f * t) * env * 0.20f;
                d[i] += Mathf.Sin(2f * Mathf.PI * 1620f * t) * env * 0.14f;
                d[i] += Mathf.Sin(2f * Mathf.PI * 2360f * t) * env * 0.06f;
            }
            return d;
        }

        static float[] CollectSfx()
        {
            int n = Mathf.CeilToInt(0.32f * Rate);
            var d = new float[n];
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)Rate;
                float env = Mathf.Exp(-12f * t);
                float f = t < 0.09f ? 520f : 780f;
                d[i] = Mathf.Sin(2f * Mathf.PI * f * t) * env * 0.22f;
                d[i] += Mathf.Sin(2f * Mathf.PI * (f * 2f) * t) * env * 0.06f;
            }
            return d;
        }

        static float[] GemSfx()
        {
            int n = Mathf.CeilToInt(0.42f * Rate);
            var d = new float[n];
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)Rate;
                float env = Mathf.Exp(-7f * t);
                d[i] = Mathf.Sin(2f * Mathf.PI * 1568f * t) * env * 0.15f;
                d[i] += Mathf.Sin(2f * Mathf.PI * 2093f * t) * env * 0.10f;
                d[i] += Mathf.Sin(2f * Mathf.PI * 2637f * t) * env * 0.06f;
            }
            return d;
        }

        static float[] ErrorSfx()
        {
            int n = Mathf.CeilToInt(0.22f * Rate);
            var d = new float[n];
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)Rate;
                float env = Mathf.Exp(-8f * t) * Mathf.Min(1f, t / 0.004f);
                d[i] = (Mathf.Sin(2f * Mathf.PI * 150f * t) + Mathf.Sin(2f * Mathf.PI * 158f * t)) * env * 0.13f;
            }
            return d;
        }

        static float[] Notes(float[] freqs, float gap, float tail, float decay)
        {
            float step = gap;
            int n = Mathf.CeilToInt((step * freqs.Length + tail) * Rate);
            var d = new float[n];
            for (int k = 0; k < freqs.Length; k++)
            {
                int start = Mathf.RoundToInt(k * step * Rate);
                float f = freqs[k];
                for (int i = start; i < n; i++)
                {
                    float t = (i - start) / (float)Rate;
                    float env = Mathf.Min(1f, t / 0.008f) * Mathf.Exp(-decay * t);
                    float v = Mathf.Sin(2f * Mathf.PI * f * t) * 0.18f;
                    v += Mathf.Sin(2f * Mathf.PI * (f * 2f) * t) * 0.05f;
                    v += Mathf.Sin(2f * Mathf.PI * (f * 0.5f) * t) * 0.035f;
                    d[i] += v * env;
                }
            }
            return d;
        }

        static AudioClip BuildAmbient()
        {
            const float length = 8f;
            int n = Mathf.RoundToInt(length * Rate);
            var d = new float[n];
            float[] notes = { 130.625f, 164.875f, 196.125f, 261.625f, 327.75f };
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)Rate;
                float breath = 0.55f + 0.45f * Mathf.Sin(2f * Mathf.PI * t / 8f);
                float v = 0f;
                for (int k = 0; k < notes.Length; k++)
                {
                    float f = notes[k];
                    float trem = 0.7f + 0.3f * Mathf.Sin(2f * Mathf.PI * t / 8f + k * 1.7f);
                    v += Mathf.Sin(2f * Mathf.PI * f * t + k) * 0.042f * trem;
                }
                v *= breath;
                // Very soft breeze-like noise.
                v += (Mathf.PerlinNoise(t * 0.7f, 0.37f) - 0.5f) * 0.012f;
                d[i] = v;
            }
            // A few distant bird chirps.
            AddChirp(d, 1.25f, 1900f);
            AddChirp(d, 1.55f, 2300f);
            AddChirp(d, 4.1f, 2050f);
            AddChirp(d, 6.35f, 1750f);
            // Gentle fade at start/end to avoid clicks.
            int fade = Mathf.RoundToInt(0.06f * Rate);
            for (int i = 0; i < fade; i++)
            {
                float a = i / (float)fade;
                d[i] *= a;
                d[n - 1 - i] *= a;
            }
            var clip = AudioClip.Create("ambient_farm", n, 1, Rate, false);
            clip.SetData(d, 0);
            return clip;
        }

        static void AddChirp(float[] d, float startSec, float baseFreq)
        {
            int start = Mathf.RoundToInt(startSec * Rate);
            int len = Mathf.RoundToInt(0.10f * Rate);
            for (int i = 0; i < len && start + i < d.Length; i++)
            {
                float t = i / (float)Rate;
                float env = Mathf.Sin(Mathf.PI * i / len);
                float f = baseFreq + Mathf.Sin(t * 95f) * 380f;
                d[start + i] += Mathf.Sin(2f * Mathf.PI * f * t) * env * 0.035f;
            }
        }
    }
}
