using Gestao_de_Cursos.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Gestao_de_Cursos.Data;

namespace Gestao_de_Cursos.Controllers;


[ApiController]
[Route("api/students")]
public class StudentsController : ControllerBase
{
    private  readonly ApplicationDbContext _dbContext;

    public StudentsController(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<Student>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<Student>>> GetStudents()
    {
        var students = await _dbContext.Students
        .AsNoTracking()
        .ToListAsync();
        return Ok(students);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Student>> GetStudent(int id)
    {
        var student = await _dbContext.Students.FindAsync(id);

        if (student is null)
        return NotFound();

        return Ok(student);
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<ActionResult<Student>> CreateStudent([FromBody] Student student)
    {
        _dbContext.Students.Add(student);
        await _dbContext.SaveChangesAsync();
        return CreatedAtAction(nameof(GetStudent), new { id = student.Id }, student);
    }

    
}