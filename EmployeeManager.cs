using System;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;

namespace EmployeeDirectoryManager
{
    public sealed class EmployeeManager
    {
        // Create a public binding list of Employee objects and initialize as new. It will need a get; method
        public BindingList<Employee> Employees { get; } = new BindingList<Employee>();

        // Add with validation (unique Id)
        public void AddEmployee(Employee e)
        {
            // Check for duplicate employee ID
            if (Employees.Any(emp => string.Equals(emp.Id, e.Id, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException("Employee with this ID already exists.");

            // Add employee
            Employees.Add(e);
        }
        // Update by Id (replace fields)
        public void UpdateEmployee(Employee updated)
        {
            // Find employee by Id
            var existing = Employees.FirstOrDefault(emp =>
            string.Equals(emp.Id, updated.Id, StringComparison.OrdinalIgnoreCase));

            // If not found throw exception
            if (existing == null)
                throw new InvalidOperationException("Employee not found.");

            // Replace Employee
            int index = Employees.IndexOf(existing);
            Employees[index] = updated;
        }

        // Delete by Id
        public bool RemoveEmployee(string id)
        {
            // Check if employee exists
            var existing = Employees.FirstOrDefault(emp =>
            string.Equals(emp.Id, id, StringComparison.OrdinalIgnoreCase));

            // If not found return false
            if (existing == null)
                return false;

            // Remove Employee and return true
            Employees.Remove(existing);
            return true;
        }
        // !!! Helper methods for the CSV. Do not modify anything below this line
        // -------- Persistence CSV) ---------

        public void SaveToCsv(string path)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path)) ?? ".");
            using var sw = new StreamWriter(path, false, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));

            sw.WriteLine("Id,FullName,Department,Role,Salary,HireDate");

            foreach (var e in Employees)
                sw.WriteLine(e.ToCSV());
        }
        public void LoadFromCsv(string path)
        {
            using var sr = new StreamReader(path, Encoding.UTF8);
            Employees.Clear();

            string? header = sr.ReadLine();
            if (header is null) throw new InvalidDataException("File is empty.");

            int line = 1, loaded = 0, skipped = 0;

            while (!sr.EndOfStream)
            {
                string? row = sr.ReadLine();
                line++;

                if (string.IsNullOrWhiteSpace(row)) continue;

                try
                {
                    var e = Employee.FromCsv(row);

                    // Enforce unique ID on load as well
                    if (Employees.Any(x => string.Equals(x.Id, e.Id, StringComparison.OrdinalIgnoreCase)))
                        throw new InvalidOperationException($"Duplicate ID '{e.Id}' in file.");

                    Employees.Add(e);
                    loaded++;
                }
                catch (Exception ex)
                {
                    skipped++;
                    Console.WriteLine($"Skipped line {line}: {ex.Message}");
                }
            }
            Console.WriteLine($"Load complete. Loaded: {loaded}, Skipped: {skipped}");
        }
    }
}
