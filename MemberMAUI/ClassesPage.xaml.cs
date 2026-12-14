using DTO;
using MemberMAUI.Services;

namespace MemberMAUI
{
    public partial class ClassesPage : ContentPage
    {
        private readonly FitPulseApiService _apiService;
        private bool _isInitializing;
        private bool _isDateSelected;

        public ClassesPage(FitPulseApiService apiService)
        {
            InitializeComponent();
            _apiService = apiService;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            _isInitializing = true;
            ClassDatePicker.Date = DateTime.Today;
            _isDateSelected = false;
            _isInitializing = false;

            await LoadFiltersAsync();
            await LoadClassesAsync();
        }

        private async Task LoadFiltersAsync()
        {
            try
            {
                var classTypes = await _apiService.GetClassTypesAsync();
                classTypes.Insert(0, new ClassTypeDTO { Id = 0, Name = "Alle holdtyper" });
                ClassTypePicker.ItemsSource = classTypes;
                ClassTypePicker.SelectedIndex = 0;

                var instructors = await _apiService.GetInstructorsAsync();
                instructors.Insert(0, new InstructorDTO { Id = 0, Name = "Alle instruktører" });
                InstructorPicker.ItemsSource = instructors;
                InstructorPicker.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync("Fejl", ex.Message, "OK");
            }
        }

        private async Task LoadClassesAsync()
        {
            try
            {
                int? selectedClassTypeId = (ClassTypePicker.SelectedItem as ClassTypeDTO)?.Id;
                if (selectedClassTypeId == 0) selectedClassTypeId = null;

                int? selectedInstructorId = (InstructorPicker.SelectedItem as InstructorDTO)?.Id;
                if (selectedInstructorId == 0) selectedInstructorId = null;

                DateTime? selectedDate = _isDateSelected ? ClassDatePicker.Date : null;

                var classes = await _apiService.GetUpcomingClassesAsync(
                    date: selectedDate,
                    classTypeId: selectedClassTypeId,
                    instructorId: selectedInstructorId);

                ClassesCollectionView.ItemsSource = classes;
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync("Fejl", ex.Message, "OK");
            }
        }

        private void OnDateSelected(object sender, DateChangedEventArgs e)
        {
            if (_isInitializing) return;
            _isDateSelected = true;
        }

        private async void OnFilterClicked(object sender, EventArgs e)
        {
            await LoadClassesAsync();
        }

        private async void OnResetClicked(object sender, EventArgs e)
        {
            _isInitializing = true;
            _isDateSelected = false;
            ClassDatePicker.Date = DateTime.Today;
            ClassTypePicker.SelectedIndex = 0;
            InstructorPicker.SelectedIndex = 0;
            _isInitializing = false;

            await LoadClassesAsync();
        }

        private async void OnBookClicked(object sender, EventArgs e)
        {
            if (sender is Button button && button.CommandParameter is int fitnessClassId)
            {
                try
                {
                    await _apiService.BookClassAsync(fitnessClassId);
                    await DisplayAlertAsync("Succes", "Du er nu booket på holdet!", "OK");
                    await LoadClassesAsync();
                }
                catch (Exception ex)
                {
                    await DisplayAlertAsync("Fejl", ex.Message, "OK");
                }
            }
        }
    }
}