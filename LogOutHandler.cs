using Decal.Adapter;
using Decal.Adapter.Wrappers;
using System;
using static FrostbittenV4.Utilities.Log;
using static System.Reflection.MethodBase;
using static FrostbittenV4.Settings;
using System.Threading.Tasks;
using System.Runtime.InteropServices;
using static FrostbittenV4.FilterCore;

namespace FrostbittenV4 {
    public class LogOutHandler : IDisposable {

        //private const byte VK_PAUSE = 0x13;
        //private const int WM_KEYDOWN = 0x0100;
        //private const int WM_KEYUP = 0x0101;
        public LogOutHandler() {
            try {
                CoreManager.Current.CharacterFilter.Death += characterFilter_Death;
                CoreManager.Current.CharacterFilter.SpellCast += characterFilter_SpellCast;
            }
            catch (Exception ex) {
                recordExceptionToXml(ex);
                writeDebugText($"{GetCurrentMethod().Name}: ({ex.GetType().Name}) - {ex.Message}");
            }
        }
        [DllImport("Decal.dll")]
        private static extern int DispatchOnChatCommand(ref IntPtr str, [MarshalAs(UnmanagedType.U4)] int target);

        private static bool Decal_DispatchOnChatCommand(string cmd)  {
            IntPtr ptr = Marshal.StringToBSTR(cmd);
            bool result;
            try {
                bool flag = (DispatchOnChatCommand(ref ptr, 1) & 1) > 0;
                result = flag;
            }
            finally {
                Marshal.FreeBSTR(ptr);
            }
            return result;
        }

        public static void DispatchChatToBoxWithPluginIntercept(string cmd) {
            bool flag = !Decal_DispatchOnChatCommand(cmd);
            if (flag) {
                CoreManager.Current.Actions.InvokeChatParser(cmd);
            }
        }


        //[DllImport("user32.dll", CharSet = CharSet.Auto)]
        //public static extern bool PostMessage(IntPtr hhwnd, uint msg, IntPtr wparam, UIntPtr lparam);

        //public static void SendPause() {
        //    PostMessage(CoreManager.Current.Decal.Hwnd, WM_KEYDOWN, (IntPtr)VK_PAUSE, (UIntPtr)0x00450001);
        //    PostMessage(CoreManager.Current.Decal.Hwnd, WM_KEYUP, (IntPtr)VK_PAUSE, (UIntPtr)0xC0450001);
        //}

        private int getComponentCount() {
            try {
                var count = 0;
                foreach (var item in CoreManager.Current.WorldFilter.GetInventory())  {
                    if (item.Name.Equals("Prismatic Taper")) {
                        var stackCount = CoreManager.Current.WorldFilter[item.Id].Values(LongValueKey.StackCount);
                        //writeChatText($"{item.Name} - {stackCount} [{count}]");
                        count += stackCount;
                        if (count > 50) {
                            //writeDebugText("Threshold met, control flow ended.");
                            break;
                        }
                    }
                }
                //writeDebugText($"Prismatic Tapers - {count}");
                return count;
            }
            catch (Exception ex) {
                recordExceptionToXml(ex);
                writeDebugText($"{GetCurrentMethod().Name}: ({ex.GetType().Name}) - {ex.Message}");
                return 0;
            }
        }        
        //private async Task Logout() {           
        //    writeDebugText("Logout task Complete.");
        //}

        private async void characterFilter_SpellCast(object sender, SpellCastEventArgs e) {
            try {
                if (!logOnLowComponents)
                    return;
                var value = getComponentCount();
                if (value > 50 || value == 0)
                    return;
                writeChatText("Low on tapers, logging out.");
                if (vtank)
                    DispatchChatToBoxWithPluginIntercept("/vt stop");
                await Task.Delay(4500);
                CoreManager.Current.Actions.Logout();
                windowTitleMessage($"Logout due to low components at {DateTime.Now.ToLocalTime()}");
            }
            catch (Exception ex) {
                recordExceptionToXml(ex);
                writeDebugText($"{GetCurrentMethod().Name}: ({ex.GetType().Name}) - {ex.Message}"); 
            }
        }

        private void characterFilter_Death(object sender, DeathEventArgs e) {
            try {
                if (!logOnDeath)
                    return;
                CoreManager.Current.Actions.Logout();
                windowTitleMessage($"{e.Text} at {DateTime.Now.ToLocalTime()}");
            }
            catch (Exception ex) { 
                recordExceptionToXml(ex);
                writeDebugText($"{GetCurrentMethod().Name}: ({ex.GetType().Name}) - {ex.Message}"); 
            }
        }

        public void Dispose() {
            Dispose(true);
            // Use SupressFinalize in case a subclass
            // of this type implements a finalizer.
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing) {
            if (!disposing){
                if (disposing){
                    CoreManager.Current.CharacterFilter.Death -= characterFilter_Death;
                    CoreManager.Current.CharacterFilter.SpellCast -= characterFilter_SpellCast;
                }
                disposing = true;
            }
        }
    }
}
