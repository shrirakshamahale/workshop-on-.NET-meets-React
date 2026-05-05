using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Studentmanagement.Models;

namespace StudentCRUDapplication.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class StudentController : ControllerBase
    {
        private readonly StudentDBContext _studentDbContext;

        public StudentController(StudentDBContext studentDbContext)
        {
            _studentDbContext = studentDbContext;
        }

        // ✅ GET ALL
        [HttpGet("GetStudent")]
        public async Task<IEnumerable<Student>> GetStudents()
        {
            return await _studentDbContext.Students.ToListAsync();
        }

        // ✅ GET BY ID
        [HttpGet("GetStudentById/{id}")]
        public async Task<ActionResult<Student>> GetStudentById(int id)
        {
            var student = await _studentDbContext.Students.FindAsync(id);

            if (student == null)
                return NotFound($"Student with ID {id} not found");

            return Ok(student);
        }

        // ✅ ADD
        [HttpPost("AddStudent")]
        public async Task<ActionResult<Student>> AddStudent(Student objStudent)
        {
            _studentDbContext.Students.Add(objStudent);
            await _studentDbContext.SaveChangesAsync();

            return Ok(objStudent);
        }

        // ✅ UPDATE
        [HttpPut("UpdateStudent/{id}")]
        public async Task<IActionResult> UpdateStudent(int id, Student objStudent)
        {
            if (id != objStudent.Id)
                return BadRequest("ID mismatch");

            _studentDbContext.Entry(objStudent).State = EntityState.Modified;

            try
            {
                await _studentDbContext.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_studentDbContext.Students.Any(e => e.Id == id))
                    return NotFound($"Student with ID {id} not found");
                else
                    throw;
            }

            return Ok(objStudent);
        }

        // ✅ DELETE BY ID
        [HttpDelete("DeleteById/{id}")]
        public async Task<IActionResult> DeleteById(int id)
        {
            var student = await _studentDbContext.Students.FindAsync(id);

            if (student == null)
                return NotFound($"Student with ID {id} not found");

            _studentDbContext.Students.Remove(student);
            await _studentDbContext.SaveChangesAsync();

            return Ok($"Student with ID {id} deleted successfully");
        }

        // ✅ DELETE BY NAME
        [HttpDelete("DeleteByName/{name}")]
        public async Task<IActionResult> DeleteByName(string name)
        {
            var students = await _studentDbContext.Students
                .Where(s => s.Name == name)
                .ToListAsync();

            if (!students.Any())
                return NotFound($"No students found with name {name}");

            _studentDbContext.Students.RemoveRange(students);
            await _studentDbContext.SaveChangesAsync();

            return Ok($"Deleted {students.Count} student(s) with name {name}");
        }

        // 🔍 SEARCH BY ID
        [HttpGet("SearchById/{id}")]
        public async Task<ActionResult<Student>> SearchById(int id)
        {
            var student = await _studentDbContext.Students
                .FirstOrDefaultAsync(s => s.Id == id);

            if (student == null)
                return NotFound($"No student found with ID {id}");

            return Ok(student);
        }

        // 🔍 SEARCH BY NAME
        [HttpGet("SearchByName")]
        public async Task<ActionResult<IEnumerable<Student>>> SearchByName(string name)
        {
            var students = await _studentDbContext.Students
                .Where(s => s.Name.ToLower().Contains(name.ToLower()))
                .ToListAsync();

            if (!students.Any())
                return NotFound($"No students found with name {name}");

            return Ok(students);
        }
    }
}