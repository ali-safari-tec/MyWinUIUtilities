using System;
using System.Collections.Concurrent;
using System.Text.Json;
using System.Threading.Tasks;
using Windows.Storage;
using Windows.UI;

namespace MyWinUIUtilities.Application.Settings
{
    public class LocalFolderStorage
    {
        private static readonly StorageFolder folder = ApplicationData.Current.LocalFolder;

        private static readonly ConcurrentDictionary<string, object> memoryCache = [];

        private static readonly JsonSerializerOptions jsonOptions = new()
        {
            WriteIndented = false,
            AllowTrailingCommas = true,
            PropertyNameCaseInsensitive = true
        };

        private static string GetFileName(string key) => key + ".json";

        // ----- Save (Async)
        public static async Task SaveAsync<T>(string key, T value)
        {
            memoryCache[key] = value;

            string fileName = GetFileName(key);
            string json = Serialize(value);

            StorageFile file = await folder.CreateFileAsync(
                fileName,
                CreationCollisionOption.ReplaceExisting);

            await FileIO.WriteTextAsync(file, json);
        }

        // ----- Load (Async)
        public static async Task<T> LoadAsync<T>(string key)
        {
            if (memoryCache.TryGetValue(key, out object cached))
                return (T)cached;

            string fileName = GetFileName(key);

            try
            {
                StorageFile file = await folder.GetFileAsync(fileName);
                string json = await FileIO.ReadTextAsync(file);

                T value = Deserialize<T>(json);

                memoryCache[key] = value;
                return value;
            }
            catch
            {
                return default;
            }
        }

        // ----- Contains
        public static async Task<bool> ContainsAsync(string key)
        {
            try
            {
                await folder.GetFileAsync(GetFileName(key));
                return true;
            }
            catch
            {
                return false;
            }
        }

        // ----- Remove
        public static async Task RemoveAsync(string key)
        {
            memoryCache.TryRemove(key, out _);

            try
            {
                StorageFile file = await folder.GetFileAsync(GetFileName(key));
                await file.DeleteAsync();
            }
            catch
            {
                // ignore
            }
        }

        // ----- Clear All Settings
        public static async Task ClearAsync()
        {
            memoryCache.Clear();

            var files = await folder.GetFilesAsync();
            foreach (var file in files)
                await file.DeleteAsync();
        }

        // ----- Serialization Logic
        private static string Serialize<T>(T value)
        {
            if (value is null)
                return null;

            if (value is Color c)
                return $"{c.A},{c.R},{c.G},{c.B}";

            if (typeof(T).IsEnum)
                return value.ToString();

            if (typeof(T) == typeof(TimeSpan))
                return ((TimeSpan)(object)value).Ticks.ToString();

            return JsonSerializer.Serialize(value, jsonOptions);
        }

        private static T Deserialize<T>(string json)
        {
            if (json == null)
                return default;

            Type type = typeof(T);

            if (type == typeof(Color))
            {
                var p = json.Split(',');
                return (T)(object)Color.FromArgb(
                    byte.Parse(p[0]),
                    byte.Parse(p[1]),
                    byte.Parse(p[2]),
                    byte.Parse(p[3]));
            }

            if (type.IsEnum)
                return (T)Enum.Parse(type, json);

            if (type == typeof(TimeSpan))
                return (T)(object)new TimeSpan(long.Parse(json));

            return JsonSerializer.Deserialize<T>(json, jsonOptions);
        }
    }
}
