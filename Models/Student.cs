using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace RandomStudentPicker.Models
{
    public class Student : INotifyPropertyChanged
    {
        private string _firstName;
        private string _lastName;
        private int _number;

        public event PropertyChangedEventHandler PropertyChanged;

        public string FirstName 
        { 
            get => _firstName; 
            set 
            { 
                _firstName = value; 
                OnPropertyChanged(); 
                OnPropertyChanged(nameof(FullName)); 
            } 
        }

        public string LastName 
        { 
            get => _lastName; 
            set 
            { 
                _lastName = value; 
                OnPropertyChanged(); 
                OnPropertyChanged(nameof(FullName)); 
            } 
        }

        public int Number 
        { 
            get => _number; 
            set 
            { 
                _number = value; 
                OnPropertyChanged(); 
            } 
        }

        public Student()
        {
            FirstName = string.Empty;
            LastName = string.Empty;
        }

        public string FullName => $"{FirstName} {LastName}";

        public override string ToString()
        {
            return $"{FirstName}|{LastName}";
        }

        public static Student FromString(string data)
        {
            var parts = data.Split('|');
            if (parts.Length < 2) return null;

            return new Student
            {
                FirstName = parts[0],
                LastName = parts[1]
            };
        }

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
