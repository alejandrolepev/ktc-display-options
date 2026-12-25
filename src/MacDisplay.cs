using System;
using System.Runtime.InteropServices;
using UnityEngine;

namespace KtcDisplayOptions
{
    public static class MacDisplay
    {
        private const string Library = "/usr/lib/libobjc.A.dylib";

        private static bool _unavailable;

        public static int Maximum()
        {
            return Try(() =>
            {
                FindGameWindow(out IntPtr screen, out _);
                if (screen == IntPtr.Zero)
                {
                    screen = SendPointer(objc_getClass("NSScreen"), sel_registerName("mainScreen"));
                }
                return Supports(screen, "maximumFramesPerSecond") ? (int)SendInteger(screen, sel_registerName("maximumFramesPerSecond")) : 0;
            });
        }

        public static bool SetSync(bool enabled)
        {
            return Try(() =>
            {
                FindGameWindow(out _, out IntPtr layer);
                if (layer == IntPtr.Zero)
                {
                    return 0;
                }
                byte wanted = (byte)(enabled ? 1 : 0);
                if (SendByte(layer, sel_registerName("displaySyncEnabled")) != wanted)
                {
                    SendVoid(layer, sel_registerName("setDisplaySyncEnabled:"), wanted);
                }
                return 1;
            }) == 1;
        }

        private static int Try(Func<int> action)
        {
            if (_unavailable || Application.platform != RuntimePlatform.OSXPlayer)
            {
                return 0;
            }
            try
            {
                return action();
            }
            catch (Exception)
            {
                _unavailable = true;
                return 0;
            }
        }

        private static void FindGameWindow(out IntPtr screen, out IntPtr layer)
        {
            screen = IntPtr.Zero;
            layer = IntPtr.Zero;
            IntPtr application = SendPointer(objc_getClass("NSApplication"), sel_registerName("sharedApplication"));
            IntPtr windows = SendPointer(application, sel_registerName("windows"));
            long count = SendInteger(windows, sel_registerName("count"));
            for (long i = 0; i < count; i++)
            {
                IntPtr window = SendPointer(windows, sel_registerName("objectAtIndex:"), (IntPtr)i);
                IntPtr view = SendPointer(window, sel_registerName("contentView"));
                IntPtr candidate = SendPointer(view, sel_registerName("layer"));
                if (Supports(candidate, "setDisplaySyncEnabled:"))
                {
                    layer = candidate;
                    screen = SendPointer(window, sel_registerName("screen"));
                    return;
                }
            }
        }

        private static bool Supports(IntPtr target, string selector)
        {
            return target != IntPtr.Zero && SendQuery(target, sel_registerName("respondsToSelector:"), sel_registerName(selector)) != 0;
        }

        [DllImport(Library)]
        private static extern IntPtr objc_getClass(string name);

        [DllImport(Library)]
        private static extern IntPtr sel_registerName(string name);

        [DllImport(Library, EntryPoint = "objc_msgSend")]
        private static extern IntPtr SendPointer(IntPtr target, IntPtr selector);

        [DllImport(Library, EntryPoint = "objc_msgSend")]
        private static extern IntPtr SendPointer(IntPtr target, IntPtr selector, IntPtr argument);

        [DllImport(Library, EntryPoint = "objc_msgSend")]
        private static extern long SendInteger(IntPtr target, IntPtr selector);

        [DllImport(Library, EntryPoint = "objc_msgSend")]
        private static extern byte SendByte(IntPtr target, IntPtr selector);

        [DllImport(Library, EntryPoint = "objc_msgSend")]
        private static extern byte SendQuery(IntPtr target, IntPtr selector, IntPtr argument);

        [DllImport(Library, EntryPoint = "objc_msgSend")]
        private static extern void SendVoid(IntPtr target, IntPtr selector, byte argument);
    }
}
