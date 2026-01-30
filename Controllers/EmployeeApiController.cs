using Microsoft.AspNetCore.Mvc;
using EmployeePayroll.Data;
using EmployeePayroll.Models;
using EmployeePayroll.Helpers;

namespace EmployeePayroll.Controllers
{
    [ApiController]
    [Route("api/Employee")]
    public class EmployeeApiController : ControllerBase
    {
        private readonly EmployeeDbContext employee_db; // <-- DbContext

        public EmployeeApiController(EmployeeDbContext context)
        {
            employee_db = context;
        }

        [HttpGet("GetAllEmployees")]
        public IActionResult GetAll() => Ok(employee_db.employees.ToList());    

        [HttpGet("getEmployeeDetails")]
        public IActionResult getEmployeeDetails(int id)
        {
            var emp = employee_db.employees.FirstOrDefault(e => e.Id == id);
            if (emp == null) return NotFound();
            return Ok(emp);
        }

        [HttpGet("getEmployeeDetailstoEdit")]
        public IActionResult getEmployeeDetailstoEdit(int id)
        {
            var emp = employee_db.employees.FirstOrDefault(e => e.Id == id);
            if (emp == null) return NotFound();
            return Ok(emp);
        }

        [HttpGet("getEmployeeDetailstoDelete")]
        public IActionResult getEmployeeDetailstoDelete(int id)
        {
            var emp = employee_db.employees.FirstOrDefault(e => e.Id == id);
            if (emp == null) return NotFound();
            return Ok(emp);
        }

        [HttpGet("getEmployeeDetailstoCompute")]
        public IActionResult getEmployeeDetailstoCompute(int id)
        {
            var emp = employee_db.employees.FirstOrDefault(e => e.Id == id);
            if (emp == null) return NotFound();
            return Ok(emp);
        }

        [HttpPost("AddEmployee")]
        public IActionResult AddEmployee([FromBody] AddEmployeeViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(new
                {
                    errors = ModelState
                    .Where(x => x.Value != null && x.Value.Errors.Count > 0) // Added null check
                    .ToDictionary(
                        x => x.Key,
                        x => x.Value!.Errors.Select(e => e.ErrorMessage).ToArray() // Added ! operator
                    )
                });

            var employee = new Employee
            {
                EmployeeNumber = EmployeeHelper.GenerateEmployeeNumber(
                model.first_name, model.last_name, model.birthday),
                LastName = CapitalizeFirstLetter.Capitalize(model.last_name),
                FirstName = CapitalizeFirstLetter.Capitalize(model.first_name),
                MiddleName = CapitalizeFirstLetter.Capitalize(model.middle_name ?? ""),
                Birthday = DateOnly.FromDateTime(model.birthday),
                DailyRate = model.daily_rate,
                WorkingDays = model.working_days.ToUpper()
            };

            employee_db.employees.Add(employee);
            employee_db.SaveChanges();

            return Ok(new { success = true , added = true});
        }

        [HttpPut("UpdateEmployee")]
        public IActionResult UpdateEmployee(int id, [FromBody] AddEmployeeViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(new
                {
                    errors = ModelState
                    .Where(x => x.Value != null && x.Value.Errors.Count > 0) // Added null check
                    .ToDictionary(
                        x => x.Key,
                        x => x.Value!.Errors.Select(e => e.ErrorMessage).ToArray() // Added ! operator
                    )
                });

            var emp = employee_db.employees.FirstOrDefault(e => e.Id == id);
            if (emp == null) return NotFound();

            emp.FirstName = model.first_name;
            emp.LastName = CapitalizeFirstLetter.Capitalize(model.last_name);
            emp.FirstName = CapitalizeFirstLetter.Capitalize(model.first_name);
            emp.MiddleName = CapitalizeFirstLetter.Capitalize(model.middle_name ?? "");
            emp.Birthday = DateOnly.FromDateTime(model.birthday);
            emp.DailyRate = model.daily_rate;
            emp.WorkingDays = model.working_days.ToUpper();

            employee_db.SaveChanges();

            return Ok(new { success = true , update = true});
        }

        [HttpDelete("DeleteEmployee/{id}")]
        public IActionResult DeleteEmployee(int id)
        {
            var emp = employee_db.employees.FirstOrDefault(e => e.Id == id);

            if (emp == null)
                return NotFound();

            // SOFT DELETE
            emp.LogDel = 1;

            employee_db.SaveChanges();

            return Ok(new { success = true });
        }

        [HttpGet("ComputePayroll")]
        public IActionResult ComputePayroll(DateTime start_date, DateTime end_date, decimal daily_rate, string working_days, DateTime birthday)
        {
            

            if (start_date > end_date)
            {
                return BadRequest(new { error = "\"Start\" date must be earlier than or equal to \"End\" date." });
            }

            int validDaysCount = 0;
            DateTime tempDate = start_date;
            

            while (tempDate <= end_date)
            {
                int dayOfWeek = (int)tempDate.DayOfWeek; // Sunday = 0, Monday = 1, ..., Saturday = 6

                if (working_days == "MWF"){
                    // Explicitly check for Monday, Wednesday, or Friday
                    if (dayOfWeek == 1 || dayOfWeek == 3 || dayOfWeek == 5) {
                        validDaysCount++;
                    }
                }
                else if (working_days == "TTHS")
                {
                    // Explicitly check for Tuesday, Thursday, or Saturday
                    if (dayOfWeek == 2 || dayOfWeek == 4 || dayOfWeek == 6) {
                        validDaysCount++;
                    }
                }

                tempDate = tempDate.AddDays(1);
            }

            decimal birthdayBonus = 0;
            DateTime checkDate = new DateTime(start_date.Year, birthday.Month, birthday.Day);
            if (checkDate >= start_date && checkDate <= end_date)
            {
                birthdayBonus = daily_rate;
            }

            decimal totalPay = (validDaysCount * daily_rate) + birthdayBonus;

            return Ok(new
            {
                birthdayBonus = birthdayBonus,
                totalPay = totalPay,
            });
        }
    }
}