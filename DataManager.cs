using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;

namespace GraduatesDatabase
{
    public static class DataManager
    {
        private const string DataFile = "graduates.json";

        public static List<GraduateRecord> LoadData()
        {
            if (!File.Exists(DataFile)) return new List<GraduateRecord>();
            try
            {
                string json = File.ReadAllText(DataFile);
                return JsonConvert.DeserializeObject<List<GraduateRecord>>(json) ?? new List<GraduateRecord>();
            }
            catch { return new List<GraduateRecord>(); }
        }

        public static void SaveData(List<GraduateRecord> records)
        {
            try
            {
                // Отладка: настройка для сохранения кириллицы в читаемом виде
                var settings = new JsonSerializerSettings
                {
                    Formatting = Formatting.Indented,
                    StringEscapeHandling = StringEscapeHandling.Default
                };
                string json = JsonConvert.SerializeObject(records, settings);
                File.WriteAllText(DataFile, json);
            }
            catch { }
        }
    }
}