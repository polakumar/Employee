using EmployeeHierarchyAnalyzer.Services;

class Program
{
    static void Main(string[] args)
    {
        string csvFilePath = args.Length > 0 ? args[0] : "employees.csv";

        var csvReader = new CsvReader();
        var employees = csvReader.ReadEmployees(csvFilePath);

        Console.WriteLine($"Total Employees: {employees.Count}\n");

        // CEO
        var ceo = employees.FirstOrDefault(e => !e.ManagerId.HasValue);
        Console.WriteLine($"CEO: {ceo?.FullName}\n");

        // Managers with salary issues
        Console.WriteLine("Managers with Salary Issues:");
        foreach (var mgr in employees.Where(e => e.DirectReports.Count > 0))
        {
            decimal avg = mgr.DirectReports.Average(e => e.Salary);
            if (mgr.Salary < avg * 1.2m)
                Console.WriteLine($"{mgr.FullName} earns too little");
            else if (mgr.Salary > avg * 1.5m)
                Console.WriteLine($"{mgr.FullName} earns too much");
        }

        // Reporting lines > 4
        Console.WriteLine();
        var longLines = employees.Where(e => e.ManagerLevels > 4).ToList();
        Console.WriteLine(longLines.Any()
            ? $"Employees with reporting line > 4: {longLines.Count}"
            : "No employees with reporting line > 4");
    }
}
