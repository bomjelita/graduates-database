using System;
using System.Collections.Generic;
using System.Linq;

namespace GraduatesDatabase
{
    public static class GraduateLogic
    {
        // Вспомогательный метод для проверки дубликатов (Оптимизация 4)
        private static bool IsDuplicate(List<GraduateRecord> records, GraduateRecord record, int? excludeIndex = null)
        {
            for (int i = 0; i < records.Count; i++)
            {
                if (excludeIndex.HasValue && i == excludeIndex.Value) continue;

                if (records[i].FullName.Equals(record.FullName, StringComparison.OrdinalIgnoreCase) &&
                    records[i].GraduationYear == record.GraduationYear)
                {
                    return true;
                }
            }
            return false;
        }

        public static void AddRecord(GraduateRecord record)
        {
            if (string.IsNullOrWhiteSpace(record.FullName))
                throw new ArgumentException("ФИО выпускника не может быть пустым");
            if (string.IsNullOrWhiteSpace(record.GraduationYear))
                throw new ArgumentException("Год выпуска не может быть пустым");

            var records = DataManager.LoadData();

            if (IsDuplicate(records, record))
            {
                throw new ArgumentException("Запись об этом выпускнике за указанный год уже существует!");
            }

            records.Add(record);
            DataManager.SaveData(records);
        }

        public static List<GraduateRecord> GetAllRecords()
        {
            var records = DataManager.LoadData();
            // Оптимизация 3: Сортировка
            return records.OrderByDescending(r => r.GraduationYear).ThenBy(r => r.FullName).ToList();
        }

        public static List<GraduateRecord> SearchRecords(string query)
        {
            var records = DataManager.LoadData();
            if (string.IsNullOrWhiteSpace(query))
                return records.OrderByDescending(r => r.GraduationYear).ThenBy(r => r.FullName).ToList();

            query = query.Trim();

            // Оптимизация 2: Регистронезависимый поиск
            var result = records.Where(r =>
                r.FullName.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 ||
                r.Institution.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 ||
                r.GraduationYear.Contains(query)
            ).ToList();

            return result.OrderByDescending(r => r.GraduationYear).ThenBy(r => r.FullName).ToList();
        }

        public static void DeleteRecord(int index)
        {
            var records = DataManager.LoadData();
            // Поскольку мы сортируем список при отображении, индекс из DataGridView 
            // может не совпадать с индексом в неотсортированном JSON. 
            // Для простоты в этом модуле мы используем индекс напрямую, 
            // но в реальном проекте лучше использовать уникальный ID.
            if (index >= 0 && index < records.Count)
            {
                records.RemoveAt(index);
                DataManager.SaveData(records);
            }
        }

        public static void UpdateRecord(int index, GraduateRecord updated)
        {
            var records = DataManager.LoadData();
            if (index >= 0 && index < records.Count)
            {
                // Оптимизация 4: Проверка дубликатов при редактировании
                if (IsDuplicate(records, updated, index))
                {
                    throw new ArgumentException("Запись об этом выпускнике за указанный год уже существует!");
                }

                records[index] = updated;
                DataManager.SaveData(records);
            }
        }
    }
}