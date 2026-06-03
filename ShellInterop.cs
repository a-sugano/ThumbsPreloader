using System.Runtime.InteropServices;

namespace ThumbsPreloader
{
    [ComImport]
    [Guid("BCC18B79-BA16-442F-80C4-8A59C30C463B")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    internal interface IShellItemImageFactory
    {
        [PreserveSig]
        int GetImage(SIZE size, uint flags, out IntPtr phbm);
    }

    [StructLayout(LayoutKind.Sequential)]
    internal struct SIZE(int cx, int cy)
    {
        public int cx = cx;
        public int cy = cy;
    }

    [ComImport]
    [Guid("EBBC7C04-315E-11D2-B62F-006097DF5BD4")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    internal interface IProgressDialog
    {
        [PreserveSig] int StartProgressDialog(IntPtr hwndParent, [MarshalAs(UnmanagedType.IUnknown)] object? punk, uint dwFlags, IntPtr pvRes);
        [PreserveSig] int StopProgressDialog();
        [PreserveSig] int SetTitle([MarshalAs(UnmanagedType.LPWStr)] string pwzTitle);
        [PreserveSig] int SetAnimation(IntPtr hInst, uint id);
        [PreserveSig][return: MarshalAs(UnmanagedType.Bool)] bool HasUserCancelled();
        [PreserveSig] int SetProgress(uint dwCompleted, uint dwTotal);
        [PreserveSig] int SetProgress64(ulong ullCompleted, ulong ullTotal);
        [PreserveSig] int SetLine(uint dwLineNum, [MarshalAs(UnmanagedType.LPWStr)] string pwzString, [MarshalAs(UnmanagedType.Bool)] bool fCompactPath, IntPtr pvRes);
        [PreserveSig] int SetCancelMsg([MarshalAs(UnmanagedType.LPWStr)] string pwzCancelMsg, IntPtr pvRes);
        [PreserveSig] int Timer(uint dwTimerAction, IntPtr pvRes);
    }

    [ComImport]
    [Guid("F8383852-FCD3-11D1-A6B9-006097DF5BD4")]
    internal class ProgressDialogCoClass { }

    internal static class Shell
    {
        public const uint PROGDLG_NOMINIMIZE = 0x00000008;

        // Suppress Windows error dialogs from shell thumbnail providers
        public const uint SEM_FAILCRITICALERRORS = 0x0001;
        public const uint SEM_NOOPENFILEERRORBOX = 0x8000;

        public static Guid IID_IShellItemImageFactory = new("BCC18B79-BA16-442F-80C4-8A59C30C463B");

        [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
        public static extern int SHCreateItemFromParsingName(
            string pszPath,
            IntPtr pbc,
            [In] ref Guid riid,
            [MarshalAs(UnmanagedType.Interface)] out object? ppv);

        [DllImport("gdi32.dll")]
        public static extern bool DeleteObject(IntPtr hObject);

        [DllImport("kernel32.dll")]
        public static extern bool SetThreadErrorMode(uint dwNewMode, out uint lpOldMode);
    }
}
