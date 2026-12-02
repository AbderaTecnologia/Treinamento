using Gestao_de_Cursos.Models;
using Microsoft.AspNetCore.Mvc;

namespace Gestao_de_Cursos.Controllers;

[ApiController]
[Route("api/courses")]
public class CoursesController : ControllerBase
{
    private static readonly IReadOnlyList<Course> Courses =
    [
        new Course
        {
            Id = 1,
            Name = "ASP.NET Core",
            Description = "Desenvolvimento de APIs web com ASP.NET Core."
        },
        new Course
        {
            Id = 2,
            Name = "C# Básico",
            Description = "Fundamentos da linguagem C#."
        },
        new Course
        {
            Id = 3,
            Name = "Banco de Dados",
            Description = "Conceitos fundamentais de bancos de dados relacionais."
        },
        new Course
        {
           Id = 4,
           Name = "Node.js",
           Description = "Desenvolvimento de aplicações web com Node.js."
        }
    ];

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<Course>), StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyList<Course>> GetCourses()
    {
        return Ok(Courses);
    }
}
