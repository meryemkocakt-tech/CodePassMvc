using System;
using System.Globalization;
using System.Web;

namespace CodePassMvc.Helpers
{
    /// <summary>
    /// Sitenin dili. Seçim "lang" çerezinde tutulur (üst menüdeki TR/EN butonu yazar),
    /// böylece sayfalar seçilen dilde doğrudan sunucudan gelir. Varsayılan Türkçe.
    /// Görünümlerde: @Lang.T("Giriş Yap", "Log in")
    /// </summary>
    public static class Lang
    {
        public const string CookieName = "lang";

        private static readonly CultureInfo Tr = CultureInfo.GetCultureInfo("tr-TR");
        private static readonly CultureInfo En = CultureInfo.GetCultureInfo("en-US");

        public static bool IsEnglish
        {
            get
            {
                var context = HttpContext.Current;
                var cookie = context == null ? null : context.Request.Cookies[CookieName];
                return cookie != null && string.Equals(cookie.Value, "en", StringComparison.OrdinalIgnoreCase);
            }
        }

        public static string Code
        {
            get { return IsEnglish ? "en" : "tr"; }
        }

        public static CultureInfo Culture
        {
            get { return IsEnglish ? En : Tr; }
        }

        public static string T(string tr, string en)
        {
            return IsEnglish ? en : tr;
        }

        /// <summary>"25 Aralık 2026" / "25 December 2026"</summary>
        public static string Date(DateTime value)
        {
            return value.ToString("d MMMM yyyy", Culture);
        }

        /// <summary>"25 Aralık 2026, Cuma · 21:00"</summary>
        public static string DateTimeLong(DateTime value)
        {
            return value.ToString("d MMMM yyyy, dddd", Culture) + " · " + value.ToString("HH:mm", Culture);
        }

        public static string Day(DateTime value)
        {
            return value.ToString("dd", Culture);
        }

        public static string MonthShort(DateTime value)
        {
            return value.ToString("MMM", Culture);
        }

        /// <summary>"₺1.250" — fiyatlar kuruşsuz gösterilir.</summary>
        public static string Money(decimal value)
        {
            return "₺" + value.ToString("N0", Tr);
        }
    }
}
