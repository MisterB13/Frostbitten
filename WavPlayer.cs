using System;
using System.IO;
using System.Media;
using System.Reflection;


namespace FrostbittenV4
{
    public class WavPlayer : IDisposable
    {
        public SoundPlayer Player { get; private set; }
        private MemoryStream memoryStream;

        public WavPlayer(string resourceName)
        {
            var assembly = Assembly.GetExecutingAssembly();
            var resourceStream = assembly.GetManifestResourceStream(resourceName);
            if (resourceStream == null)
                throw new Exception("Resource not found: " + resourceName);

            memoryStream = new MemoryStream();
            resourceStream.CopyTo(memoryStream);
            memoryStream.Position = 0;

            Player = new SoundPlayer(memoryStream);
            Player.Load();
        }

        public void Dispose()
        {
            Player?.Dispose();
            memoryStream?.Dispose();
        }
    }
}
