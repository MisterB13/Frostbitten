using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Threading;
using Decal.Adapter;
using Decal.Adapter.Wrappers;
using static System.Reflection.MethodBase;
using static FrostbittenV4.Utilities.Log;

namespace FrostbittenV4.Utilities {
    public static class LandblockHandler {
        private static readonly Dictionary<string, string> landblockNames = new Dictionary<string, string>();
        public static void loadLandblocks() {
            try {
                landblockNames.Clear();
                var assembly = Assembly.GetExecutingAssembly();
                const string filePath = "FrostbittenV4.Resources.landblocks.txt";

                using (var stream = assembly.GetManifestResourceStream(filePath)) {
                    if (stream == null) return;
                    using (var streamReader = new StreamReader(stream)) {
                        string str;
                        while ((str = streamReader.ReadLine()) != null) {
                            if (!str.Contains("="))
                                continue;
                            var strArray = str.Split('=');
                            landblockNames.Add(strArray[0], strArray[1]);
                        }
                    }
                }
                //writeDebugText($"Landblocks LOADED. Thread ID - {Thread.CurrentThread.ManagedThreadId}");
            }
            catch (Exception ex) {
                recordExceptionToXml(ex);
                writeDebugText($"{GetCurrentMethod().Name}: ({ex.GetType().Name}) - {ex.Message}"); 
            }
        }
        private static string getLandblockFromGuid(int guid) => CoreManager.Current.WorldFilter[guid].Values(LongValueKey.Landblock).ToString("X8").Substring(0, 4);
        public static string getLandblockNameFromGuid(int guid) {
            var landblock = getLandblockFromGuid(guid);
            return landblockNames.ContainsKey(landblock) ? landblockNames[landblock] : landblock;
        }
    }
}
