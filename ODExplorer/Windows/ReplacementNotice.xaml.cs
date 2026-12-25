using ODUtils.Windows;
using System;
using System.Windows;

namespace ODExplorer.Windows
{
    /// <summary>
    /// Lets people know that OD Elite Tracker has replaced this app
    /// </summary>
    public partial class ReplacementNotice : WindowBase
    {
        private const string DownloadUrl = "https://github.com/WarmedxMints/ODEliteTracker/releases/latest";
        private const string WebSiteUrl = "https://odelitetracker.github.io/";

        public ReplacementNotice()
        {
            InitializeComponent();
            SetAsToolWindow();
        }

        private void Download_Click(object sender, RoutedEventArgs e) => Open(DownloadUrl);

        private void WebSite_Click(object sender, RoutedEventArgs e) => Open(WebSiteUrl);

        private static void Open(string url)
        {
            try
            {
                ODUtils.Helpers.OperatingSystem.OpenUrl(url);
            }
            catch (Exception ex)
            {
                App.Logger.Error(ex);
            }
        }
    }
}
