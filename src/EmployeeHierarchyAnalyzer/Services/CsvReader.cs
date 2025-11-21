using EmployeeHierarchyAnalyzer.Models;

namespace EmployeeHierarchyAnalyzer.Services
{
    public class CsvReader : ICsvReader
    {
        public List<Employee> ReadEmployees(string filePath)
        {
            var lines = File.ReadAllLines(filePath);
            if (lines.Length < 2)
                throw new InvalidDataException("Empty CSV file");

            var employees = new List<Employee>();
            var dict = new Dictionary<int, Employee>();

            for (int i = 1; i < lines.Length; i++)
            {
                var parts = lines[i].Split(',');
                int id = int.Parse(parts[0]);

                if (dict.ContainsKey(id))
                    throw new InvalidDataException($"Duplicate ID: {id}");

                var emp = new Employee
                {
                    Id = id,
                    FirstName = parts[1],
                    LastName = parts[2],
                    Salary = decimal.Parse(parts[3]),
                    ManagerId = string.IsNullOrWhiteSpace(parts[4]) ? null : int.Parse(parts[4]),
                    DirectReports = new List<Employee>()
                };

                employees.Add(emp);
                dict[id] = emp;
            }

            // Validate CEO
            var ceoCount = employees.Count(e => !e.ManagerId.HasValue);
            if (ceoCount != 1)
                throw new InvalidDataException("Must have exactly one CEO");

            // Build hierarchy
            foreach (var emp in employees.Where(e => e.ManagerId.HasValue))
            {
                if (!dict.ContainsKey(emp.ManagerId.Value))
                    throw new InvalidDataException($"Invalid manager: {emp.ManagerId.Value}");

                emp.Manager = dict[emp.ManagerId.Value];
                emp.Manager.DirectReports.Add(emp);
            }

            return employees;
        }
    }
}
