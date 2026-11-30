
using System.Collections.Generic;
using System.IO;
using System.Web;
using System.Web.Script.Serialization;

namespace SmartAgri1
{
    public static class TranslationManager
    {
        private static Dictionary<string,
            Dictionary<string, string>> translations;

        private static readonly object lockObject = new object();

        private static void LoadTranslations()
        {
            if (translations != null)
                return;

            lock (lockObject)
            {
                if (translations != null)
                    return;

                string filePath = HttpContext.Current.Server.MapPath(
                    "~/Translations/Translations.json");

                string json = File.ReadAllText(filePath);

                JavaScriptSerializer serializer =
                    new JavaScriptSerializer();

                translations = serializer.Deserialize<
                    Dictionary<string, Dictionary<string, string>>
                >(json);
            }
        }

        public static string Get(string key)
        {
            LoadTranslations();

            string language =
                HttpContext.Current.Session["Language"] as string ?? "en";

            if (translations != null &&
                translations.ContainsKey(key))
            {
                var values = translations[key];

                if (values.ContainsKey(language))
                    return values[language];

                if (values.ContainsKey("en"))
                    return values["en"];
            }

            return key;
        }
    }
}
