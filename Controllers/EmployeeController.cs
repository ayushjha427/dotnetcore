using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data; // Changed
using WebApplication1.Models; // Changed

namespace WebApplication1.Controllers // Changed
{
    public class EmployeeController : Controller
    {
        private readonly ApplicationDbContext _context;

        // Inject the DbContext
        public EmployeeController(ApplicationDbContext context)
        {
            _context = context;
        }

        // This action serves your main view (the one you provided)
        // Make sure your view is at /Views/Employee/Index.cshtml
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<JsonResult> GetCountry()
        {
            var data = await _context.Countries.ToListAsync();
            // JSON property names are automatically camelCased
            // 'CountryName' becomes 'countryName', 'CountryId' becomes 'countryId'
            // Your JS (data[i].countryname, data[i].countryid) is looking for lowercase
            // Let's create an anonymous type to match your JS exactly
            var countries = data.Select(c => new { countryid = c.CountryId, countryname = c.CountryName });
            return Json(countries);
        }

        [HttpPost]
        public async Task<JsonResult> GetState(int A) // 'A' matches your 'data: { A: ... }'
        {
            var data = await _context.States.Where(s => s.CountryId == A).ToListAsync();
            // Match JS properties
            var states = data.Select(s => new { stateid = s.StateId, statename = s.StateName });
            return Json(states);
        }

        [HttpPost]
        public async Task<JsonResult> GetCity(int A)
        {
            var data = await _context.Cities.Where(c => c.StateId == A).ToListAsync();
            // Match JS properties
            var cities = data.Select(c => new { cityid = c.CityId, cityname = c.CityName });
            return Json(cities);
        }

        [HttpPost]
        public async Task<JsonResult> EmployeeGet()
        {
            // Join tables to get the names for display
            var data = await (from emp in _context.Employees
                              join c in _context.Countries on emp.CountryId equals c.CountryId
                              join s in _context.States on emp.StateId equals s.StateId
                              join ci in _context.Cities on emp.CityId equals ci.CityId
                              select new
                              {
                                  empid = emp.EmpId,
                                  name = emp.Name,
                                  mobile = emp.Mobile,
                                  countryname = c.CountryName, // This matches your JS
                                  statename = s.StateName,   // This matches your JS
                                  cityname = ci.CityName     // This matches your JS
                              }).ToListAsync();
            return Json(data);
        }

        [HttpPost]
        public async Task<JsonResult> EmployeeInsertUpdate(int empid, string name, string mobile, int country, int state, int city)
        {
            if (empid == 0) // Insert
            {
                var emp = new Employee
                {
                    Name = name,
                    Mobile = mobile,
                    CountryId = country,
                    StateId = state,
                    CityId = city
                };
                _context.Employees.Add(emp);
            }
            else // Update
            {
                var emp = await _context.Employees.FindAsync(empid);
                if (emp != null)
                {
                    emp.Name = name;
                    emp.Mobile = mobile;
                    emp.CountryId = country;
                    emp.StateId = state;
                    emp.CityId = city;
                }
            }

            await _context.SaveChangesAsync();
            return Json(new { success = true });
        }

        [HttpPost]
        public async Task<JsonResult> EmployeeDelete(int A)
        {
            var emp = await _context.Employees.FindAsync(A);
            if (emp != null)
            {
                _context.Employees.Remove(emp);
                await _context.SaveChangesAsync();
            }
            return Json(new { success = true });
        }

        [HttpPost]
        public async Task<JsonResult> EmployeeEdit(int A)
        {
            var data = await _context.Employees
                .Where(e => e.EmpId == A)
                .Select(e => new {
                    e.EmpId,
                    e.Name,
                    e.Mobile,
                    country = e.CountryId, // Matches 'data[0].country'
                    state = e.StateId,     // Matches 'data[0].state'
                    city = e.CityId        // Matches 'data[0].city'
                })
                .ToListAsync(); 

            return Json(data);
        }
    }
}