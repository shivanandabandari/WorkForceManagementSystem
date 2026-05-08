using EmployeeManagementSystem.Exceptions;
using EmployeeManagementSystem.Models;
using EmployeeManagementSystem.Repositories;
using EmployeeManagementSystem.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EmployeeManagementSystem.Controllers
{
    [Authorize]
    public class EmployeeController : Controller
    {
        private readonly IEmployeeRepository _employeeRepository;

        //Dependency injection
        public EmployeeController(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }

        public async Task<IActionResult> Index(string searchString, string sortOrder, int pageNumber, string currentFilter)
        {
            ViewData["CurrentSort"] = sortOrder;
            //Sorting
            ViewData["NameSortParam"] = string.IsNullOrEmpty(sortOrder) ? "name_desc" : "";
            ViewData["DateOfBirthSortParm"] = sortOrder == "date_asc" ? "date_desc" : "date_asc";
            if (searchString != null)
            {
                pageNumber = 1;
            }
            else
            {
                searchString = currentFilter;
            }

            ViewData["CurrentFilter"] = searchString;

            var employees = _employeeRepository.GetAllAsync();

            // Search functionality
            if (!string.IsNullOrEmpty(searchString))
            {
                if (!string.IsNullOrEmpty(searchString))
                {
                    if (searchString.Equals("Male", StringComparison.OrdinalIgnoreCase))
                    {
                        employees = employees.Where(e => e.Gender == "M");
                    }
                    else if (searchString.Equals("Female", StringComparison.OrdinalIgnoreCase))
                    {
                        employees = employees.Where(e => e.Gender == "F");
                    }
                    else if (searchString.Equals("Married", StringComparison.OrdinalIgnoreCase))
                    {
                        employees = employees.Where(e => e.MaritalStatus == "M");
                    }
                    else if (searchString.Equals("Single", StringComparison.OrdinalIgnoreCase))
                    {
                        employees = employees.Where(e => e.MaritalStatus == "S");
                    }
                    else
                    {
                        employees = employees.Where(e =>
                            e.FirstName.Contains(searchString) ||
                            e.LastName.Contains(searchString) ||
                            e.DeptId.ToString().Contains(searchString) ||
                            e.GradeCode.Contains(searchString) ||
                            e.EmpId.ToString().Contains(searchString)
                        );
                    }
                }


            }

            switch (sortOrder)
            {
                case "name_desc":
                    employees = employees.OrderByDescending(e => e.FirstName);
                    break;

                case "date_asc":
                    employees = employees.OrderBy(s => s.DateOfBirth);
                    break;
                case "date_desc":
                    employees = employees.OrderByDescending(s => s.DateOfBirth);
                    break;

                default:
                    employees = employees.OrderBy(e => e.FirstName);
                    break;
            }

            // Ensure pageNumber is at least 1
            if (pageNumber < 1)
            {
                pageNumber = 1;
            }

            int pageSize = 10;
            return View(await PaginatedList<EmployeeViewModel>.CreateAsync(employees, pageNumber, pageSize));

        }


        //GET: Employee/Add
        [HttpGet]
        public async Task<IActionResult> Add()
        {
            var departments = await _employeeRepository.GetAllDepartments();
           
            ViewBag.Departments = new SelectList(departments, "DeptId", "DeptName");

            return View();
        }

        //POST: Employee/Add
        [HttpPost]
        public async Task<IActionResult> Add(EmployeeViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model); // Return to the form with validation errors
            }


            // Save the employee to the database
            try
            {
                await _employeeRepository.AddAsync(model);
                // Redirect to List all department page
                return RedirectToAction("Index", "Employee");
            }
            catch(InvalidInputException ex)
            {
                ViewBag.ErrorMessage = ex.Message;
                return View(model);
            }
        }


        //GET: Employee/Edit
        [HttpGet]
        public async Task<IActionResult> Edit(string id)
        {
            //Fetch department details
            var departments = await _employeeRepository.GetAllDepartments();
            ViewBag.Departments = new SelectList(departments, "DeptId", "DeptName");

            //Fetch the employee details
            var employee = await _employeeRepository.GetByIdAsync(id);
            return View(employee);
        }

        //POST: Employee/Edit
        [HttpPost]
        public async Task<IActionResult> Edit(EmployeeViewModel employee)
        {

            if (!ModelState.IsValid)
            {
                return View(employee); // Return to the form with validation errors
            }
            //Update the database with modified details
            await _employeeRepository.UpdateAsync(employee);

            // Redirect to List all department page
            return RedirectToAction("Index", "Employee");
        }

        //GET: /Department/Delete
        [HttpGet]
        public async Task<IActionResult> Delete(string id)
        {
            //Delete the data from database
            await _employeeRepository.DeleteAsync(id);
            // Redirect to List all department page
            return RedirectToAction("Index", "Employee");
        }

        public IActionResult Upload()
        {
            if (HttpContext.Session.GetString("UserType") != ("Admin"))
            {
                return Unauthorized();
            }
            return View(new EmployeeViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Upload(EmployeeViewModel vm)
        {
            if (HttpContext.Session.GetString("UserType") != ("Admin"))
            {
                return Unauthorized();
            }
            if (vm.File != null)
            {
                //try
                //{
                //    await _employeeRepository.UploadFileAsync(vm.File);
                //}
                //catch (InvalidFileException e)
                //{

                //}
                await _employeeRepository.UploadFileAsync(vm.File);
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
