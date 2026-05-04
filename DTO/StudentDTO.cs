public class StudentRequestDTO
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int Age { get; set; }
    public int ClassId { get; set; }
}
public class StudentResponseDTO
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int Age { get; set; }
    public int ClassId { get; set; }
    public string ClassName { get; set; } = string.Empty; 
}
