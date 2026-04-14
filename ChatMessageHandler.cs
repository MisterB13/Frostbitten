using Decal.Adapter;
using System;
using System.Media;
using static FrostbittenV4.Utilities.Log;
using static System.Reflection.MethodBase;
using static FrostbittenV4.Settings;
using System.Text.RegularExpressions;

namespace FrostbittenV4
{
    public class ChatMessageHandler : IDisposable
    {
        public ChatMessageHandler() {
            CoreManager.Current.ChatBoxMessage += current_ChatBoxMessage;      
        }

        private static string GetNameFromChatMsg(string chatMsg)
        {
            int startIndex = chatMsg.IndexOf(">", StringComparison.InvariantCultureIgnoreCase) + ">".Length;
            if (startIndex == 0) 
                return string.Empty;
            int num = chatMsg.IndexOf("<", startIndex, StringComparison.InvariantCultureIgnoreCase);
            return chatMsg.Substring(startIndex, num - startIndex);
        }

        private async void current_ChatBoxMessage(object sender, ChatTextInterceptEventArgs e)
        {
            try
            {
                if (e.Color == 3) {
                    //string message = "<Tell:IIDString:1342460501:Elrond>Elrond<\\Tell> says, \"u need aeth?\"";
                    //Regex regex = new Regex(@"<Tell:IIDString:(\d+):([^>]+)>[^<]+<\\Tell> says, ""(.+)""");

                    //Regex regex = new Regex(@"<Tell:IIDString:(\d+):([^>]+)>"); Just parses for ID and Name

                    //string message = "<Tell:IIDString:1342460501:Elrond>Elrond<\\Tell> tells you, \"u need aeth?\"";
                    Regex regex = new Regex(@"<Tell:IIDString:(\d+):([^>]+)>[^<]+<\\Tell> tells you, ""(.+)""");
                    Match match = regex.Match(e.Text);

                    if (match.Success)
                    {
                        string characterId = match.Groups[1].Value;     // 1342460501
                        string characterName = match.Groups[2].Value;   // Elrond
                        string message = match.Groups[3].Value;         // u need aeth?

                        //writeDebugText($"ID - {characterId} Name - {characterName} Message - {message}");
                        if (enableSound)
                            await SoundHandler.PlayWavFileAsync("FrostbittenV4.Resources.rcvtell.wav");
                        WindowAlert.FlashIfMinimized();
                    }
                    //else
                        //writeDebugText("No match found.");

                    //if (!string.IsNullOrEmpty(GetNameFromChatMsg(e.Text)) && enableSound)
                    //    await SoundHandler.PlayWavFileAsync("FrostbittenV4.Resources.rcvtell.wav");
                    
                }
            }
            catch (Exception ex) {
                recordExceptionToXml(ex);
                writeDebugText($"{GetCurrentMethod().Name}: ({ex.GetType().Name}) - {ex.Message}");
            }
        }

        public void Dispose()
        {
            Dispose(true);
            // Use SupressFinalize in case a subclass
            // of this type implements a finalizer.
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!disposing)
            {
                if (disposing)
                {
                    CoreManager.Current.ChatBoxMessage -= current_ChatBoxMessage;
                }
                disposing = true;
            }
        }
    }
}
