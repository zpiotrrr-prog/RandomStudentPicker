using RandomStudentPicker.Models;
using RandomStudentPicker.Services;
using System.Collections.ObjectModel;

namespace RandomStudentPicker.Views
{
    public partial class StudentEditorPage : ContentPage
    {
        private readonly SchoolClass _schoolClass;
        private readonly FileStorageService _fileService;
        private readonly List<SchoolClass> _allClasses;
        private ObservableCollection<Student> _sortedStudents;

        public StudentEditorPage(SchoolClass schoolClass, FileStorageService fileService, List<SchoolClass> allClasses)
        {
            InitializeComponent();
            _schoolClass = schoolClass;
            _fileService = fileService;
            _allClasses = allClasses;

            Title = $"Edycja: {_schoolClass.ClassName}";
            _sortedStudents = new ObservableCollection<Student>();
            StudentsCollectionView.ItemsSource = _sortedStudents;
            LoadStudents();
        }

        private void LoadStudents()
        {
            _sortedStudents.Clear();
            var sorted = _schoolClass.Students.OrderBy(s => s.Number).ToList();
            foreach (var student in sorted)
            {
                _sortedStudents.Add(student);
            }
            NoStudentsLabel.IsVisible = _schoolClass.Students.Count == 0;
        }

        private async void OnAddStudentClicked(object sender, EventArgs e)
        {
            var firstName = FirstNameEntry.Text?.Trim();
            var lastName = LastNameEntry.Text?.Trim();

            if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
            {
                await DisplayAlert("B³¹d", "Podaj imiê i nazwisko ucznia.", "OK");
                return;
            }

            var student = new Student
            {
                FirstName = firstName,
                LastName = lastName
            };

            _schoolClass.Students.Add(student);
            _schoolClass.UpdateStudentNumbers();

            await _fileService.SaveClassesAsync(_allClasses);

            FirstNameEntry.Text = string.Empty;
            LastNameEntry.Text = string.Empty;

            LoadStudents();
            await DisplayAlert("Sukces", $"Dodano ucznia: {student.FullName} (Numer: {student.Number})", "OK");
        }

        private async void OnDeleteStudentClicked(object sender, EventArgs e)
        {
            var button = sender as Button;
            var student = button?.CommandParameter as Student;

            if (student != null)
            {
                bool answer = await DisplayAlert("Potwierdzenie", $"Czy na pewno chcesz usun¹æ ucznia {student.FullName}?", "Tak", "Nie");
                if (answer)
                {
                    _schoolClass.Students.Remove(student);
                    _schoolClass.UpdateStudentNumbers();
                    
                    await _fileService.SaveClassesAsync(_allClasses);
                    LoadStudents();
                }
            }
        }

        private async void OnEditStudentClicked(object sender, EventArgs e)
        {
            var button = sender as Button;
            var student = button?.CommandParameter as Student;

            if (student != null)
            {
                var newFirstName = await DisplayPromptAsync(
                    "Edycja",
                    "Podaj imiê ucznia:",
                    initialValue: student.FirstName);

                var newLastName = await DisplayPromptAsync(
                    "Edycja",
                    "Podaj nazwisko ucznia:",
                    initialValue: student.LastName);

                if (!string.IsNullOrWhiteSpace(newFirstName) && !string.IsNullOrWhiteSpace(newLastName))
                {
                    student.FirstName = newFirstName.Trim();
                    student.LastName = newLastName.Trim();

                    _schoolClass.UpdateStudentNumbers();
                    await _fileService.SaveClassesAsync(_allClasses);
                    LoadStudents();
                }
            }
        }

        private async void OnSaveClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}
