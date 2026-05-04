using Microsoft.EntityFrameworkCore;

public class StudentRepository : IStudentRepository
{
    private readonly AppDbContext _context;
    public StudentRepository(AppDbContext context) => _context = context;

    public async Task<int> CountAsync()
    {
        int total = await _context.Students.CountAsync();
        return total;
    }

    public async Task<Student> CreateAsync(StudentRequestDTO request)
    {
        var student = new Student
        {
            FullName = request.FullName,
            Email = request.Email,
            Age = request.Age,
            ClassId = request.ClassId
        };

        await _context.Students.AddAsync(student);
        await _context.SaveChangesAsync();

        return student;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var student = await _context.Students.FindAsync(id);
        if (student == null) { return false; }

        _context.Students.Remove(student);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ExistsEmailAsync(string email)
    {
        bool student = await _context.Students.AnyAsync(s => s.Email == email);
        return student;
    }

    public async Task<List<StudentResponseDTO>> GetAllAsync()
    {
        var students = await _context.Students
            .Include(s => s.Class)
            .Select(s => new StudentResponseDTO
            {
                Id = s.Id,
                FullName = s.FullName,
                Email = s.Email,
                Age = s.Age,
                ClassId = s.Class!.Id,
                ClassName = s.Class!.ClassName
            })
            .ToListAsync();
        return students;
    }

    public async Task<StudentResponseDTO?> GetByIdAsync(int id)
    {
        var student = await _context.Students.Include(s => s.Class).
                                              Select(s => new StudentResponseDTO
                                              {
                                                  Id = s.Id,
                                                  FullName = s.FullName,
                                                  Email = s.Email,
                                                  Age = s.Age,
                                                  ClassId = s.Class!.Id,
                                                  ClassName = s.Class!.ClassName
                                              }).FirstOrDefaultAsync(s => s.Id == id);
        return student;
    }
    public async Task<List<StudentResponseDTO>> Search(string keyword)
    {
        var student = await _context.Students.Where(s => s.FullName.Contains(keyword)).Select(s => new StudentResponseDTO
        {
            Id = s.Id,
            FullName = s.FullName,
            Email = s.Email,
            Age = s.Age,
            ClassId = s.Class!.Id,
            ClassName = s.Class!.ClassName
        }).ToListAsync();
        return student;
    }
    public async Task<List<StudentResponseDTO>> Page(int page, int pageSize)
    {
        var student = await _context.Students.Include(s => s.Class).
                                              Select(s => new StudentResponseDTO
                                              {
                                                  Id = s.Id,
                                                  FullName = s.FullName,
                                                  Email = s.Email,
                                                  Age = s.Age,
                                                  ClassId = s.Class!.Id,
                                                  ClassName = s.Class!.ClassName
                                              }).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return student;
    }
    public async Task<List<StudentResponseDTO>> GetByClassId(int classId)
    {
        var student = await _context.Students.Include(s => s.Class).
                                              Select(s => new StudentResponseDTO
                                              {
                                                  Id = s.Id,
                                                  FullName = s.FullName,
                                                  Email = s.Email,
                                                  Age = s.Age,
                                                  ClassId = s.Class!.Id,
                                                  ClassName = s.Class!.ClassName
                                              }).Where(s => s.ClassId == classId).ToListAsync();
        return student;
    }
    public async Task<bool> UpdateAsync(int id, StudentRequestDTO request)
    {
        var student = await _context.Students.FindAsync(id);
        if (student == null) return false;

        var checkclass = await _context.Classes.FindAsync(request.ClassId);
        if (checkclass == null) return false;

        student.FullName = request.FullName;
        student.Email = request.Email;
        student.Age = request.Age;
        student.ClassId = request.ClassId;
        await _context.SaveChangesAsync();
        return true;
    }


}
