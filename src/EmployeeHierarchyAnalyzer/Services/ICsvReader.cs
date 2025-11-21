using EmployeeHierarchyAnalyzer.Models;

namespace EmployeeHierarchyAnalyzer.Services
{
    public interface ICsvReader
    {
        List<Employee> ReadEmployees(string filePath);
    }
}
