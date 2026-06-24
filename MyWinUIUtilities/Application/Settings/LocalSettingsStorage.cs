using System;
using Microsoft.Windows.Storage;
using Windows.UI;

namespace MyWinUIUtilities.Application.Settings
{
    public class LocalSettingsStorage
    {
        private static readonly ApplicationDataContainer localSettings = ApplicationData.GetDefault().LocalSettings;

        public static void Save<T>(string key, T value)
        {
            Type type = typeof(T);

            try
            {
                if (value == null)
                {
                    localSettings.Values[key] = null;
                    return;
                }

                // native supported types
                if (IsPrimitive(type))
                {
                    localSettings.Values[key] = value;
                    return;
                }

                // enum
                if (type.IsEnum)
                {
                    localSettings.Values[key] = value.ToString();
                    return;
                }

                // Color
                if (value is Color color)
                {
                    localSettings.Values[key] =
                        $"{color.A},{color.R},{color.G},{color.B}";
                    return;
                }

                // TimeSpan
                if (value is DateTime dt)
                {
                    localSettings.Values[key] = dt.Ticks;
                    return;
                }

                throw new NotSupportedException($"Type {type.Name} is not supported in LocalSettingsStorage.");
            }
            catch
            {
                throw new NotSupportedException($"Type {type.Name} is not supported in LocalSettingsStorage.");
            }
        }

        public static T Load<T>(string key)
        {
            Type type = typeof(T);

            try
            {
                if (!localSettings.Values.TryGetValue(key, out object value))
                    return default;

                if (value == null)
                    return default;


                if (value is T direct)
                    return direct;

                if (type.IsEnum)
                {
                    if (Enum.TryParse(type, value.ToString(), out var enumValue))
                        return (T)enumValue;
                }

                if (type == typeof(Color))
                {
                    var parts = value.ToString().Split(',');

                    if (parts.Length == 4 &&
                        byte.TryParse(parts[0], out var a) &&
                        byte.TryParse(parts[1], out var r) &&
                        byte.TryParse(parts[2], out var g) &&
                        byte.TryParse(parts[3], out var b))
                    {
                        return (T)(object)Color.FromArgb(a, r, g, b);
                    }
                }

                if (type == typeof(DateTime))
                {
                    long ticks = Convert.ToInt64(value);
                    return (T)(object)new DateTime(ticks);
                }

                throw new NotSupportedException($"Type {type.Name} is not supported in LocalSettingsStorage.");
            }
            catch
            {
                throw new NotSupportedException($"Type {type.Name} is not supported in LocalSettingsStorage.");
            }
        }

        public static void Remove(string key)
        {
            localSettings.Values.Remove(key);
        }

        public static bool Contains(string key)
        {
            return localSettings.Values.ContainsKey(key);
        }

        public static T LoadOrCreate<T>(string key, T defaultValue)
        {
            if (!Contains(key))
            {
                Save(key, defaultValue);
                return defaultValue;
            }
            return Load<T>(key);
        }

        private static bool IsPrimitive(Type type)
        {
            return type == typeof(string) ||
                   type == typeof(bool) ||
                   type == typeof(int) ||
                   type == typeof(uint) ||
                   type == typeof(long) ||
                   type == typeof(ulong) ||
                   type == typeof(double) ||
                   type == typeof(float) ||
                   type == typeof(DateTime);
        }
    }
}
