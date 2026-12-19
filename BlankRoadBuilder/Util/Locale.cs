using ModsCommon;

namespace BlankRoadBuilder.Util;

internal static class Locale
{
    public static string Get(string key, string fallback)
    {
        try
        {
            var value = SingletonMod<BlankRoadBuilderMod>.Instance?.GetLocalizedString(key);
            return string.IsNullOrEmpty(value) || value == key ? fallback : value!;
        }
        catch
        {
            return fallback;
        }
    }
}
