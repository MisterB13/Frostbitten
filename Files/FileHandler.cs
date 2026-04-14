using System.IO;
using System;
using static System.Reflection.MethodBase;
using static FrostbittenV4.Utilities.Log;
using static FrostbittenV4.StaticDetails;
using Decal.Adapter;
using System.Diagnostics;
using System.Threading.Tasks;

namespace FrostbittenV4.Files {
    public static class FileHandler {
        private static readonly string filePath;
        static FileHandler()  {
            try {
                CoreManager.Current.ChatNameClicked += core_ChatNameClicked;
                filePath = getExceptionDirectory();
            }
            catch (Exception ex) { 
                recordExceptionToXml(ex);
                writeDebugText($"{GetCurrentMethod().Name}: ({ex.GetType().Name}) - {ex.Message}");
            }
        }

        private static string getExceptionDirectory() {
            var directoryInfo = new DirectoryInfo(Environment.GetFolderPath(Environment.SpecialFolder.Personal) + $"\\Decal Plugins\\{PLUGIN_NAME}\\Exceptions\\");
            try {
                if (!directoryInfo.Exists) {
                    Task.Run(() => {
                        directoryInfo.Create();
                        writeDebugText($"Exceptions directory CREATED - {directoryInfo.FullName}");
                    });
                }
                directoryInfo.Create();
            }
            catch (Exception ex) { recordExceptionToXml(ex); }
            return directoryInfo.FullName;
        }
        public static int getFileCount() => Directory.GetFiles(filePath, "*.xml*", SearchOption.TopDirectoryOnly).Length;
        private static void core_ChatNameClicked(object sender, ChatClickInterceptEventArgs e) {
            try {
                if (e.Id == PLUGIN_NAME.GetHashCode())
                    e.Eat = true;
                switch (e.Text) {
                    //case "Open_ScreenShots_Folder":
                    //    Process.Start("explorer.exe", ScreenshotPath);
                    //    break;
                    case "Open_Exceptions_Folder":
                        Process.Start("explorer.exe", filePath);
                        break;
                }
                //writeDebugText($"Text - {e.Text} Id - {e.Id} HashId - {PLUGIN_NAME.GetHashCode()}");
            }
            catch (Exception ex) {
                recordExceptionToXml(ex);
                writeDebugText($"{GetCurrentMethod().Name}: ({ex.GetType().Name}) - {ex.Message}");
            }
        }
    }
}
