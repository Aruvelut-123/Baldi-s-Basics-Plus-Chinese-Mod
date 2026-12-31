using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.Cryptography;

namespace BBPC.Patcher
{
    public static class VersionCheck
    {
        public static bool CheckGameVersion(string[] expectedHashes)
        {
            if (expectedHashes == null || expectedHashes.Length == 0)
            {
                Patcher.Warn("未指定预期版本，跳过版本检查");
                return true;
            }

            string exePath = Process.GetCurrentProcess().MainModule.FileName;
            string currentHash = ComputeSha1(exePath);
            bool isSupported = expectedHashes.Any(h =>
                string.Equals(h, currentHash, StringComparison.OrdinalIgnoreCase));

            //string currentVersion = Application.version;
            //bool isSupported = expectedVersions.Contains(currentVersion);

            if (!isSupported)
            {
                Patcher.Warn(
                    $"游戏版本不在支持的版本列表内。\n" +
                    $"汉化模组可能无法正常工作。"
                );
                NativeWarningBox.Show(
                    $"游戏版本不在支持的版本列表内。\n" +
                    $"汉化模组可能无法正常工作。\n" +
                    $"按确定键继续。", "游戏版本不匹配！");
            }
            else
            {
                Patcher.Log($"游戏版本匹配，继续加载。");
            }

            return isSupported;
        }

        private static string ComputeSha1(string path)
        {
            using (var sha = SHA1.Create())
            using (var fs = File.OpenRead(path))
            {
                byte[] hash = sha.ComputeHash(fs);
                return BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
            }
        }
    }
}