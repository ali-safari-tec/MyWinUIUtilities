using System.ComponentModel;
using Microsoft.Windows.ApplicationModel.Resources;
using Microsoft.Windows.Globalization;

namespace MyWinUIUtilities.Tools
{
    /// <summary>
    /// Provides runtime language switching and resource lookup
    /// for localized application strings.
    /// </summary>
    public partial class LocalizationManager : INotifyPropertyChanged
    {
        /// <summary>
        /// Gets the singleton instance of the <see cref="LocalizationManager"/>.
        /// </summary>
        public static LocalizationManager Instance { get; } = new();

        private ResourceLoader _loader = new();

        /// <summary>
        /// Gets a localized string using the specified resource key.
        /// </summary>
        /// <param name="key">The resource key.</param>
        /// <returns>
        /// The localized string if found; otherwise the key itself.
        /// </returns>
        public string this[string key] => _loader.GetString(key) ?? key;

        /// <summary>
        /// Occurs when a localized value changes.
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        /// Changes the application's primary language at runtime.
        /// </summary>
        /// <param name="lang">The language code (e.g., "en-US", "fa-IR").</param>
        public void ChangeLanguage(string lang)
        {
            ApplicationLanguages.PrimaryLanguageOverride = lang;

            _loader = new();

            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Item[]"));
        }

    }
}
