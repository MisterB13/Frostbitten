using Decal.Adapter;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml;
using static FrostbittenV4.Settings;
using static FrostbittenV4.StaticDetails;

namespace FrostbittenV4.Utilities {
    public static class Log {
        private const string PLUGIN_TAG = "[FB]";
        public static int GetIdFromFellowMsg(string text) {
            MatchCollection source = Regex.Matches(text, "\\[(.*?)\\]");
            StringBuilder stringBuilder = new StringBuilder();
            using (IEnumerator<Match> enumerator = source.Cast<Match>().Where(m => m.Groups[1].Value.Contains("ID:")).GetEnumerator()) {
                if (enumerator.MoveNext())
                {
                    Match current = enumerator.Current;
                    stringBuilder.Append(current.Groups[1]).Replace("ID:", "");
                }
            }
            return Convert.ToInt32(stringBuilder.ToString());
        }
        public static string GetNameFromFellowMsg(string text) {
            MatchCollection source = Regex.Matches(text, "\\[(.*?)\\]");
            StringBuilder stringBuilder = new StringBuilder();
            using (IEnumerator<Match> enumerator = source.Cast<Match>().Where(m => m.Groups[1].Value.Contains("N:")).GetEnumerator()) {
                if (enumerator.MoveNext()) {
                    Match current = enumerator.Current;
                    stringBuilder.Append(current.Groups[1]).Replace("N:", "");
                }
            }
            return stringBuilder.ToString();
        }
        //public static string GetNameFromChatMsg(string chatMsg) {
        //    int startIndex = chatMsg.IndexOf(">", StringComparison.InvariantCultureIgnoreCase) + ">".Length;
        //    int num = chatMsg.IndexOf("<", startIndex, StringComparison.InvariantCultureIgnoreCase);
        //    return chatMsg.Substring(startIndex, num - startIndex);
        //}
        public static void writeChatText(string message) => CoreManager.Current.Actions.AddChatText($"{PLUGIN_TAG} {message}", 3);
        public static void writeSystemText(string message) => CoreManager.Current.Actions.AddChatText($"{PLUGIN_TAG} {message}", 13);

        public static void writeDebugText(string message) {
            if (!enableDebug)
                return;
            CoreManager.Current.Actions.AddChatText($"{PLUGIN_TAG} {message}", 4);
        }

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        public static extern bool SetWindowText(IntPtr hwnd, string message);
        public static void windowTitleMessage(string message) => SetWindowText(CoreManager.Current.Decal.Hwnd, message);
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
            catch (Exception ex) {
                recordExceptionToXml(ex);
            }
            return directoryInfo.FullName;
        }

        public static void recordExceptionToXml(Exception exception) {
            if (exception == null) return;
            try {
                var path = getExceptionDirectory() + DateTime.Now.Ticks + ".xml";
                using (var fileStream = File.Create(path)) {
                    using (var xmlWriter = XmlWriter.Create(fileStream, new XmlWriterSettings { Indent = true })) {
                        xmlWriter.WriteStartDocument();
                        xmlWriter.WriteStartElement("Exception");

                        xmlWriter.WriteStartElement("EventTime");
                        xmlWriter.WriteString(DateTime.Now.ToString("g"));
                        xmlWriter.WriteEndElement();

                        xmlWriter.WriteStartElement("HelpLink");
                        xmlWriter.WriteString(exception.HelpLink == null ? string.Empty : exception.HelpLink.Trim());
                        xmlWriter.WriteEndElement();

                        xmlWriter.WriteStartElement("Message");
                        xmlWriter.WriteString(exception.Message == null ? string.Empty : exception.Message.Trim());
                        xmlWriter.WriteEndElement();

                        xmlWriter.WriteStartElement("Source");
                        xmlWriter.WriteString(exception.Source == null ? string.Empty : exception.Source.Trim());
                        xmlWriter.WriteEndElement();

                        xmlWriter.WriteStartElement("StackTrace");
                        xmlWriter.WriteString(exception.StackTrace == null ? string.Empty : exception.StackTrace.Trim());
                        xmlWriter.WriteEndElement();

                        if (!exception.Equals(exception.GetBaseException())) {
                            var baseException = exception.GetBaseException();

                            xmlWriter.WriteStartElement("BaseException");

                            xmlWriter.WriteStartElement("HelpLink");
                            xmlWriter.WriteString(baseException.HelpLink == null ? string.Empty : baseException.HelpLink.Trim());
                            xmlWriter.WriteEndElement();

                            xmlWriter.WriteStartElement("Message");
                            xmlWriter.WriteString(baseException.Message == null ? string.Empty : baseException.Message.Trim());
                            xmlWriter.WriteEndElement();

                            xmlWriter.WriteStartElement("Source");
                            xmlWriter.WriteString(baseException.Source == null ? string.Empty : baseException.Source.Trim());
                            xmlWriter.WriteEndElement();

                            xmlWriter.WriteStartElement("StackTrace");
                            xmlWriter.WriteString(baseException.StackTrace == null ? string.Empty : baseException.StackTrace.Trim());
                            xmlWriter.WriteEndElement();

                            xmlWriter.WriteEndElement();
                        }

                        xmlWriter.WriteEndElement();
                        xmlWriter.WriteEndDocument();
                        xmlWriter.Flush();
                    }
                    fileStream.Flush();
                }
            }
            catch (Exception ex) { }
        }
    }
}
