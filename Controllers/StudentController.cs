using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentDbApi.Models;
using System.Runtime.InteropServices;

namespace StudentDbApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class StudentController : Controller
    {
        private readonly EFStudentDbContext _context;

        public StudentController(EFStudentDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var students = await _context.Students.ToListAsync();
            return Ok(students); 
        }
        [HttpPost]

        [HttpPost] 
        public async Task<IActionResult> Create([FromBody] Student student)
        {
            
            _context.Students.Add(student);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetAll), new { id = student.Id }, student);
        }
        [HttpPut]
        public async Task<IActionResult> Update(int id, [FromBody] Student student)
        {
            // Ensure the ID in the URL matches the student object's ID
            if (id != student.Id)
                return BadRequest(); // Return HTTP 400 if mismatch

            // Mark the student object as modified
            _context.Entry(student).State = EntityState.Modified;

            // Save changes asynchronously
            await _context.SaveChangesAsync();

            // Return HTTP 204 (No Content) to indicate success without data
            return NoContent();
        }

       
        [HttpDelete("{id}")] // This handles DELETE requests for removing a student
        public async Task<IActionResult> Delete(int id)
        {
            // Find the student by ID
            var student = await _context.Students.FindAsync(id);

            // If not found, return HTTP 404
            if (student == null)
                return NotFound();

            // Remove the student from the context
            _context.Students.Remove(student);

            // Save changes
            await _context.SaveChangesAsync();

            // Return HTTP 204 (No Content) to indicate deletion
            return NoContent();
        }
    }
}
