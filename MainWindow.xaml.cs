using System;
using System.IO;
using System.Windows;
using System.Windows.Input;
using Microsoft.Web.WebView2.Core;

namespace Arrmor_Games
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            WindowStyle = WindowStyle.None;
            WindowState = WindowState.Maximized;
            ResizeMode = ResizeMode.NoResize;
            ShowInTaskbar = true;
            Topmost = false;
            Loaded += MainWindow_Loaded;
            KeyDown += MainWindow_KeyDown;
            Closing += MainWindow_Closing;
        }

        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            var userDataFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ArrmorGamesWebView2");
            var env = await CoreWebView2Environment.CreateAsync(null, userDataFolder);
            await webView.EnsureCoreWebView2Async(env);

            // Ensure profile keeps cookies, cache, passwords, and autofill
            var profile = webView.CoreWebView2.Profile;
            if (profile != null)
            {
                profile.IsPasswordAutosaveEnabled = true;
                profile.IsGeneralAutofillEnabled = true;
            }

            // Block some common ad domains
            webView.CoreWebView2.AddWebResourceRequestedFilter("*://*.doubleclick.net/*", CoreWebView2WebResourceContext.All);
            webView.CoreWebView2.AddWebResourceRequestedFilter("*://*.googlesyndication.com/*", CoreWebView2WebResourceContext.All);
            webView.CoreWebView2.AddWebResourceRequestedFilter("*://*.adservice.google.com/*", CoreWebView2WebResourceContext.All);
            webView.CoreWebView2.WebResourceRequested += CoreWebView2_WebResourceRequested;

            webView.CoreWebView2.Navigate("https://armorgames.com/");
            webView.CoreWebView2.NavigationCompleted += CoreWebView2_NavigationCompleted;
        }

        private async void MainWindow_Closing(object? sender, System.ComponentModel.CancelEventArgs e)
        {
            // Hint WebView2 to write state to disk before the app exits
            try { if (webView.CoreWebView2 != null) await webView.CoreWebView2.TrySuspendAsync(); } catch { }
        }

        private void CoreWebView2_WebResourceRequested(object? sender, CoreWebView2WebResourceRequestedEventArgs e)
        {
            e.Response = webView.CoreWebView2.Environment.CreateWebResourceResponse(null, 403, "Blocked", "");
        }

        private async void CoreWebView2_NavigationCompleted(object? sender, CoreWebView2NavigationCompletedEventArgs e)
        {
            string adBlockScript = @"
                (function() {
                    var adSelectors = [
                        '[id^=ad]', '[class*=ad]', '[class*=banner]', '[class*=sponsor]', '[class*=promo]', '[class*=ads]', '[class*=advert]', '[class*=doubleclick]', '[class*=googlesyndication]'
                    ];
                    adSelectors.forEach(function(selector) {
                        var elements = document.querySelectorAll(selector);
                        elements.forEach(function(el) { el.remove(); });
                    });
                })();
            ";
            await webView.ExecuteScriptAsync(adBlockScript);
        }

        private void MainWindow_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape)
            {
                var core = webView.CoreWebView2;
                if (core != null && core.CanGoBack)
                {
                    core.GoBack();
                }
                e.Handled = true;
            }
        }
    }
}