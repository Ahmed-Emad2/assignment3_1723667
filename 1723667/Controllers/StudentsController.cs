using _1723667.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;

namespace _1723667.Controllers
{
    public class StudentsController : Controller
    {
        private readonly AppDbContext _context;

        // Injecting the database into our controller
        public StudentsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Students
        public async Task<IActionResult> Index(string searchString)
        {
            // 1. Fetch all students and Include() their related data
            var students = _context.Students
                .Include(s => s.Major)
                .Include(s => s.StudentDetails)
                .Include(s => s.Mentor)
                .Include(s => s.Courses)
                .AsQueryable();

            // 2. If the user types in the search bar, filter the results
            if (!string.IsNullOrEmpty(searchString))
            {
                students = students.Where(s => s.Name.Contains(searchString) ||
                                               (s.Major != null && s.Major.Name.Contains(searchString)));
            }

            // 3. Send the final list to the View (HTML page)
            return View(await students.ToListAsync());
        }
    }
}
