using UnityEngine;
using System;

namespace SlotMachine.Core
{
    /// <summary>
    /// Generates short sine-wave AudioClips at a given frequency, duration, and volume.
    /// Useful for retro-style chiptune sounds when no external assets are provided.
    /// </summary>
    public static class AudioUtility
    {
        // Generate a sine wave sample at the given frequency for one channel.
        private static float[] GenerateSine(int sampleRate, float frequency, float durationSeconds, float volume = 0.5f)
        {
            int count = (int)(sampleRate * durationSeconds);
            var samples = new float[count];
            for (int i = 0; i < count; i++)
            {
                double t = i / (double)sampleRate;
                // 440Hz A4 note as base; we'll vary frequency per sound type.
                samples[i] = (float)(volume * Math.Sin(2.0 * Math.PI * frequency * t));
            }
            return samples;
        }

        /// <summary>
        /// Creates a short "click" sound (high-frequency click-like noise).
        /// </summary>
        public static AudioClip CreateClickClip(int sampleRate = 44100, float volume = 0.7f)
        {
            int count = sampleRate / 4; // ~250ms click
            var samples = new float[count];
            for (int i = 0; i < count; i++)
            {
                double t = i / (double)sampleRate;
                // Fast envelope: rise then fall
                float env = (float)(i / (double)count);
                env = env * (1f - env); // parabola peak at middle
                samples[i] = (float)(volume * env * Math.Sin(2.0 * Math.PI * 1000 * t));
            }
            return CreateAudioClip(sampleRate, samples);
        }

        /// <summary>
        /// Creates a simple "spin-up" riser (descending chirp).
        /// </summary>
        public static AudioClip CreateSpinRiser(int sampleRate = 44100, float volume = 0.6f)
        {
            int samplesCount = sampleRate; // 1 second of audio at sampleRate Hz
            var samples = new float[samplesCount];
            for (int i = 0; i < samplesCount; i++)
            {
                double t = i / (double)sampleRate;
                // Frequency sweeps from 200Hz to 800Hz
                float freq = 200f + (600f * ((float)i / samplesCount));
                float env = (float)(Math.Sin(Math.PI * ((float)i / samplesCount))); // rise
                samples[i] = (float)(volume * env * Math.Sin(2.0 * Math.PI * freq * t));
            }
            return CreateAudioClip(sampleRate, samples);
        }

        /// <summary>
        /// Creates a "ding/win" chord-like sound.
        /// </summary>
        public static AudioClip CreateWinClip(int sampleRate = 44100, float volume = 0.8f)
        {
            int samplesCount = sampleRate; // 1 second of audio at sampleRate Hz
            var samples = new float[samplesCount];
            // Chord: play three notes (root, major third, fifth) that fade out
            for (int i = 0; i < samplesCount; i++)
            {
                double t = i / (double)sampleRate;
                float env = (float)(1.0 - ((float)i / samplesCount)); // fade out
                // Three simultaneous frequencies
                float note1 = (float)Math.Sin(2.0 * Math.PI * 523.25 * t); // C5
                float note2 = (float)Math.Sin(2.0 * Math.PI * 659.25 * t); // E5
                float note3 = (float)Math.Sin(2.0 * Math.PI * 783.99 * t); // G5
                samples[i] = (float)(volume * env * (0.5f * note1 + 0.3f * note2 + 0.2f * note3));
            }
            return CreateAudioClip(sampleRate, samples);
        }

        /// <summary>
        /// Creates a "bonus" sound - brighter than win, with a rising tone.
        /// </summary>
        public static AudioClip CreateBonusClip(int sampleRate = 44100, float volume = 0.85f)
        {
            int samplesCount = (int)(sampleRate * 1.2f); // 1.2 seconds of audio
            var samples = new float[samplesCount];
            for (int i = 0; i < samplesCount; i++)
            {
                double t = i / (double)sampleRate;
                // Rising frequency from 440Hz to 880Hz, with a quick vibrato
                float freq = 440f + (440f * ((float)i / samplesCount));
                float vibrato = (float)(0.5 * Math.Sin(2.0 * Math.PI * 8 * t)); // 8Hz vibrato
                float env = (float)Math.Pow(((float)i / samplesCount), 0.7f); // slow swell
                samples[i] = (float)(volume * env * Math.Sin(2.0 * Math.PI * (freq + vibrato) * t));
            }
            return CreateAudioClip(sampleRate, samples);
        }

        private static AudioClip CreateAudioClip(int sampleRate, float[] samples)
        {
            var clip = AudioClip.Create("Generated", samples.Length, 1, sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }
    }
}
