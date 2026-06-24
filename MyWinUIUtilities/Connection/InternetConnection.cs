using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Microsoft.UI;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml.Media;
using Windows.Networking.Connectivity;

namespace MyWinUIUtilities.Connection
{
    /// <summary>
    /// Represents the type of network connection currently in use.
    /// </summary>
    public enum NetworkConnectionType
    {
        /// <summary>
        /// No active network connection.
        /// </summary>
        Disconnected,
        /// <summary>
        /// Connected through a WiFi network.
        /// </summary>
        WiFi,
        /// <summary>
        /// Connected through a wired Ethernet connection.
        /// </summary>
        Ethernet,
        /// <summary>
        /// Connected through a cellular mobile network.
        /// </summary>
        Cellular,
        /// <summary>
        /// Connected through an unidentified or unsupported network type.
        /// </summary>
        Other
    }

    /// <summary>
    /// Represents the current network connectivity status.
    /// </summary>
    public class NetworkStatus
    {
        /// <summary>
        /// Gets or sets a value indicating whether the device has internet access.
        /// </summary>
        public bool IsConnected { get; set; }
        /// <summary>
        /// Gets or sets the detected type of network connection.
        /// </summary>
        public NetworkConnectionType Type { get; set; }
    }

    /// <summary>
    /// ViewModel that exposes network connectivity information
    /// for UI binding in WinUI applications.
    /// </summary>
    public partial class NetworkStatusViewModel : INotifyPropertyChanged
    {
        private readonly DispatcherQueue _dispatcher;

        private static readonly Brush ActiveBrush = new SolidColorBrush(Colors.DeepSkyBlue);
        private static readonly Brush InactiveBrush = new SolidColorBrush(Colors.Gray);

        /// <summary>
        /// Gets a value indicating whether the device is currently connected to the internet.
        /// </summary>
        public bool IsConnected { get; private set; }

        private NetworkConnectionType _type;

        /// <summary>
        /// Gets the current network connection type.
        /// </summary>
        public NetworkConnectionType Type
        {
            get => _type;
            private set
            {
                _type = value; OnPropertyChanged();
                OnPropertyChanged(nameof(IconGlyph));
                OnPropertyChanged(nameof(IconBrush));
                OnPropertyChanged(nameof(StatusTextEN));
                OnPropertyChanged(nameof(StatusTextFA));
            }
        }

        /// <summary>
        /// Gets the glyph icon representing the current network type.
        /// </summary>
        public string IconGlyph
        {
            get
            {
                return Type switch
                {
                    NetworkConnectionType.WiFi => "\uE701",
                    NetworkConnectionType.Ethernet => "\uE839",
                    _ => "\uE774"
                };
            }
        }

        /// <summary>
        /// Gets the brush used to display the network icon.
        /// </summary>
        public Brush IconBrush
        {
            get
            {
                return Type switch
                {
                    NetworkConnectionType.WiFi => ActiveBrush,
                    NetworkConnectionType.Ethernet => ActiveBrush,
                    _ => InactiveBrush
                };
            }
        }

        /// <summary>
        /// Gets the English text describing the connection status.
        /// </summary>
        public string StatusTextEN
        {
            get
            {
                return Type switch
                {
                    NetworkConnectionType.WiFi => "WiFi Connected",
                    NetworkConnectionType.Ethernet => "Ethernet Connected",
                    _ => "Disconnected"
                };
            }
        }

        /// <summary>
        /// Gets the Persian text describing the connection status.
        /// </summary>
        public string StatusTextFA
        {
            get
            {
                return Type switch
                {
                    NetworkConnectionType.WiFi => "اتصال از طریق وای فای",
                    NetworkConnectionType.Ethernet => "اتصال از طریق کابل",
                    _ => "بدون اتصال"
                };
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NetworkStatusViewModel"/> class.
        /// </summary>
        /// <param name="dispatcher">
        /// The dispatcher queue used to update UI-bound properties on the UI thread.
        /// </param>
        public NetworkStatusViewModel(DispatcherQueue dispatcher)
        {
            _dispatcher = dispatcher;

            Update(InternetConnection.GetStatus());
            InternetConnection.NetworkStatusChanged += NetworkChanged;
        }

        private void NetworkChanged(object sender, NetworkStatus status)
        {
            _dispatcher.TryEnqueue(() => Update(status));
        }

        private void Update(NetworkStatus status)
        {
            IsConnected = status.IsConnected;
            Type = status.Type;

            OnPropertyChanged(nameof(IsConnected));
        }

        /// <summary>
        /// Releases resources and unsubscribes from network change events.
        /// </summary>
        public void Dispose()
        {
            InternetConnection.NetworkStatusChanged -= NetworkChanged;
        }

        /// <summary>
        /// Occurs when a property value changes.
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        /// Raises the <see cref="PropertyChanged"/> event.
        /// </summary>
        /// <param name="name">The name of the changed property.</param>
        private void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    /// <summary>
    /// Provides utilities for monitoring the device's internet connectivity
    /// and notifying subscribers when the network status changes.
    /// </summary>
    public static class InternetConnection
    {
        /// <summary>
        /// Occurs when the network connectivity status changes.
        /// </summary>
        public static event EventHandler<NetworkStatus> NetworkStatusChanged;

        static InternetConnection()
        {
            NetworkInformation.NetworkStatusChanged += OnNetworkStatusChanged;
        }

        /// <summary>
        /// Handles system network status changes and raises the
        /// <see cref="NetworkStatusChanged"/> event.
        /// </summary>
        private static void OnNetworkStatusChanged(object sender)
        {
            var status = GetStatus();
            NetworkStatusChanged?.Invoke(null, status);
        }

        /// <summary>
        /// Retrieves the current network connectivity status.
        /// </summary>
        /// <returns>
        /// A <see cref="NetworkStatus"/> object describing the current
        /// connection state and network type.
        /// </returns>
        public static NetworkStatus GetStatus()
        {
            var profile = NetworkInformation.GetInternetConnectionProfile();

            if (profile is null)
            {
                return new NetworkStatus
                {
                    IsConnected = false,
                    Type = NetworkConnectionType.Disconnected
                };
            }

            bool isConnected =
                profile.GetNetworkConnectivityLevel() == NetworkConnectivityLevel.InternetAccess;

            NetworkConnectionType type = NetworkConnectionType.Other;

            if (!isConnected)
                type = NetworkConnectionType.Disconnected;
            else if (profile.IsWlanConnectionProfile)
                type = NetworkConnectionType.WiFi;
            else if (profile.IsWwanConnectionProfile)
                type = NetworkConnectionType.Cellular;
            else if (profile.NetworkAdapter?.IanaInterfaceType == 6)
                type = NetworkConnectionType.Ethernet;

            return new NetworkStatus
            {
                IsConnected = isConnected,
                Type = type
            };
        }
    }
}
