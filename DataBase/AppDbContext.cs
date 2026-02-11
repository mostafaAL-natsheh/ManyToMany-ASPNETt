namespace Many_to_Many_Relationship_in_ASP.NET_Core.DataBase;
using Many_to_Many_Relationship_in_ASP.NET_Core.model;
using Microsoft.EntityFrameworkCore;
public class AppDBcontext : DbContext
{
    public AppDBcontext(DbContextOptions<AppDBcontext> options)
        : base(options)
    {
    }
    public DbSet<Student> Students { get; set; }
    public DbSet<Course> Courses { get; set; }
}