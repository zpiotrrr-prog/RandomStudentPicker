using RandomStudentPicker.Models;
using RandomStudentPicker.Services;

namespace RandomStudentPicker.Views
{
    public partial class DrawPage : ContentPage
    {
        private readonly SchoolClass _schoolClass;
        private readonly FileStorageService _fileService;
        private readonly List<SchoolClass> _allClasses;

        public DrawPage(SchoolClass schoolClass, FileStorageService fileService, List<SchoolClass> allClasses)
        {
            InitializeComponent();
            _schoolClass = schoolClass;
            _fileService = fileService;
            _allClasses = allClasses;

            InitializePage();
        }

        private void InitializePage()
        {
            ClassNameLabel.Text = $"Klasa: {_schoolClass.ClassName}";
        }

        private async void OnDrawClicked(object sender, EventArgs e)
        {
            var students = _schoolClass.Students.ToList();

            if (students.Count == 0)
            {
                await DisplayAlert("Brak uczniów", "W tej klasie nie ma uczniów do losowania.", "OK");
                return;
            }

            var random = new Random();
            var drawnStudent = students[random.Next(students.Count)];

            await _fileService.SaveClassesAsync(_allClasses);

            DrawnStudentLabel.Text = drawnStudent.FullName;
            StudentNumberLabel.Text = $"Numer: {drawnStudent.Number}";
            ResultFrame.IsVisible = true;
        }
    }
}
