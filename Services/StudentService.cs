

public class StudentService : IStudentService
{
    private readonly IStudentRepository _repo;
    public StudentService(IStudentRepository repo)
    {
        _repo = repo;
    }
    public async Task<ServiceResult<List<StudentResponseDTO>>> GetAllAsync()
    {
        var students = await _repo.GetAllAsync();
        if (students == null)
        {
            return ServiceResult<List<StudentResponseDTO>>.Fail("Không tìm thấy dữ liệu phù hợp");
        }
        return ServiceResult<List<StudentResponseDTO>>.Ok("", students);
    }
    public async Task<ServiceResult<StudentResponseDTO>> GetByIdAsync(int id)
    {
        if (id == 0) return ServiceResult<StudentResponseDTO>.Fail("Dữ liệu đầu vào không hợp lệ!");
        var student = await _repo.GetByIdAsync(id);
        if (student == null)
        {
            return ServiceResult<StudentResponseDTO>.Fail("Không tìm thấy dữ liệu phù hợp");
        }
        return ServiceResult<StudentResponseDTO>.Ok("", student);
    }
    public async Task<ServiceResult<Student>> CreateAsync(StudentRequestDTO request)
    {
        if (request.FullName == null || request.Email == null || request.Age == 0 || request.ClassId == 0)
            return ServiceResult<Student>.Fail("Hãy nhập đầy đủ thông tin");
        if (request.Age < 16 || request.Age > 30)
            return ServiceResult<Student>.Fail("Tuổi không hợp lệ!");

        bool check = await _repo.ExistsEmailAsync(request.Email);
        if(check) return ServiceResult<Student>.Fail("Email đã tồn tại!");

        var student = await _repo.CreateAsync(request);
        return ServiceResult<Student>.Ok("Tạo student thành công!",student);
    }

    public async Task<ServiceResultPage<List<StudentResponseDTO>>> Page(int page, int pageSize)
    {
        int total = await _repo.CountAsync();
        var students = await _repo.Page(page, pageSize);
        if (students == null)
        {
            return ServiceResultPage<List<StudentResponseDTO>>.Fail("Không tìm thấy dữ liệu phù hợp");
        }
        return ServiceResultPage<List<StudentResponseDTO>>.OkPage(page,pageSize,total,students);
    }

    public async Task<ServiceResult<List<StudentResponseDTO>>> Search(string keyword)
    {
        if(keyword == null) return ServiceResult<List<StudentResponseDTO>>.Fail("Dữ liệu đầu vào đang trống!");
        var students = await _repo.Search(keyword);
        if (students == null)
        {
            return ServiceResult<List<StudentResponseDTO>>.Fail("Không tìm thấy dữ liệu phù hợp");
        }
        return ServiceResult<List<StudentResponseDTO>>.Ok("", students);
    }

    public async Task<ServiceResult<List<StudentResponseDTO>>> GetByClassId(int classId)
    {
        if(classId == 0) return ServiceResult<List<StudentResponseDTO>>.Fail("Dữ liệu đầu vào không hợp lệ!");
        var students = await _repo.GetByClassId(classId);
        if (students == null)
        {
            return ServiceResult<List<StudentResponseDTO>>.Fail("Không tìm thấy dữ liệu phù hợp");
        }
        return ServiceResult<List<StudentResponseDTO>>.Ok("", students);
    }

    public async Task<ServiceResult<bool>> UpdateAsync(int id, StudentRequestDTO request)
    {
        var checkstudent = await _repo.GetByIdAsync(id);
        if (checkstudent == null) return ServiceResult<bool>.Fail("Student không tồn tại");

        if (request.Age < 16 || request.Age > 30)
            return ServiceResult<bool>.Fail("Tuổi không hợp lệ!");

        if (checkstudent.Email != request.Email)
        {
            bool check = await _repo.ExistsEmailAsync(request.Email);
            if (check) return ServiceResult<bool>.Fail("Email đã tồn tại!");
        }

        var student = await _repo.UpdateAsync(id, request);
        return ServiceResult<bool>.Ok("Cập nhật thành công!", student);
    }

    public async Task<ServiceResult<bool>> DeleteAsync(int id)
    {
        var checkstudent = await _repo.GetByIdAsync(id);
        if (checkstudent == null) return ServiceResult<bool>.Fail("Student không tồn tại");

        var delete = await _repo.DeleteAsync(id);
        return ServiceResult<bool>.Ok("Xóa thành công", delete);
    }

    public async Task<ServiceResult<int>> CountAsync()
    {
        var count = await _repo.CountAsync();
        if (count == 0) return ServiceResult<int>.Fail("Không có dữ liệu student!");
        return ServiceResult<int>.Ok("", count);
    }

    public async Task<ServiceResult<bool>> ExistsEmailAsync(string email)
    {
        if(email==null) return ServiceResult<bool>.Fail("Email đang trống!");
        var check = await _repo.ExistsEmailAsync(email);
        return ServiceResult<bool>.Ok("", check);
    }
}

