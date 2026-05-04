public interface IStudentService
{
    Task<ServiceResult<List<StudentResponseDTO>>> GetAllAsync();
    Task<ServiceResult<StudentResponseDTO>> GetByIdAsync(int id);
    Task<ServiceResult<Student>> CreateAsync(StudentRequestDTO request);
    Task<ServiceResultPage<List<StudentResponseDTO>>> Page(int page, int pageSize);
    Task<ServiceResult<List<StudentResponseDTO>>> Search(string keyword);
    Task<ServiceResult<List<StudentResponseDTO>>> GetByClassId(int classId);
    Task<ServiceResult<bool>> UpdateAsync(int id, StudentRequestDTO request);
    Task<ServiceResult<bool>> DeleteAsync(int id);
    Task<ServiceResult<int>> CountAsync();
    Task<ServiceResult<bool>> ExistsEmailAsync(string email);
}

