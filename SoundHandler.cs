using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Media;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using static FrostbittenV4.Utilities.Log;

namespace FrostbittenV4
{
    public static class SoundHandler
    {
        private static readonly SemaphoreSlim semaphore = new SemaphoreSlim(1, 1);
        private static bool isRunning = false;
        //public static void Init() { }

        private static void AdjustWavVolume(string inputPath, string outputPath, float volumeFactor)
        {
            if (volumeFactor < 0.0f || volumeFactor > 1.0f)
                throw new ArgumentOutOfRangeException(nameof(volumeFactor), "Volume factor must be between 0.0 and 1.0");

            using (var reader = new BinaryReader(File.OpenRead(inputPath)))
            using (var writer = new BinaryWriter(File.Create(outputPath)))
            {
                // Copy WAV header (first 44 bytes for standard PCM)
                byte[] header = reader.ReadBytes(44);
                writer.Write(header);

                // Determine audio format
                short bitsPerSample = BitConverter.ToInt16(header, 34);
                short numChannels = BitConverter.ToInt16(header, 22);
                int dataChunkSize = BitConverter.ToInt32(header, 40);

                if (bitsPerSample != 16)
                    throw new NotSupportedException("Only 16-bit PCM WAV files are supported.");

                int numSamples = dataChunkSize / 2; // 2 bytes per sample (16-bit)

                for (int i = 0; i < numSamples; i++)
                {
                    short sample = reader.ReadInt16(); // 16-bit signed sample
                    float scaled = sample * volumeFactor;

                    // Clamp to valid 16-bit range
                    short newSample = (short)Math.Max(short.MinValue, Math.Min(short.MaxValue, scaled));
                    writer.Write(newSample);
                }
            }

            //Console.WriteLine($"Volume-adjusted WAV saved to: {outputPath}");
        }

        public static async Task PlayWavFileAsync(string resourceName) {
            await semaphore.WaitAsync();
            try {
                if (isRunning) return;
                isRunning = true;
            }
            finally { 
                semaphore.Release();  // Let the next waiter through
            } 
            try {
                await Task.Run(() => {
                    using (var player = new WavPlayer(resourceName)) {
                        player.Player.PlaySync();
                        //writeDebugText($"Played - {resourceName}");
                    }
                });
            }
            finally { 
                isRunning = false; 
            }
        }
    }
}
