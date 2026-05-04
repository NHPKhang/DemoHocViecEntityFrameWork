public interface IStudentRepository
{
    Task<List<StudentResponseDTO>> GetAllAsync();
    Task<StudentResponseDTO?> GetByIdAsync(int id);
    Task<List<StudentResponseDTO>> Page(int page, int pageSize);
    Task<List<StudentResponseDTO>> Search(string keyword);
    Task<List<StudentResponseDTO>> GetByClassId(int classId);
    Task<Student> CreateAsync(StudentRequestDTO request);
    Task<bool> UpdateAsync(int id, StudentRequestDTO request);
    Task<bool> DeleteAsync(int id);
    Task<int> CountAsync();
    Task<bool> ExistsEmailAsync(string email);
}