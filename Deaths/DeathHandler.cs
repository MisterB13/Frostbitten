using Decal.Adapter;
using FrostbittenV4.Models;
using System;
using System.Collections.Generic;
using static FrostbittenV4.Utilities.Log;
using static FrostbittenV4.Utilities.LandblockHandler;
using static FrostbittenV4.Utilities.World;
using static System.Reflection.MethodBase;
using static FrostbittenV4.StaticDetails;
using System.Reflection;
using System.IO;
using System.Threading.Tasks;
using System.Threading;

namespace FrostbittenV4.Deaths {
    public class DeathHandler : IDisposable {
        public DeathHandler()  {
            try {
                CoreManager.Current.EchoFilter.ServerDispatch += echoFilter_ServerDispatch;               
            }
            catch (Exception ex) {
                recordExceptionToXml(ex);
                writeDebugText($"{GetCurrentMethod().Name}: ({ex.GetType().Name}) - {ex.Message}");
            }           
        }

        private string getDirectory() {
            var directoryInfo = new DirectoryInfo(Environment.GetFolderPath(Environment.SpecialFolder.Personal) + $"\\Decal Plugins\\{PLUGIN_NAME}\\{CHARACTER_SERVER.ToLower()}\\{CHARACTER_NAME.ToLower()}\\");
            try {
                if (!directoryInfo.Exists) {
                    //Task.Run(() =>  { 
                    //    directoryInfo.Create();
                    //    writeDebugText($"Directory CREATED - {directoryInfo.FullName}");
                    //});
                    directoryInfo.Create();
                    writeDebugText($"Directory CREATED - {directoryInfo.FullName}");
                }
            }
            catch (Exception ex) { 
                writeDebugText($"{GetCurrentMethod().Name}: ({ex.GetType().Name}) - {ex.Message}");
                recordExceptionToXml(ex);
            }
            return directoryInfo.FullName;
        }

        private string getFilePath() => Path.Combine(getDirectory(), "config.txt");

        private void echoFilter_ServerDispatch(object sender, NetworkMessageEventArgs e) {
            try {
                if (e.Message.Type != 414) //0x019E
                    return;
                var killedId = e.Message.Value<int>("killed");
                var killerId = e.Message.Value<int>("killer");
                if (killedId != CoreManager.Current.CharacterFilter.Id) //should filter other players
                    return;
                var killer = CoreManager.Current.WorldFilter[killerId] == null
                    ? DEFAULT_VALUE_UNKNOWN
                    : CoreManager.Current.WorldFilter[killerId].Name;
                var coordinates = isDungeon() 
                    ? DEFAULT_VALUE_UNKNOWN 
                    : CoreManager.Current.WorldFilter[CoreManager.Current.CharacterFilter.Id].Coordinates().ToString();
                var landblock = getLandblockNameFromGuid(killedId);
                Task.Run(() =>  { 
                    save(new Death(coordinates, landblock, killer, e.Message.Value<string>("text"), DateTime.Now.ToLocalTime()));
                });        
            }
            catch (Exception ex) { 
                writeDebugText($"{GetCurrentMethod().Name}: ({ex.GetType().Name}) - {ex.Message}");
                recordExceptionToXml(ex);
            }
        }
        private void save(Death death) {
            try {
                var filePath = getFilePath();
                if (death == null) {
                    writeDebugText($"Save ABORTED.");
                    return;
                }
                if (!File.Exists(filePath)) {
                    using (var fileStream = File.Create(filePath))
                        writeSystemText($"File CREATED - {filePath}");
                }
                using (var fileStream = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None)) {
                    using (var streamWriter = new StreamWriter(fileStream)) {
                        streamWriter.AutoFlush = true;
                        var type = death.GetType();
                        PropertyInfo[] properties = type.GetProperties();
                        foreach (var property in properties) {
                            var key = property.Name;
                            var value = property.GetValue(death).ToString();
                            streamWriter.WriteLine($"{key}={value}");
                        }
                    }
                }
                writeDebugText($"Save COMPLETE. Thread ID - {Thread.CurrentThread.ManagedThreadId}");
            }
            catch (Exception ex) { 
                writeDebugText($"{GetCurrentMethod().Name}: ({ex.GetType().Name}) - {ex.Message}");
                recordExceptionToXml(ex);
            }
        }
        public Death load() {
            try {
                var filePath = getFilePath();
                Death death = null;
                if (!File.Exists(filePath)) {
                    using (var fileStream = File.Create(filePath))
                        writeSystemText($"File CREATED - {filePath}");
                }
                else {
                    using (FileStream fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.None)) {
                        using (StreamReader streamReader = new StreamReader(fileStream)) {
                            string line;
                            var keyValues = new Dictionary<string, string>();
                            while ((line = streamReader.ReadLine()) != null) {
                                if (line.Contains("=")) {
                                    string[] temp = line.Split('=');
                                    keyValues.Add(temp[0], temp[1]);
                                    //writeDebugText($"KEY - {temp[0]} VALUE - {temp[1]}");
                                }
                            }
                            if (keyValues.Count == 0)
                                return death;
                            writeDebugText($"keyValues contains - {keyValues.Count} records.");
                            death = new Death(keyValues[nameof(Death.Coordinates)], keyValues[nameof(Death.Landblock)], keyValues[nameof(Death.Killer)], keyValues[nameof(Death.Message)],DateTime.Parse(keyValues[nameof(Death.Time)]));
                        }
                    }
                }
                writeDebugText($"Load COMPLETE. Thread ID - {Thread.CurrentThread.ManagedThreadId}");
                return death;
            }
            catch (Exception ex) {
                writeDebugText($"{GetCurrentMethod().Name}: ({ex.GetType().Name}) - {ex.Message}");
                recordExceptionToXml(ex);
                return null;
            }
        }
        public void Dispose() {
            Dispose(true);
            // Use SupressFinalize in case a subclass
            // of this type implements a finalizer.
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing) {
            if (!disposing) {
                if (disposing) {
                    CoreManager.Current.EchoFilter.ServerDispatch -= echoFilter_ServerDispatch;
                }
                disposing = true;
            }
        }
    }
}
