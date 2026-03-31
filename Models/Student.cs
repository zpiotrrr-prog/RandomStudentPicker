namespace RandomStudentPicker.Models
{
    public class Student
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int Number { get; set; }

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
    }
}
