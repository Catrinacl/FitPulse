using MemberMAUI.Services;

namespace MemberMAUI
{
    public partial class MyBookingsPage : ContentPage
    {
        private readonly FitPulseApiService _apiService;

        public MyBookingsPage(FitPulseApiService apiService)
        {
            InitializeComponent();
            _apiService = apiService;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadBookingsAsync();
        }

        private async Task LoadBookingsAsync()
        {
            if (_apiService.CurrentMember == null)
            {
                MemberHeaderLabel.Text = "Log ind for at se din profil og dine bookinger.";
                MemberDetailsLabel.Text = string.Empty;
                UpcomingBookingsCollectionView.ItemsSource = null;
                PastBookingsCollectionView.ItemsSource = null;
                return;
            }

            var member = _apiService.CurrentMember;
            MemberHeaderLabel.Text = $"{member.Name} (Medlemsnr: {member.MemberNumber})";
            MemberDetailsLabel.Text = $"E-mail: {member.Email}  •  Telefon: {member.PhoneNumber}  •  Medlemskab: {member.MembershipType}";

            try
            {
                var bookings = await _apiService.GetMyBookingsAsync();

                UpcomingBookingsCollectionView.ItemsSource = bookings
                    .Where(b => b.ClassStartTime >= DateTime.Now)
                    .OrderBy(b => b.ClassStartTime)
                    .ToList();

                PastBookingsCollectionView.ItemsSource = bookings
                    .Where(b => b.ClassStartTime < DateTime.Now)
                    .OrderByDescending(b => b.ClassStartTime)
                    .ToList();
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync("Fejl", ex.Message, "OK");
            }
        }

        private async void OnCancelClicked(object sender, EventArgs e)
        {
            if (sender is Button button && button.CommandParameter is int bookingId)
            {
                bool confirm = await DisplayAlertAsync(
                    "Bekræft afmelding",
                    "Er du sikker på, at du vil afmelde dig dette hold?",
                    "Ja, afmeld",
                    "Annuller");

                if (!confirm) return;

                try
                {
                    await _apiService.CancelBookingAsync(bookingId);
                    await DisplayAlertAsync("Succes", "Din booking er nu afmeldt!", "OK");
                    await LoadBookingsAsync();
                }
                catch (Exception ex)
                {
                    await DisplayAlertAsync("Fejl", ex.Message, "OK");
                }
            }
        }
    }
}