using EmployeeHierarchyAnalyzer.Services;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace EmployeeHierarchyAnalyzer.Tests.Services
{
    [TestClass]
    public class CsvReaderTests
    {
        private CsvReader _reader;
        private string _testDir;

        [TestInitialize]
        public void Setup()
        {
            _reader = new CsvReader();
            _testDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TestData");
            Directory.CreateDirectory(_testDir);
        }

        [TestMethod]
        public void ReadEmployees_ValidData()
        {
            var file = CreateFile("valid.csv",
                "Id,firstName,lastName,salary,managerId",
                "1,John,Doe,100000,",
                "2,Jane,Smith,80000,1");

            var employees = _reader.ReadEmployees(file);

            Assert.AreEqual(2, employees.Count);
            Assert.IsTrue(employees[0].DirectReports.Count == 1);
        }

        [TestMethod]
        public void ReadEmployees_BuildsHierarchy()
        {
            var file = CreateFile("hierarchy.csv",
                "Id,firstName,lastName,salary,managerId",
                "1,CEO,Person,150000,",
                "2,Manager,One,100000,1",
                "3,Employee,A,70000,2");

            var employees = _reader.ReadEmployees(file);
            var emp3 = employees.First(e => e.Id == 3);

            Assert.AreEqual(2, emp3.ManagerLevels);
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidDataException))]
        public void ReadEmployees_NoCeo()
        {
            var file = CreateFile("no_ceo.csv",
                "Id,firstName,lastName,salary,managerId",
                "1,John,Doe,100000,2",
                "2,Jane,Smith,80000,1");

            _reader.ReadEmployees(file);
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidDataException))]
        public void ReadEmployees_MultipleCeos()
        {
            var file = CreateFile("two_ceos.csv",
                "Id,firstName,lastName,salary,managerId",
                "1,CEO,One,150000,",
                "2,CEO,Two,150000,");

            _reader.ReadEmployees(file);
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidDataException))]
        public void ReadEmployees_DuplicateIds()
        {
            var file = CreateFile("dups.csv",
                "Id,firstName,lastName,salary,managerId",
                "1,CEO,Person,150000,",
                "1,Jane,Smith,80000,1");

            _reader.ReadEmployees(file);
        }

        [TestCleanup]
        public void Cleanup()
        {
            if (Directory.Exists(_testDir))
            {
                foreach (var file in Directory.GetFiles(_testDir))
                {
                    try { File.Delete(file); } catch { }
                }
            }
        }

        private string CreateFile(string name, params string[] lines)
        {
            var path = Path.Combine(_testDir, name);
            File.WriteAllLines(path, lines);
            return path;
        }
    }
}