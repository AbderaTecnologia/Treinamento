using Gestao_de_Cursos.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Gestao_de_Cursos.Data;
using Gestao_de_Cursos.DTOs;

namespace Gestao_de_Cursos.Controllers;


[ApiController]
[Route("api/courses")]
public class CoursesController : ControllerBase
{
    private readonly ApplicationDbContext _dbContext;
    public CoursesController(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<Course>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<Course>>> GetCourses()
    {
        var courses = await _dbContext.Courses
        .AsNoTracking()
        .ToListAsync();
        return Ok(courses);
    }
    
    [HttpGet("{id}")]
    public async Task<ActionResult<Course>> GetCourse(int id)
    {
        var course = await _dbContext.Courses.FindAsync(id);

        if (course is null)
        return NotFound();

        return Ok(course);
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<ActionResult<Course>> CreateCourse([FromBody] CreateCourseRequest request)
    {
        var course = new Course
        {
            Name = request.Name,
            Description = request.Description
        };

       _dbContext.Courses.Add(course);
       await _dbContext.SaveChangesAsync();
       return CreatedAtAction(nameof(GetCourse),new { id = course.Id }, course);
    }    
}