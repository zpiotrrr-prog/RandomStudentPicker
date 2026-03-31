using RandomStudentPicker.Models;

namespace RandomStudentPicker.Services
{
    public class FileStorageService
    {
        private readonly string _filePath;

        public FileStorageService()
        {
            _filePath = Path.Combine(FileSystem.AppDataDirectory, "classes_data.txt");
        }

        public async Task SaveClassesAsync(List<SchoolClass> classes)
        {
            try
            {
                var lines = new List<string>();
                foreach (var schoolClass in classes)
                {
                    lines.Add($"[{schoolClass.ClassName}]");
                    foreach (var student in schoolClass.Students)
                    {
                        lines.Add(student.ToString());
                    }
                }
                await File.WriteAllLinesAsync(_filePath, lines);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error saving classes: {ex.Message}");
                throw;
            }
        }

        public async Task<List<SchoolClass>> LoadClassesAsync()
        {
            try
            {
                if (!File.Exists(_filePath))
                {
                    return new List<SchoolClass>();
                }

                var classes = new List<SchoolClass>();
                var lines = await File.ReadAllLinesAsync(_filePath);
                SchoolClass currentClass = null;

                foreach (var line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;

                    if (line.StartsWith("[") && line.EndsWith("]"))
                    {
                        currentClass = new SchoolClass(line.Trim('[', ']'));
                        classes.Add(currentClass);
                    }
                    else if (currentClass != null)
                    {
                        var student = Student.FromString(line);
                        if (student != null)
                        {
                            currentClass.Students.Add(student);
                        }
                    }
                }

                foreach (var schoolClass in classes)
                {
                    schoolClass.RefreshStudentNumbers();
                }

                return classes;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading classes: {ex.Message}");
                return new List<SchoolClass>();
            }
        }

        
    }
}
