using CsvHelper;
using System.Globalization;
using CsvHelper.Configuration;
using EmployeeManagementSystem.Data;
using EmployeeManagementSystem.Exceptions;
using EmployeeManagementSystem.Models;
using EmployeeManagementSystem.ViewModels;
using Microsoft.EntityFrameworkCore;
using EmployeeManagementSystem.Helpers;


namespace EmployeeManagementSystem.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly AppDbContext _dbContext;
        public EmployeeRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task AddAsync(EmployeeViewModel employee)
        {
            var employees = _dbContext.Employees;

            if (employee.EmpId.Length > 6) throw new InvalidInputException("Employee ID should be less than 6 characters.");

            foreach(var x in employees)
            {
                if(x.EmpId == employee.EmpId)
                {
                    throw new InvalidInputException("Employee ID already exists!");
                }
            }
            
            if (employee.EmpId[0] == '0')
            {
                throw new InvalidInputException("Employee ID cannot start with 0.");
            }

            int age = employee.DateOfJoining.Year - employee.DateOfBirth.Year;
            if (employee.DateOfJoining < employee.DateOfBirth.AddYears(age))
            {
                age -= 1;
            }
            if (age < 18 || age > 58)
            {
                throw new InvalidInputException("Employee Age must be greater than 18 and less than 58.");
            }
            string empGrade = employee.GradeCode;
            if (!(empGrade == "M1" || empGrade == "M2" || empGrade == "M3" || empGrade == "M4" || empGrade == "M5" || empGrade == "M6" || empGrade == "M7"))
            {
                throw new InvalidInputException("Employee Grade must be M1,M2,M3...M7");
            }

            var newEmployee = new Employee()
            {
                EmpId = employee.EmpId,
                FirstName = employee.FirstName,
                LastName = employee.LastName,
                DateOfBirth = employee.DateOfBirth.Date,
                ContactNumber = employee.ContactNumber,
                DateOfJoining = employee.DateOfJoining,
                DeptId = employee.DeptId,
                Designation = employee.Designation,
                GradeCode = employee.GradeCode,
                BasicSalary = employee.BasicSalary,
                Gender = employee.Gender,
                MaritalStatus = employee.MaritalStatus,
                HomeAddress = employee.HomeAddress
            };

            await _dbContext.Employees.AddAsync(newEmployee);
            await _dbContext.SaveChangesAsync();
        }

        public async Task DeleteAsync(string Id)
        {
            Employee employee = await _dbContext.Employees.FindAsync(Id);
            _dbContext.Employees.Remove(employee);
            await _dbContext.SaveChangesAsync();
        }

        public IQueryable<EmployeeViewModel> GetAllAsync()
        {
            var employees = _dbContext.Employees
            .Select(employee => new EmployeeViewModel
            {
                EmpId = employee.EmpId,
                FirstName = employee.FirstName,
                LastName = employee.LastName,
                DateOfBirth = employee.DateOfBirth,
                ContactNumber = employee.ContactNumber,
                DateOfJoining = employee.DateOfJoining,
                DeptId = employee.DeptId,
                GradeCode = employee.GradeCode,
                Designation = employee.Designation,
                BasicSalary = employee.BasicSalary,
                Gender = employee.Gender,
                MaritalStatus = employee.MaritalStatus,
                HomeAddress = employee.HomeAddress
            });

            return employees;
        }

        public async Task<EmployeeViewModel> GetByIdAsync(string id)
        {
            var employee = await _dbContext.Employees.FindAsync(id);
            var employeeViewModel = new EmployeeViewModel
            {
                EmpId = employee.EmpId,
                FirstName = employee.FirstName,
                LastName = employee.LastName,
                DateOfBirth = employee.DateOfBirth,
                ContactNumber = employee.ContactNumber,
                DateOfJoining = employee.DateOfJoining,
                DeptId = employee.DeptId,
                GradeCode = employee.GradeCode,
                Designation = employee.Designation,
                BasicSalary = employee.BasicSalary,
                Gender = employee.Gender,
                MaritalStatus = employee.MaritalStatus,
                HomeAddress = employee.HomeAddress
            };
            return employeeViewModel;
        }

        public async Task UpdateAsync(EmployeeViewModel employeeUpdated)
        {
            var employee = await _dbContext.Employees.FindAsync(employeeUpdated.EmpId);
            employee.FirstName = employeeUpdated.FirstName;
            employee.LastName = employeeUpdated.LastName;
            employee.DateOfBirth = employeeUpdated.DateOfBirth;
            employee.ContactNumber = employeeUpdated.ContactNumber;
            employee.DateOfJoining = employeeUpdated.DateOfJoining;
            employee.Gender = employeeUpdated.Gender;
            employee.MaritalStatus = employeeUpdated.MaritalStatus;
            employee.HomeAddress = employeeUpdated.HomeAddress;
            employee.GradeCode = employeeUpdated.GradeCode;
            employee.DeptId = employeeUpdated.DeptId;
            employee.BasicSalary = employeeUpdated.BasicSalary;
            employee.Designation = employeeUpdated.Designation;

            _dbContext.Employees.Update(employee);
            await _dbContext.SaveChangesAsync();
        }
        public async Task<List<Department>> GetAllDepartments()
        {
            return await _dbContext.Departments.ToListAsync();
        }

        public async Task UploadFileAsync(IFormFile file)
        {
            //if (file == null || file.Length == 0)
            //{
            //    throw new InvalidFileException("Invalid file");
            //}
            //if (!file.FileName.EndsWith(".csv"))
            //{
            //    throw new InvalidFileException("Only CSV Files allowed");
            //}
            using var stream = new StreamReader(file.OpenReadStream());
            var config = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                MissingFieldFound = null,
                HeaderValidated = null
            };

            using var csv = new CsvReader(stream, CultureInfo.InvariantCulture);
            csv.Context.RegisterClassMap<EmployeeCsvMap>();

            csv.Context.TypeConverterOptionsCache
                .GetOptions<DateTime>()
                .Formats = new[] { "dd-MM-yyyy" };

            var records = csv.GetRecords<EmployeeViewModel>().ToList();

            foreach (var employee in records)
            {
                var newEmployee = new Employee
                {
                    EmpId = employee.EmpId,
                    FirstName = employee.FirstName,
                    LastName = employee.LastName,
                    DateOfBirth = employee.DateOfBirth,
                    ContactNumber = employee.ContactNumber,
                    DateOfJoining = employee.DateOfJoining,
                    DeptId = employee.DeptId,
                    GradeCode = employee.GradeCode,
                    Designation = employee.Designation,
                    BasicSalary = employee.BasicSalary,
                    Gender = employee.Gender,
                    MaritalStatus = employee.MaritalStatus,
                    HomeAddress = employee.HomeAddress
                };
                _dbContext.Employees.Add(newEmployee);
            }
            await _dbContext.SaveChangesAsync();
        }
    }
}
