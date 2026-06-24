using System;
using Microsoft.UI.Xaml;
using System.ComponentModel;
using System.Globalization;

namespace MyWinUIUtilities.Tools
{
    /// <summary>
    /// Provides a configurable clock for displaying Persian (Shamsi) and Gregorian
    /// date and time in different formats.
    /// </summary>
    public partial class ClockView : INotifyPropertyChanged, IDisposable
    {
        private readonly PersianCalendar _persianCalendar = new();
        private readonly DispatcherTimer _timer;
        private readonly EventHandler<object> _tickHandler;

        /// <summary>
        /// Occurs when a property value changes.
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;



        private string _hourMinute12Short;
        public string HourMinute12Short
        {
            get => _hourMinute12Short;
            private set => SetProperty(ref _hourMinute12Short, value, nameof(HourMinute12Short));
        }

        private string _persianHourMinute12Short;
        public string PersianHourMinute12Short
        {
            get => _persianHourMinute12Short;
            private set => SetProperty(ref _persianHourMinute12Short, value, nameof(PersianHourMinute12Short));
        }

        private string _hourMinute12;
        public string HourMinute12
        {
            get => _hourMinute12;
            private set => SetProperty(ref _hourMinute12, value, nameof(HourMinute12));
        }

        private string _hourMinuteSecond12Short;
        public string HourMinuteSecond12Short
        {
            get => _hourMinuteSecond12Short;
            private set => SetProperty(ref _hourMinuteSecond12Short, value, nameof(HourMinuteSecond12Short));
        }

        private string _hourMinuteSecond12;
        public string HourMinuteSecond12
        {
            get => _hourMinuteSecond12;
            private set => SetProperty(ref _hourMinuteSecond12, value, nameof(HourMinuteSecond12));
        }

        private string _hourMinute24Short;
        public string HourMinute24Short
        {
            get => _hourMinute24Short;
            private set => SetProperty(ref _hourMinute24Short, value, nameof(HourMinute24Short));
        }

        private string _hourMinute24;
        public string HourMinute24
        {
            get => _hourMinute24;
            private set => SetProperty(ref _hourMinute24, value, nameof(HourMinute24));
        }

        private string _hourMinuteSecond24Short;
        public string HourMinuteSecond24Short
        {
            get => _hourMinuteSecond24Short;
            private set => SetProperty(ref _hourMinuteSecond24Short, value, nameof(HourMinuteSecond24Short));
        }

        private string _hourMinuteSecond24;
        public string HourMinuteSecond24
        {
            get => _hourMinuteSecond24;
            private set => SetProperty(ref _hourMinuteSecond24, value, nameof(HourMinuteSecond24));
        }

        private string _yearMonthDay;
        public string YearMonthDay
        {
            get => _yearMonthDay;
            private set => SetProperty(ref _yearMonthDay, value, nameof(YearMonthDay));
        }

        private string _dayMonthYear;
        public string DayMonthYear
        {
            get => _dayMonthYear;
            private set => SetProperty(ref _dayMonthYear, value, nameof(DayMonthYear));
        }

        private string _shortDayShortMonth;
        public string ShortDayShortMonth
        {
            get => _shortDayShortMonth;
            private set => SetProperty(ref _shortDayShortMonth, value, nameof(ShortDayShortMonth));
        }

        private string _fullDayFullMonth;
        public string FullDayFullMonth
        {
            get => _fullDayFullMonth;
            private set => SetProperty(ref _fullDayFullMonth, value, nameof(FullDayFullMonth));
        }

        private string _fullDateWithDay;
        public string FullDateWithDay
        {
            get => _fullDateWithDay;
            private set => SetProperty(ref _fullDateWithDay, value, nameof(FullDateWithDay));
        }

        private string _shortDayName;
        public string ShortDayName
        {
            get => _shortDayName;
            private set => SetProperty(ref _shortDayName, value, nameof(ShortDayName));
        }

        private string _fullDayName;
        public string FullDayName
        {
            get => _fullDayName;
            private set => SetProperty(ref _fullDayName, value, nameof(FullDayName));
        }

        private string _shortMonthName;
        public string ShortMonthName
        {
            get => _shortMonthName;
            private set => SetProperty(ref _shortMonthName, value, nameof(ShortMonthName));
        }

        private string _fullMonthName;
        public string FullMonthName
        {
            get => _fullMonthName;
            private set => SetProperty(ref _fullMonthName, value, nameof(FullMonthName));
        }

        private string _utcOffset;
        public string UtcOffset
        {
            get => _utcOffset;
            private set => SetProperty(ref _utcOffset, value, nameof(UtcOffset));
        }

        private string _persianDate;
        public string PersianDate
        {
            get => _persianDate;
            private set => SetProperty(ref _persianDate, value, nameof(PersianDate));
        }

        private string _persianDayName;
        public string PersianDayName
        {
            get => _persianDayName;
            private set => SetProperty(ref _persianDayName, value, nameof(PersianDayName));
        }

        private string _persianMonthName;
        public string PersianMonthName
        {
            get => _persianMonthName;
            private set => SetProperty(ref _persianMonthName, value, nameof(PersianMonthName));
        }

        private string _persianShortDateWithDay;
        public string PersianShortDateWithDay
        {
            get => _persianShortDateWithDay;
            private set => SetProperty(ref _persianShortDateWithDay, value, nameof(PersianShortDateWithDay));
        }

        private string _persianFullDateWithDay;
        public string PersianFullDateWithDay
        {
            get => _persianFullDateWithDay;
            private set => SetProperty(ref _persianFullDateWithDay, value, nameof(PersianFullDateWithDay));
        }


        /// <summary>
        /// Initializes a new instance of the <see cref="ClockView"/> class,
        /// starts the internal timer, and begins updating the formatted date/time string.
        /// </summary>
        public ClockView()
        {
            _timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(1)
            };

            _tickHandler = (s, e) => UpdateTime();

            _timer.Tick += _tickHandler;
            _timer.Start();

            UpdateTime();
        }

        /// <summary>
        /// Releases resources and unsubscribes from time change events.
        /// </summary>
        public void Dispose()
        {
            _timer.Stop();
            _timer.Tick -= _tickHandler;

            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// Raises the <see cref="PropertyChanged"/> event.
        /// </summary>
        /// <param name="propertyName">Name of the changed property.</param>
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        /// <summary>
        /// Sets a property value and raises PropertyChanged.
        /// </summary>
        private void SetProperty(ref string field, string value, string propertyName)
        {
            if (field != value)
            {
                field = value;
                OnPropertyChanged(propertyName);
            }
        }

        /// <summary>
        /// Updates the formatted date/time string according to the current system time
        /// and the selected <see cref="DisplayMode"/>.
        /// </summary>
        private void UpdateTime()
        {
            DateTime now = DateTime.Now;

            string[] persianDay = ["یکشنبه", "دوشنبه", "‌سه‌شنبه", "چهارشنبه", "پنج‌شنبه‌", "جمعه", "شنبه"];
            string[] persianMonth = ["فروردین", "اردیبهشت", "‌خرداد", "تیر", "مرداد‌", "شهریور", "مهر", "آبان", "آذر", "‌دی", "بهمن", "اسفند‌"];
            string amPmFa = now.Hour >= 12 ? "ب.ظ" : "ق.ظ";

            string persianDayOfWeek = persianDay[(int)now.DayOfWeek];
            string persianMonthOfYear = persianMonth[_persianCalendar.GetMonth(now) - 1];
            string persianDayOfMonth = _persianCalendar.GetDayOfMonth(now).ToString("00");
            string persianYear = _persianCalendar.GetYear(now).ToString();
            string persianDate = $"{persianYear}/{_persianCalendar.GetMonth(now):00}/{persianDayOfMonth}";

            HourMinute12Short = now.ToString("h:mm tt");
            PersianHourMinute12Short = $"{amPmFa} {now:h:mm}";
            HourMinute12 = now.ToString("hh:mm tt");
            HourMinuteSecond12Short = now.ToString("h:mm:ss tt");
            HourMinuteSecond12 = now.ToString("hh:mm:ss tt");
            HourMinute24Short = now.ToString("H:mm");
            HourMinute24 = now.ToString("HH:mm");
            HourMinuteSecond24Short = now.ToString("H:mm:ss");
            HourMinuteSecond24 = now.ToString("HH:mm:ss");
            YearMonthDay = now.ToString("yyyy/MM/dd");
            DayMonthYear = now.ToString("dd/MM/yyyy");
            ShortDayShortMonth = now.ToString("ddd, d MMM");
            FullDayFullMonth = now.ToString("dddd, d MMMM");
            FullDateWithDay = now.ToString("dddd, MMMM d, yyyy");
            ShortDayName = now.ToString("ddd");
            FullDayName = now.ToString("dddd");
            ShortMonthName = now.ToString("MMM");
            FullMonthName = now.ToString("MMMM");
            UtcOffset = now.ToString("zzz");
            PersianDate = persianDate;
            PersianDayName = persianDayOfWeek;
            PersianMonthName = persianMonthOfYear;
            PersianShortDateWithDay = $"{persianDayOfWeek}، {persianDayOfMonth} {persianMonthOfYear}";
            PersianFullDateWithDay = $"{persianDayOfWeek}، {persianMonthOfYear} {persianDayOfMonth}، {persianYear}";
        }

    }
}
