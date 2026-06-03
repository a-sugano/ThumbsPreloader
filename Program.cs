using System.Windows.Forms;

namespace ThumbsPreloader
{
    internal static class Program
    {
        private static readonly HashSet<string> Extensions = new(StringComparer.OrdinalIgnoreCase)
        {
            ".jpg", ".jpeg", ".png", ".bmp", ".gif", ".tiff", ".tif",
            ".webp", ".heic", ".heif", ".raw", ".cr2", ".nef", ".arw", ".dng",
            ".mp4", ".avi", ".mov", ".mkv", ".wmv", ".flv", ".webm", ".m4v", ".3gp",
            ".zip"
        };

        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            using var folderDialog = new FolderBrowserDialog
            {
                Description = "サムネイルを生成するフォルダを選択してください",
                UseDescriptionForTitle = true,
                ShowNewFolderButton = false
            };

            if (folderDialog.ShowDialog() != DialogResult.OK)
                return;

            var files = Directory
                .EnumerateFiles(folderDialog.SelectedPath, "*.*", SearchOption.TopDirectoryOnly)
                .Where(f => Extensions.Contains(Path.GetExtension(f)))
                .ToList();

            if (files.Count == 0)
            {
                MessageBox.Show(
                    "対象ファイルが見つかりませんでした。",
                    "ThumbsPreloader",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            var prog = (IProgressDialog)new ProgressDialogCoClass();
            prog.SetTitle("ThumbsPreloader");
            prog.SetCancelMsg("キャンセルしています...", IntPtr.Zero);
            prog.StartProgressDialog(IntPtr.Zero, null, Shell.PROGDLG_NOMINIMIZE, IntPtr.Zero);

            var thumbSize = new SIZE(256, 256);
            var iid = Shell.IID_IShellItemImageFactory;

            Shell.SetThreadErrorMode(Shell.SEM_FAILCRITICALERRORS | Shell.SEM_NOOPENFILEERRORBOX, out uint oldErrorMode);
            try
            {
                for (int i = 0; i < files.Count; i++)
                {
                    if (prog.HasUserCancelled()) break;

                    prog.SetProgress((uint)(i + 1), (uint)files.Count);
                    prog.SetLine(1, Path.GetFileName(files[i]), false, IntPtr.Zero);
                    prog.SetLine(2, $"{i + 1} / {files.Count} ファイル", false, IntPtr.Zero);

                    try
                    {
                        int hr = Shell.SHCreateItemFromParsingName(files[i], IntPtr.Zero, ref iid, out object? obj);
                        if (hr == 0 && obj is IShellItemImageFactory factory)
                        {
                            int imgHr = factory.GetImage(thumbSize, 0, out IntPtr hbm);
                            if (imgHr == 0 && hbm != IntPtr.Zero)
                                Shell.DeleteObject(hbm);
                        }
                    }
                    catch { }

                    Application.DoEvents();
                }
            }
            finally
            {
                Shell.SetThreadErrorMode(oldErrorMode, out _);
            }

            prog.StopProgressDialog();
        }
    }
}
