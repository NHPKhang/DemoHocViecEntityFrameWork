public class Student
{
    public int Id { get; set; }
    public string FullName { get; set; }
    public string Email { get; set; }
    public int Age { get; set; }
    public int ClassId { get; set; }
    public Class? Class { get; set; }
}


