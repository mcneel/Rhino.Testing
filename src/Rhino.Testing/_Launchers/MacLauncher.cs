using System;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Text;

namespace Rhino.Testing
{
    /// <summary>
    /// Loads Rhino into the test program on macOS.
    /// </summary>
    [SupportedOSPlatform("macos")]
    public sealed class MacLauncher : RhinoLauncher
    {
        const string CF = "/System/Library/Frameworks/CoreFoundation.framework/CoreFoundation";
        const uint UTF8 = 0x08000100;

        protected override void PrepareProcess()
        {
            // NOTE:
            // Release builds of Rhino crash at startup when the program has no bundle executable name,
            // and a plain test program has none
            IntPtr info = CFBundleGetInfoDictionary(CFBundleGetMainBundle());
            IntPtr key = CreateString("CFBundleExecutable");
            if (info != IntPtr.Zero && CFDictionaryGetValue(info, key) == IntPtr.Zero)
            {
                CFDictionarySetValue(info, key, CreateString(AppDomain.CurrentDomain.FriendlyName));
            }
        }

        static IntPtr CreateString(string value)
        {
            return CFStringCreateWithCString(IntPtr.Zero, Encoding.UTF8.GetBytes(value + "\0"), UTF8);
        }

        [DllImport(CF)]
        [DefaultDllImportSearchPaths(DllImportSearchPath.SafeDirectories)]
        static extern IntPtr CFBundleGetMainBundle();

        [DllImport(CF)]
        [DefaultDllImportSearchPaths(DllImportSearchPath.SafeDirectories)]
        static extern IntPtr CFBundleGetInfoDictionary(IntPtr bundle);

        [DllImport(CF)]
        [DefaultDllImportSearchPaths(DllImportSearchPath.SafeDirectories)]
        static extern IntPtr CFDictionaryGetValue(IntPtr dictionary, IntPtr key);

        [DllImport(CF)]
        [DefaultDllImportSearchPaths(DllImportSearchPath.SafeDirectories)]
        static extern void CFDictionarySetValue(IntPtr dictionary, IntPtr key, IntPtr value);

        [DllImport(CF)]
        [DefaultDllImportSearchPaths(DllImportSearchPath.SafeDirectories)]
        static extern IntPtr CFStringCreateWithCString(IntPtr allocator, byte[] value, uint encoding);
    }
}
