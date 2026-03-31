using System.Collections.ObjectModel;

namespace RandomStudentPicker.Models
{
    public class SchoolClass
    {
        public string ClassName { get; set; }
        public ObservableCollection<Student> Students { get; set; }

        public SchoolClass()
        {
            ClassName = string.Empty;
            Students = new ObservableCollection<Student>();
        }

        public SchoolClass(string className) : this()
        {
            ClassName = className;
        }

        public void UpdateStudentNumbers()
        {
            var sortedStudents = Students.OrderBy(s => s.LastName).ThenBy(s => s.FirstName).ToList();
            for (int i = 0; i < sortedStudents.Count; i++)
            {
                sortedStudents[i].Number = i + 1;
            }
        }

        public void RefreshStudentNumbers()
        {
            UpdateStudentNumbers();
        }
    }
}
