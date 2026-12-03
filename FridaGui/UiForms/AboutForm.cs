namespace FridaGui.UiForms
{
    public partial class AboutForm : Form
    {
        private const string RepositoryUrl = "https://github.com/mohramzi/frida-gui";
        private const string LatestReleaseApiUrl = "https://api.github.com/repos/mohramzi/frida-gui/releases/latest";

        private readonly string currentVersion;
        private string latestReleaseUrl;

        public AboutForm()
        {
            InitializeComponent();
            UiTheme.Apply(this);

            var version = Assembly.GetExecutingAssembly().GetName().Version;
            currentVersion = version is null ? "Unknown" : $"{version.Major}.{version.Minor}.{Math.Max(version.Build, 0)}";
            lblCurrentVersion.Text = currentVersion;
        }

        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            await CheckForUpdates();
        }

        private async Task CheckForUpdates()
        {
            btnCheckUpdates.Enabled = false;
            lblUpdateStatus.Text = "Checking GitHub for the latest release...";
            lnkRelease.Visible = false;

            try
            {
                var release = await GithubRelease.GetLatestRelease(LatestReleaseApiUrl);
                if (release is null || string.IsNullOrWhiteSpace(release.TagName))
                    throw new InvalidOperationException("GitHub did not return a valid latest release.");

                latestReleaseUrl = string.IsNullOrWhiteSpace(release.HtmlUrl) ? RepositoryUrl + "/releases/latest" : release.HtmlUrl;
                lblLatestVersion.Text = release.TagName;

                if (!TryParseVersion(currentVersion, out var current) || !TryParseVersion(release.TagName, out var latest))
                {
                    lblUpdateStatus.Text = "Release found, but its version could not be compared automatically.";
                    lnkRelease.Visible = true;
                    return;
                }

                if (latest > current)
                {
                    lblUpdateStatus.Text = "A newer version is available.";
                    lblUpdateStatus.ForeColor = Color.FromArgb(29, 78, 216);
                    lnkRelease.Visible = true;
                }
                else
                {
                    lblUpdateStatus.Text = "You are using the latest version.";
                    lblUpdateStatus.ForeColor = Color.FromArgb(22, 101, 52);
                }
            }
            catch (Exception ex)
            {
                lblLatestVersion.Text = "Unavailable";
                lblUpdateStatus.Text = $"Could not check for updates: {ex.Message}";
                lblUpdateStatus.ForeColor = Color.FromArgb(185, 28, 28);
                lnkRelease.Visible = false;
                latestReleaseUrl = null;
            }
            finally
            {
                btnCheckUpdates.Enabled = true;
            }
        }

        private static bool TryParseVersion(string value, out Version version)
        {
            value = value?.Trim().TrimStart('v', 'V');
            var separator = value?.IndexOfAny(new[] { '-', '+' }) ?? -1;
            if (separator >= 0)
                value = value.Substring(0, separator);

            return Version.TryParse(value, out version);
        }

        private async void btnCheckUpdates_Click(object sender, EventArgs e) => await CheckForUpdates();

        private void lnkRepository_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e) => OpenLink(RepositoryUrl);

        private void lnkRelease_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(latestReleaseUrl))
                OpenLink(latestReleaseUrl);
        }

        private static void OpenLink(string url)
        {
            try
            {
                Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                Alert.Error(ex);
            }
        }
    }
}
