using Decal.Adapter;
using System;
using System.Runtime.InteropServices;
using static FrostbittenV4.Utilities.Log;

namespace FrostbittenV4
{
    public static class WindowAlert
    {
        [StructLayout(LayoutKind.Sequential)]
        public struct FLASHWINFO
        {
            public UInt32 cbSize;
            public IntPtr hwnd;
            public UInt32 dwFlags;
            public UInt32 uCount;
            public UInt32 dwTimeout;
        }

        // FlashWindowEx flags
        public const UInt32 FLASHW_STOP = 0;
        public const UInt32 FLASHW_CAPTION = 1;
        public const UInt32 FLASHW_TRAY = 2;
        public const UInt32 FLASHW_ALL = (FLASHW_CAPTION | FLASHW_TRAY);
        public const UInt32 FLASHW_TIMER = 4;
        public const UInt32 FLASHW_TIMERNOFG = 12;

        //According to Microsoft’s documentation, the FlashWindowEx function returns a:
        //TRUE if the window caption was drawn as active before the call, or FALSE otherwise.

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool FlashWindowEx(ref FLASHWINFO pwfi);

        
        //To determine whether a window is minimized(i.e., in the taskbar), you can use the Windows API function IsIconic,
        //which checks if a window is iconic—the Win32 term for "minimized".

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool IsIconic(IntPtr hWnd);

        public static void FlashIfMinimized()
        {
            if (IsIconic(CoreManager.Current.Decal.Hwnd)) {
                FLASHWINFO fInfo = new FLASHWINFO();
                fInfo.cbSize = Convert.ToUInt32(Marshal.SizeOf(fInfo));
                fInfo.hwnd = CoreManager.Current.Decal.Hwnd; // Targets the Asheron's Call window
                fInfo.dwFlags = FLASHW_ALL | FLASHW_TIMERNOFG; // Flash both caption and taskbar, continuously until brought to foreground
                fInfo.uCount = UInt32.MaxValue; // Flash indefinitely
                fInfo.dwTimeout = 0; // Default blink rate

                var success = FlashWindowEx(ref fInfo);
                writeDebugText(success ? "Flashing minimized window." : "FlashWindowEx failed.");
            }
            writeDebugText("Window is not minimized, flashing aborted");
        }      
    }
}
