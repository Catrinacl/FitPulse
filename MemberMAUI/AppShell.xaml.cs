namespace MemberMAUI
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
        }

        private async void OnLogIndTapped(object? sender, TappedEventArgs e)
        {
            await GoToAsync("//MainPage");
        }

        private async void OnHoldplanTapped(object? sender, TappedEventArgs e)
        {
            await GoToAsync("//ClassesPage");
        }

        private async void OnMineBookingerTapped(object? sender, TappedEventArgs e)
        {
            await GoToAsync("//MyBookingsPage");
        }
    }
}