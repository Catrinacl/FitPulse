using MemberMAUI.Services;

namespace MemberMAUI
{
    public partial class MainPage : ContentPage
    {
        private readonly FitPulseApiService _apiService;

        public MainPage(FitPulseApiService apiService)
        {
            InitializeComponent();
            _apiService = apiService;
        }

        private async void OnLoginClicked(object sender, EventArgs e)
        {
            string memberNumber = MemberNumberEntry.Text?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(memberNumber))
            {
                StatusLabel.TextColor = Color.FromArgb("#4F252A");
                StatusLabel.Text = "Indtast et medlemsnummer.";
                return;
            }

            try
            {
                var member = await _apiService.LoginAsync(memberNumber);

                if (member != null)
                {
                    StatusLabel.TextColor = Color.FromArgb("#3B5242");
                    StatusLabel.Text = $"Logget ind som: {member.Name}\nMedlemskab: {member.MembershipType}";
                    LogoutButton.IsVisible = true;
                }
            }
            catch (Exception ex)
            {
                StatusLabel.TextColor = Color.FromArgb("#4F252A");
                StatusLabel.Text = ex.Message;
            }
        }

        private void OnLogoutClicked(object sender, EventArgs e)
        {
            _apiService.CurrentMember = null;
            MemberNumberEntry.Text = string.Empty;
            StatusLabel.Text = "Logget ud";
            StatusLabel.TextColor = Color.FromArgb("#4F252A");
            LogoutButton.IsVisible = false;
        }
    }
}