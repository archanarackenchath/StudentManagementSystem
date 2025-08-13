using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentDbApi.Data;
using StudentDbApi.Models;
using EFStudentDbContext = StudentDbApi.Data.EFStudentDbContext;

namespace StudentDbApi.Controllers
{
    // This sets the route prefix to api/tblstudents
    [Route("api/[controller]")]
    [ApiController]
    public class TblStudentsController : ControllerBase
    {
        private readonly Data.EFStudentDbContext _context;

        // Injecting the DbContext via constructor
        public TblStudentsController(EFStudentDbContext context)
        {
            _context = context;
        }

        // GET: api/TblStudents
        // Fetches all students from the database
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TblStudent>>> GetTblStudents()
        {
            return await _context.TblStudents.ToListAsync();
        }

        // GET: api/TblStudents/5
        // Fetches a specific student by ID
        [HttpGet("{id}")]
        public async Task<ActionResult<TblStudent>> GetTblStudent(int id)
        {
            var student = await _context.TblStudents.FindAsync(id);

            if (student == null)
            {
                return NotFound(); // Return 404 if student not found
            }

            return student; // Return the student object
        }

        // POST: api/TblStudents
        // Adds a new student to the database
        [HttpPost]
        public async Task<ActionResult<TblStudent>> PostTblStudent(TblStudent student)
        {
            _context.TblStudents.Add(student);
            await _context.SaveChangesAsync();

            // Returns 201 Created with route to the new resource
            return CreatedAtAction(nameof(GetTblStudent), new { id = student.Id }, student);
        }

        // PUT: api/TblStudents/5
        // Updates an existing student by ID
        [HttpPut("{id}")]
        public async Task<IActionResult> PutTblStudent(int id, TblStudent student)
        {
            if (id != student.Id)
            {
                return BadRequest(); // 400 if URL ID and body ID don’t match
            }

            _context.Entry(student).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync(); // Save updates
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TblStudentExists(id))
                {
                    return NotFound(); // 404 if student doesn’t exist anymore
                }
                else
                {
                    throw; // Rethrow unexpected exception
                }
            }

            return NoContent(); // 204 No Content for success
        }

        // DELETE: api/TblStudents/5
        // Deletes a student by ID
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTblStudent(int id)
        {
            var student = await _context.TblStudents.FindAsync(id);
            if (student == null)
            {
                return NotFound(); // 404 if student not found
            }

            _context.TblStudents.Remove(student);
            await _context.SaveChangesAsync();

            return NoContent(); // 204 on successful deletion
        }

        // Checks whether a student with given ID exists
        private bool TblStudentExists(int id)
        {
            return _context.TblStudents.Any(e => e.Id == id);
        }
    }
}
