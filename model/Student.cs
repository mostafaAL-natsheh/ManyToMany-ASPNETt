namespace Many_to_Many_Relationship_in_ASP.NET_Core.model;
public class Student
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public List<Course> Courses { get; set; } = new();
}