using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Student> Students { get; set; }
    public DbSet<Class> Classes { get; set; }
    public DbSet<User> Users { get; set; }
    

protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Class>().HasData(
            new Class
            {
                Id = 1,
                ClassName = "Lớp Vật Lý"
            },
            new Class
            {
                Id = 2,
                ClassName = "Lớp Hóa Học"
            }
        );
        modelBuilder.Entity<User>().HasData(
        new User { Id = 1, Username = "admin", Password = "123456", Role = "Admin" },
        new User { Id = 2, Username = "user1", Password = "123456", Role = "User" });
    }
}
