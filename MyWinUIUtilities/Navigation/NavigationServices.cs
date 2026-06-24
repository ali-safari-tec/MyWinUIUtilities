using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media.Animation;
using Microsoft.Windows.ApplicationModel.Resources;
using MyWinUIUtilities.Application.Settings;
using MyWinUIUtilities.Navigation;
using static MyWinUIUtilities.Navigation.NavigationServices;

namespace MyWinUIUtilities.Navigation
{
    public class BreadcrumbItem
    {
        public string Title { get; set; }

        public BreadCrumbRecord Record { get; set; }

        public bool IsLast { get; set; }
    }

    /// <summary>
    /// Specifies the animation used when navigating between pages.
    /// </summary>
    public enum NavigationTransition
    {
        /// <summary>
        /// Default transition animation (same as Entrance).
        /// </summary>
        Default,
        /// <summary>
        /// Page enters with the standard entrance animation.
        /// </summary>
        Entrance,
        /// <summary>
        /// Page opens with a drill‑in animation (zoom style).
        /// </summary>
        DrillIn,
        /// <summary>
        /// Page slides from the right side.
        /// </summary>
        SlideFromRight,
        /// <summary>
        /// Page slides from the left side.
        /// </summary>
        SlideFromLeft,
        /// <summary>
        /// No animation is used.
        /// </summary>
        Suppress
    }

    /// <summary>
    /// Provides navigation logic for a <see cref="NavigationView"/> and <see cref="Frame"/>.
    /// Manages navigation history, transitions, and page resolution.
    /// </summary>
    public partial class NavigationServices : INavigationServices
    {
        private bool _checkBack;
        private Type _defaultSettingType;
        private readonly Frame _frame;
        private readonly NavigationView _navigationView;
        public event Action<IReadOnlyList<BreadcrumbItem>> BreadcrumbChanged;
        private readonly Stack<NavigationRecord> _history = [];
        private readonly Stack<BreadCrumbRecord> _historyBreadCrumb = [];
        private readonly Dictionary<string, Type> _pageTypeCache = new(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<Frame, (Type TargetPage, Dictionary<string, object> Parameters)> _lastNavigation = [];
        public record BreadCrumbRecord(Type PageType, NavigationViewItem Item, Dictionary<string, object> Parameters, int Level);
        public record NavigationRecord(Type PageType, NavigationViewItem Item, Dictionary<string, object> Parameters, int Level);

        /// <summary>
        /// Identifies the NavigateTo attached property.
        /// This property binds a <see cref="NavigationViewItem"/> to a target page.
        /// </summary>
        public static readonly DependencyProperty NavigateToProperty
                = DependencyProperty.RegisterAttached("NavigateTo", typeof(string), typeof(NavigationServices), new PropertyMetadata(null, OnNavigateToChanged));


        /// <summary>
        /// Gets the target page name associated with a <see cref="NavigationViewItem"/>.
        /// </summary>
        /// <param name="obj">The dependency object.</param>
        /// <returns>The page name.</returns>
        public static string GetNavigationTo(DependencyObject obj)
        {
            return (string)obj.GetValue(NavigateToProperty);
        }

        /// <summary>
        /// Sets the target page name for a <see cref="NavigationViewItem"/>.
        /// </summary>
        /// <param name="obj">The dependency object.</param>
        /// <param name="value">The page name.</param>
        public static void SetNavigationTo(DependencyObject obj, string value)
        {
            obj.SetValue(NavigateToProperty, value);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NavigationServices"/> class.
        /// </summary>
        /// <param name="navigationView">The navigation view that controls menu navigation.</param>
        /// <param name="frame">The frame that hosts pages.</param>
        public NavigationServices(NavigationView navigationView, Frame frame)
        {
            ArgumentNullException.ThrowIfNull(navigationView, nameof(navigationView));
            ArgumentNullException.ThrowIfNull(frame, nameof(frame));

            _frame = frame;
            _navigationView = navigationView;
        }

        /// <summary>
        /// Handles item invocation from a <see cref="NavigationView"/>.
        /// Navigates to the page associated with the selected item.
        /// </summary>
        /// <param name="args">NavigationView invocation arguments.</param>
        /// <param name="parameters">Optional navigation parameters.</param>
        /// <param name="transition">Navigation animation.</param>
        public async Task ItemsInvoked(NavigationViewItemInvokedEventArgs args, Dictionary<string, object> parameters = null, NavigationTransition transition = NavigationTransition.Default, int level = 0)
        {
            ArgumentNullException.ThrowIfNull(args, nameof(args));

            if (!await CheckNavigationGuardAsync()) return;

            if (!_checkBack)
            {
                if (args.IsSettingsInvoked)
                {
                    NavigateInternal(_defaultSettingType, parameters, transition, level);
                }
                else
                {
                    if (args.InvokedItemContainer is not NavigationViewItem selectedItem) return;

                    var targetPage = selectedItem.Tag.ToString() ?? throw new InvalidOperationException("There is no tag for invoked item.");
                    var targetPageType = ResolvePageType(targetPage) ?? throw new InvalidOperationException("There is no type for selected page.");

                    NavigateInternal(targetPageType, parameters, transition, level);
                }
            }
        }

        /// <summary>
        /// Navigates to the main page and selects the corresponding menu item.
        /// </summary>
        /// <param name="mainPage">The page type.</param>
        /// <param name="parameters">Optional navigation parameters.</param>
        /// <param name="transition">Navigation animation.</param>
        public void SetMainPage(Type mainPage, Dictionary<string, object> parameters = null, NavigationTransition transition = NavigationTransition.Default)
        {
            ArgumentNullException.ThrowIfNull(mainPage, nameof(mainPage));

            var selectItem = _navigationView.MenuItems.OfType<NavigationViewItem>().Concat(_navigationView.FooterMenuItems.OfType<NavigationViewItem>()).FirstOrDefault(item => (item.Tag is string tag && tag.Contains(mainPage.Name, StringComparison.OrdinalIgnoreCase)));
            if (selectItem is not null) _navigationView.SelectedItem = selectItem;

            NavigateInternal(mainPage, parameters, transition);
        }

        /// <summary>
        /// Sets the default settings page used when the settings item is invoked.
        /// </summary>
        /// <param name="defaultSettingPage">The settings page type.</param>
        public void SetDefaultSettingPage(Type defaultSettingPage)
        {
            ArgumentNullException.ThrowIfNull(defaultSettingPage, nameof(defaultSettingPage));

            _defaultSettingType = defaultSettingPage;
        }

        /// <summary>
        /// Navigates to a page and selects the related navigation item.
        /// </summary>
        /// <param name="targetPage">Target page type.</param>
        /// <param name="parameters">Optional navigation parameters.</param>
        /// <param name="transition">Navigation animation.</param>
        public async Task NavigateToPage(Type targetPage, Dictionary<string, object> parameters = null, NavigationTransition transition = NavigationTransition.Default, int level = 0)
        {
            ArgumentNullException.ThrowIfNull(targetPage, nameof(targetPage));
            if (!await CheckNavigationGuardAsync()) return;

            var selectItem = _navigationView.MenuItems.OfType<NavigationViewItem>().Concat(_navigationView.FooterMenuItems.OfType<NavigationViewItem>()).FirstOrDefault(item => (item.Tag is string tag && tag.Contains(targetPage.Name, StringComparison.OrdinalIgnoreCase))) ?? throw new InvalidOperationException($"An unexpected error while get selected item.");

            NavigateInternal(targetPage, parameters, transition, level);
        }

        /// <summary>
        /// Navigates to a page without selecting any item in the navigation view.
        /// </summary>
        /// <param name="targetPage">Target page type.</param>
        /// <param name="parameters">Optional navigation parameters.</param>
        /// <param name="transition">Navigation animation.</param>
        public async Task ExternalNavigate(Type targetPage, Dictionary<string, object> parameters = null, NavigationTransition transition = NavigationTransition.Default, int level = 0)
        {
            ArgumentNullException.ThrowIfNull(targetPage, nameof(targetPage));
            if (!await CheckNavigationGuardAsync()) return;

            _navigationView.SelectedItem = null;
            NavigateInternal(targetPage, parameters, transition, level);
        }

        /// <summary>
        /// Navigates to a page and sets the provided navigation item as selected.
        /// </summary>
        /// <param name="targetPage">Target page type.</param>
        /// <param name="item">Navigation view item to select.</param>
        /// <param name="parameters">Optional navigation parameters.</param>
        /// <param name="transition">Navigation animation.</param>
        public async Task InternalNavigate(Type targetPage, NavigationViewItem item = null, Dictionary<string, object> parameters = null, NavigationTransition transition = NavigationTransition.Default, int level = 0)
        {
            ArgumentNullException.ThrowIfNull(targetPage, nameof(targetPage));

            if (!await CheckNavigationGuardAsync()) return;

            _navigationView.SelectedItem = item;
            NavigateInternal(targetPage, parameters, transition, level);
        }

        /// <summary>
        /// Navigates to the previous page in the navigation history.
        /// </summary>
        /// <param name="transition">Navigation animation.</param>
        public async Task GoBack(NavigationTransition transition = NavigationTransition.Default)
        {
            if (_history.Count <= 1) return;

            if (!await CheckNavigationGuardAsync()) return;

            _checkBack = true;

            _history.Pop();

            var last = _history.Peek();
            var navigationTransition = ConvertTransition(transition);

            while (_historyBreadCrumb.Count > 0 && _historyBreadCrumb.Peek().PageType != last.PageType)
            {
                _historyBreadCrumb.Pop();
            }

            if (_historyBreadCrumb.Count == 0)
            {
                _historyBreadCrumb.Push(new BreadCrumbRecord(
                    last.PageType,
                    last.Item,
                    last.Parameters,
                    last.Level));
            }

            _navigationView.SelectedItem = last.Item;
            _frame?.Navigate(last.PageType, last.Parameters, navigationTransition);
            _lastNavigation[_frame] = (last.PageType, last.Parameters);
            LocalSettingsStorage.Save("AppLastNavigation", last.PageType.Name);

            UpdateBackButtonState();
            RaiseBreadcrumbChanged();

            _checkBack = false;
        }

        /// <summary>
        /// Removes the last entry from the navigation history without navigating.
        /// </summary>
        public void ReloadCurrentPage(object parameter = null)
        {
            if (_history.Count <= 1) return;

            var current = _history.Peek();

            var currentParameter = parameter ?? current.Parameters;

            _frame.Navigate(current.PageType, currentParameter, new SuppressNavigationTransitionInfo());

            RaiseBreadcrumbChanged();
        }

        /// <summary>
        /// Releases resources used by the navigation service.
        /// </summary>
        public void Dispose()
        {
            _history.Clear();
            _lastNavigation.Clear();
            _pageTypeCache.Clear();

            GC.SuppressFinalize(this);
        }

        public async Task NavigateFromBreadcrumb(BreadcrumbItem breadcrumb, NavigationTransition transition = NavigationTransition.Suppress)
        {
            ArgumentNullException.ThrowIfNull(breadcrumb);

            if (!await CheckNavigationGuardAsync()) return;

            var target = breadcrumb.Record;

            if (_lastNavigation.TryGetValue(_frame, out var lastItem) && lastItem.TargetPage == target.PageType && AreDictionariesEqual(lastItem.Parameters, target.Parameters)) return;

            // remove newer history items
            while (_historyBreadCrumb.Count > 0)
            {
                var current = _historyBreadCrumb.Peek();

                if (current.PageType == target.PageType)
                    break;

                _historyBreadCrumb.Pop();
            }

            while (_history.Count > 0)
            {
                var h = _history.Peek();

                if (h.PageType == target.PageType)
                    break;

                _history.Pop();
            }

            _checkBack = true;

            var navigationTransition = ConvertTransition(transition);

            _navigationView.SelectedItem = target.Item;

            _frame.Navigate(
                target.PageType,
                target.Parameters,
                navigationTransition);

            _lastNavigation[_frame] = (target.PageType, target.Parameters);
            LocalSettingsStorage.Save("AppLastNavigation", target.PageType.Name);

            UpdateBackButtonState();

            RaiseBreadcrumbChanged();

            _checkBack = false;
        }

        private async Task<bool> CheckNavigationGuardAsync()
        {
            if (_frame.Content is INavigationGuard guard)
                return await guard.CanLeaveAsync();

            return true;
        }

        private void RaiseBreadcrumbChanged()
        {
            var loader = new ResourceLoader();
            var items = _historyBreadCrumb
                    .Reverse()
                    .Select(h =>
                    {
                        string title;

                        if (h.Item?.Content is string navTitle && !string.IsNullOrWhiteSpace(navTitle))
                        {
                            title = navTitle;
                        }
                        else
                        {
                            string key = h.PageType.Name;
                            title = loader.GetString(key);

                            if (string.IsNullOrWhiteSpace(title))
                            {
                                title = key.Replace("Page", "");
                            }
                        }

                        return new BreadcrumbItem
                        {
                            Title = title,
                            Record = h
                        };
                    })
                    .ToList();

            for (int i = 0; i < items.Count; i++)
            {
                items[i].IsLast = i == items.Count - 1;
            }

            BreadcrumbChanged?.Invoke(items);
        }

        /// <summary>
        /// Converts a <see cref="NavigationTransition"/> value to a WinUI transition object.
        /// </summary>
        /// <param name="transition">Transition type.</param>
        /// <returns>A <see cref="NavigationTransitionInfo"/> instance.</returns>
        private static NavigationTransitionInfo ConvertTransition(NavigationTransition transition)
        {
            NavigationTransitionInfo navigationTransition = new EntranceNavigationTransitionInfo();

            switch (transition)
            {
                case NavigationTransition.Entrance:
                    navigationTransition = new EntranceNavigationTransitionInfo();
                    break;
                case NavigationTransition.DrillIn:
                    navigationTransition = new DrillInNavigationTransitionInfo();
                    break;
                case NavigationTransition.SlideFromRight:
                    navigationTransition = new SlideNavigationTransitionInfo { Effect = SlideNavigationTransitionEffect.FromRight };
                    break;
                case NavigationTransition.SlideFromLeft:
                    navigationTransition = new SlideNavigationTransitionInfo { Effect = SlideNavigationTransitionEffect.FromLeft };
                    break;
                case NavigationTransition.Suppress:
                    navigationTransition = new SuppressNavigationTransitionInfo();
                    break;
                case NavigationTransition.Default:
                    navigationTransition = new EntranceNavigationTransitionInfo();
                    break;
                default:
                    break;
            }

            return navigationTransition;
        }

        /// <summary>
        /// Performs the navigation operation.
        /// Handles history tracking and prevents duplicate navigation.
        /// </summary>
        /// <param name="targetPageType">Target page type.</param>
        /// <param name="parameters">Optional navigation parameters.</param>
        /// <param name="transition">Navigation animation.</param>
        private void NavigateInternal(Type targetPageType, Dictionary<string, object> parameters = null, NavigationTransition transition = NavigationTransition.Default, int level = 0)
        {
            ArgumentNullException.ThrowIfNull(targetPageType, nameof(targetPageType));

            if (_lastNavigation.TryGetValue(_frame, out var lastItem) && lastItem.TargetPage == targetPageType && AreDictionariesEqual(lastItem.Parameters, parameters)) return;

            bool navigated;
            var navigationTransition = ConvertTransition(transition);

            if (parameters is null || parameters.Count == 0) navigated = _frame.Navigate(targetPageType, null, navigationTransition);
            else navigated = _frame.Navigate(targetPageType, parameters, navigationTransition);


            if (navigated)
            {
                _lastNavigation[_frame] = (targetPageType, parameters);
                LocalSettingsStorage.Save("AppLastNavigation", targetPageType.Name);
                if (_historyBreadCrumb.TryPeek(out var topcrumbl))
                {
                    if (level <= topcrumbl.Level)
                    {
                        while (_historyBreadCrumb.Count > 0 && _historyBreadCrumb.Peek().Level >= level)
                            _historyBreadCrumb.Pop();
                    }
                }
                if (_history.TryPeek(out var top) && top.PageType == targetPageType) return;

                var item = _navigationView.SelectedItem as NavigationViewItem;

                _history.Push(new NavigationRecord(targetPageType, item, parameters, level));
                _historyBreadCrumb.Push(new BreadCrumbRecord(targetPageType, item, parameters, level));

                RaiseBreadcrumbChanged();
                UpdateBackButtonState();
            }
        }

        private void UpdateBackButtonState()
        {
            _navigationView.IsBackEnabled = _history.Count > 1;
        }

        private static void OnNavigateToChanged(DependencyObject obj, DependencyPropertyChangedEventArgs args)
        {
            if (obj is NavigationViewItem item && args.NewValue is string pagePath && !string.IsNullOrEmpty(pagePath))
            {
                item.Tag = pagePath;
            }
        }

        /// <summary>
        /// Resolves a page type by its name and caches the result.
        /// </summary>
        /// <param name="pageName">Page name.</param>
        /// <returns>The page type if found.</returns>
        private Type ResolvePageType(string pageName)
        {
            ArgumentNullException.ThrowIfNull(pageName, nameof(pageName));

            if (_pageTypeCache.TryGetValue(pageName, out var cachedType)) return cachedType;

            var entryAssembly = Assembly.GetEntryAssembly() ?? throw new ArgumentNullException($"The assembly for ({pageName}) was null.");
            var pageType = entryAssembly.GetTypes().FirstOrDefault(t => t.Name.Equals(pageName, StringComparison.OrdinalIgnoreCase));

            if (pageType is not null) _pageTypeCache[pageName] = pageType;

            return pageType;
        }

        /// <summary>
        /// Determines whether two parameter dictionaries are equal.
        /// </summary>
        /// <param name="dictionarySample_1">First dictionary.</param>
        /// <param name="dictionarySample_2">Second dictionary.</param>
        /// <returns>True if both dictionaries contain the same keys and values.</returns>
        private static bool AreDictionariesEqual(Dictionary<string, object> dictionarySample_1, Dictionary<string, object> dictionarySample_2)
        {
            if (dictionarySample_1 is null && dictionarySample_2 is null) return true;
            if (dictionarySample_1 is null || dictionarySample_2 is null) return false;
            if (dictionarySample_1.Count != dictionarySample_2.Count) return false;

            foreach (var keyValueProperty in dictionarySample_1)
            {
                if (!dictionarySample_2.TryGetValue(keyValueProperty.Key, out var value) || !Equals(keyValueProperty.Value, value))
                {
                    return false;
                }
            }
            return true;
        }
    }
}