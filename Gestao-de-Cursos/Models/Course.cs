namespace Gestao_de_Cursos.Models;

public class Course
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    
    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}