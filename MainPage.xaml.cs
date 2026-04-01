using RandomStudentPicker.Models;
using RandomStudentPicker.Services;
using RandomStudentPicker.Views;

namespace RandomStudentPicker
{
    public partial class MainPage : ContentPage
    {
        private List<SchoolClass> _classes;
        private readonly FileStorageService _fileService;

        public MainPage()
        {
            InitializeComponent();
            _fileService = new FileStorageService();
            _classes = new List<SchoolClass>();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadClassesAsync();
        }

        private async Task LoadClassesAsync()
        {
            _classes = await _fileService.LoadClassesAsync();
            ClassesCollectionView.ItemsSource = _classes;
            NoClassesLabel.IsVisible = _classes.Count == 0;
        }

        private async void OnAddClassClicked(object sender, EventArgs e)
        {
            var className = await DisplayPromptAsync(
                "Nowa Klasa",
                "Podaj nazwę klasy (np. 5G):",
                placeholder: "5G",
                maxLength: 10);

            if (!string.IsNullOrWhiteSpace(className))
            {
                var newClass = new SchoolClass(className);
                _classes.Add(newClass);
                await _fileService.SaveClassesAsync(_classes);
                await LoadClassesAsync();
            }
        }

        private async void OnEditClassClicked(object sender, EventArgs e)
        {
            var button = sender as Button;
            var schoolClass = button?.CommandParameter as SchoolClass;

            if (schoolClass != null)
            {
                await Navigation.PushAsync(new StudentEditorPage(schoolClass, _fileService, _classes));
            }
        }

        private async void OnDrawStudentClicked(object sender, EventArgs e)
        {
            var button = sender as Button;
            var schoolClass = button?.CommandParameter as SchoolClass;

            if (schoolClass != null)
            {
                if (schoolClass.Students.Count == 0)
                {
                    await DisplayAlert("Brak uczniów", "Dodaj uczniów do klasy przed losowaniem.", "OK");
                    return;
                }

                await Navigation.PushAsync(new DrawPage(schoolClass, _fileService, _classes));
            }
        }

        private async void OnDeleteClassClicked(object sender, EventArgs e)
        {
            var button = sender as Button;
            var schoolClass = button?.CommandParameter as SchoolClass;

            if (schoolClass != null)
            {
                bool answer = await DisplayAlert("Potwierdzenie", $"Czy na pewno chcesz usunąć klasę {schoolClass.ClassName} i wszystkich jej uczniów?", "Tak", "Nie");
                if (answer)
                {
                    _classes.Remove(schoolClass);
                    await _fileService.SaveClassesAsync(_classes);
                    await LoadClassesAsync();
                }
            }
        }
    }
}
