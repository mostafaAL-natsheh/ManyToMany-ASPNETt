namespace Many_to_Many_Relationship_in_ASP.NET_Core.model;
public class Course
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public List<Student> Students { get; set; } = new();
}
