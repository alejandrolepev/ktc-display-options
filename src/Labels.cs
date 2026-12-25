using System.Collections.Generic;

namespace KtcDisplayOptions
{
    public static class Labels
    {
        private const string English = "FPS LIMIT";

        private static readonly Dictionary<string, string> Limits = new Dictionary<string, string>
        {
            ["es"] = "LÍMITE DE FPS",
            ["fr"] = "LIMITE DE FPS",
            ["de"] = "FPS-LIMIT",
            ["it"] = "LIMITE FPS",
            ["pt"] = "LIMITE DE FPS",
            ["ru"] = "ЛИМИТ FPS",
            ["jp"] = "FPS上限",
            ["ko"] = "FPS 제한",
            ["zh"] = "FPS上限"
        };

        public static string FpsLimit(Texts texts)
        {
            return texts.languageCode != null && Limits.TryGetValue(texts.languageCode, out string label) ? label : English;
        }
    }
}
