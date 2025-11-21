namespace EmployeeHierarchyAnalyzer.Models
{
    public class Employee
    {
        public int Id { get; set; }
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public decimal Salary { get; set; }
        public int? ManagerId { get; set; }
        public Employee? Manager { get; set; }
        public required List<Employee> DirectReports { get; set; }

        public Employee()
        {
            DirectReports = new List<Employee>();
        }

        public string FullName => $"{FirstName} {LastName}";

        public int ManagerLevels
        {
            get
            {
                int count = 0;
                var current = Manager;
                while (current != null)
                {
                    count++;
                    current = current.Manager;
                }
                return count;
            }
        }
    }
}