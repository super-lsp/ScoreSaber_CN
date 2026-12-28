using BeatSaberMarkupLanguage;
using BeatSaberMarkupLanguage.Util;
using IPA.Utilities.Async;
using System;
using System.Linq;
using System.Threading.Tasks;
using TMPro;
using IPALogger = IPA.Logging.Logger;

namespace ScoreSaber.Util
{
    /// <summary>
    /// 中文字体兜底：BSML 1.12.x 会移除游戏自带的中日韩 fallback 字体，
    /// 这里在系统字体加载完成、主菜单出现后把 Windows 中文字体挂到 BSML 主字体上。
    /// 任何一步失败只写日志，不抛异常、不影响插件加载。
    /// </summary>
    internal static class CjkFontFallback
    {
        private static readonly string[] CandidateFamilies = {
            "Microsoft YaHei UI",
            "Microsoft YaHei",
            "Microsoft JhengHei UI",
            "SimSun",
        };

        private const int MaxAttempts = 300;
        private const int RetryDelayMs = 100;

        private static IPALogger _log;

        internal static void Init(IPALogger log)
        {
            _log = log;
            Task.Run(ApplyWhenReadyAsync);
        }

        private static async Task ApplyWhenReadyAsync()
        {
            try
            {
                await FontManager.AsyncLoadSystemFonts();
            }
            catch (Exception ex)
            {
                _log?.Warn("CJK font fallback: 系统字体加载失败：" + ex.Message);
                return;
            }

            try
            {
                await MainMenuAwaiter.WaitForMainMenuAsync();
            }
            catch (Exception ex)
            {
                _log?.Warn("CJK font fallback: 等待主菜单失败：" + ex.Message);
                return;
            }

            for (int attempt = 0; attempt < MaxAttempts; attempt++)
            {
                try
                {
                    bool done = await UnityMainThreadTaskScheduler.Factory.StartNew(ApplyOnMainThread);
                    if (done) return;
                }
                catch (Exception ex)
                {
                    _log?.Warn("CJK font fallback: 应用字体失败：" + ex.Message);
                    return;
                }

                await Task.Delay(RetryDelayMs);
            }

            _log?.Warn("CJK font fallback: 超时仍未拿到 BSML 主字体，已放弃");
        }

        private static bool ApplyOnMainThread()
        {
            TMP_FontAsset mainFont = BeatSaberUI.MainTextFont;
            if (mainFont == null)
                return false;

            var fallbacks = mainFont.fallbackFontAssetTable;
            if (fallbacks == null)
                return true;

            int added = 0;
            int existing = 0;
            foreach (string family in CandidateFamilies)
            {
                try
                {
                    if (!FontManager.TryGetTMPFontByFamily(family, out TMP_FontAsset font) || font == null)
                        continue;

                    if (fallbacks.Any(x => x != null && x.name == font.name))
                    {
                        existing++;
                        continue;
                    }

                    fallbacks.Add(font);
                    added++;
                }
                catch (Exception ex)
                {
                    _log?.Warn("CJK font fallback: 加载字体 \"" + family + "\" 失败：" + ex.Message);
                }
            }

            if (added > 0)
                _log?.Info("CJK font fallback: 已挂载 " + added + " 个中文字体到 BSML 主字体");
            else if (existing > 0)
                _log?.Info("CJK font fallback: 中文字体已在 BSML 主字体 fallback 链中（" + existing + " 个），无需重复挂载");
            else
                _log?.Warn("CJK font fallback: 没有找到可用的中文字体（可能需要安装微软雅黑）");

            return true;
        }
    }
}