using _02_Get_With_EntityFramework.Data;
using _02_Get_With_EntityFramework.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace _02_Get_With_EntityFramework.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentDataController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public StudentDataController(ApplicationDbContext context)
        {
            _context = context;
        }

        //give all sudent data
        [HttpGet] // api/StudentData
        public async Task<ActionResult<List<StudentEntity>>> GetAllStudents()
        {
            var StudentsData = await _context.StudentTbl.ToListAsync();  
            return Ok(StudentsData); //create an ok response obj with status 200

        }
        [HttpGet("{id}")]
        public async Task<ActionResult<StudentEntity>> GetSpecificStudents(int id)
        {
            var student = await _context.StudentTbl.FindAsync(id);
            if (student == null)
            {
                return NotFound();
            }
            //var Studentdata=await _context.StudentTbl.Where(x=>x.Id==id).ToListAsync();
            return Ok(student);
        }

        [HttpPost]//take student
        public async Task<ActionResult<StudentEntity>> CreateStudents(StudentEntity std)
        {
           
            var student = await _context.StudentTbl.AddAsync(std);
            await _context.SaveChangesAsync();
            return Ok(student);
        }


        [HttpPatch("{id}")]//take student deatils and update them
        public async Task<ActionResult<StudentEntity>> UpdateStudents(int id, StudentEntity std )
        {
            if (id != std.Id)
            {
                return BadRequest();
            }

            _context.StudentTbl.Entry(std).State=EntityState.Modified;
            await _context.SaveChangesAsync();
            return Ok(std);
        }

        [HttpDelete("{id}")]//take student deatils and update them
        public async Task<ActionResult<StudentEntity>> DeleteStudents(int id)
        {
            
            var std = await _context.StudentTbl.FindAsync(id);
            if(std== null)
            {
                return NotFound();
            }
             _context.StudentTbl.Remove(std);
            await _context.SaveChangesAsync();
            return Ok();
        }

    }
}
