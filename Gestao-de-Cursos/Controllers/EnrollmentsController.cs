using Gestao_de_Cursos.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Gestao_de_Cursos.Data;

namespace Gestao_de_Cursos.Controllers;


[ApiController]
[Route("api/enrollments")]
public class EnrollmentsController : ControllerBase
{
    private readonly ApplicationDbContext _dbContext;

    public EnrollmentsController(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<Enrollment>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<Enrollment>>> GetEnrollments()
    {
        var enrollments = await _dbContext.Enrollments
        .AsNoTracking()
        .ToListAsync();
        return Ok(enrollments);
    }

     [HttpGet("{id}")]
    public async Task<ActionResult<Enrollment>> GetEnrollment(int id)
    {
        var enrollment = await _dbContext.Enrollments.FindAsync(id);

        if (enrollment is null)
        return NotFound();

        return Ok(enrollment);
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<ActionResult<Enrollment>> CreateEnrollment([FromBody] Enrollment enrollment)
    {
        var studentExists = await _dbContext.Students
            .AnyAsync(student => student.Id == enrollment.StudentId);
        if (!studentExists)
            return BadRequest($"StudentId {enrollment.StudentId} nao existe.");

        var courseExists = await _dbContext.Courses
            .AnyAsync(course => course.Id == enrollment.CourseId);
        if (!courseExists)
            return BadRequest($"CourseId {enrollment.CourseId} nao existe.");

        _dbContext.Enrollments.Add(enrollment);
        await _dbContext.SaveChangesAsync();
        return CreatedAtAction(nameof(GetEnrollment), new { id = enrollment.Id }, enrollment);
    }
}