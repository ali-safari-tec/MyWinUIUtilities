using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using Microsoft.UI.Xaml.Controls;
using MyWinUIUtilities.Navigation;

namespace MyWinUIUtilities.Navigation
{
    /// <summary>
    /// Defines a contract for navigation services used to manage page navigation,
    /// navigation history, transitions, and NavigationView integration.
    /// </summary>
    public interface INavigationServices : IDisposable
    {
        public event Action<IReadOnlyList<BreadcrumbItem>> BreadcrumbChanged;
        public Task NavigateFromBreadcrumb(BreadcrumbItem breadcrumb, NavigationTransition transition = NavigationTransition.Suppress);

        /// <summary>
        /// Handles item invocation from a <see cref="NavigationView"/> and navigates
        /// to the associated page.
        /// </summary>
        /// <param name="args">The invocation arguments raised by the NavigationView.</param>
        /// <param name="parameters">Optional parameters passed to the target page.</param>
        /// <param name="transition">The animation used during navigation.</param>
        public Task ItemsInvoked(NavigationViewItemInvokedEventArgs args, Dictionary<string, object> parameters = null, NavigationTransition transition = NavigationTransition.Default, int level = 0);

        /// <summary>
        /// Navigates to the application's main page and selects the corresponding
        /// menu item in the <see cref="NavigationView"/>.
        /// </summary>
        /// <param name="mainPage">The main page type to navigate to.</param>
        /// <param name="parameters">Optional parameters passed to the main page.</param>
        /// <param name="transition">The animation used during navigation.</param>
        public void SetMainPage(Type mainPage, Dictionary<string, object> parameters = null, NavigationTransition transition = NavigationTransition.Default);

        /// <summary>
        /// Sets the default settings page that appears when the NavigationView
        /// settings item is invoked.
        /// </summary>
        /// <param name="defaultSettingPage">The settings page type.</param>
        public void SetDefaultSettingPage(Type defaultSettingPage);

        /// <summary>
        /// Navigates to a page and automatically selects the related
        /// <see cref="NavigationViewItem"/> based on the page type.
        /// </summary>
        /// <param name="targetPage">The target page type.</param>
        /// <param name="parameters">Optional parameters passed to the page.</param>
        /// <param name="transition">The animation used during navigation.</param>
        public Task NavigateToPage(Type targetPage, Dictionary<string, object> parameters = null, NavigationTransition transition = NavigationTransition.Default, int level = 0);

        /// <summary>
        /// Navigates to a page without selecting any item in the NavigationView.
        /// Useful for external or internal navigation scenarios.
        /// </summary>
        /// <param name="targetPage">The target page type.</param>
        /// <param name="parameters">Optional parameters passed to the page.</param>
        /// <param name="transition">The animation used during navigation.</param>
        public Task ExternalNavigate(Type targetPage, Dictionary<string, object> parameters = null, NavigationTransition transition = NavigationTransition.Default, int level = 0);

        /// <summary>
        /// Navigates to a specific page and selects the provided
        /// <see cref="NavigationViewItem"/> in the NavigationView.
        /// </summary>
        /// <param name="targetPage">The target page type.</param>
        /// <param name="item">The NavigationViewItem to select during navigation.</param>
        /// <param name="parameters">Optional parameters passed to the page.</param>
        /// <param name="transition">The animation used during navigation.</param>
        public Task InternalNavigate(Type targetPage, NavigationViewItem item = null, Dictionary<string, object> parameters = null, NavigationTransition transition = NavigationTransition.Default, int level = 0);

        /// <summary>
        /// Navigates back to the previous page in the navigation history
        /// managed internally by the navigation service.
        /// </summary>
        /// <param name="transition">The animation used during navigation.</param>
        public Task GoBack(NavigationTransition transition = NavigationTransition.Default);

        /// <summary>
        /// Removes the most recent entry from the navigation history without
        /// performing a navigation action.
        /// </summary>
        public void ReloadCurrentPage(object parameter = null);
    }
}
