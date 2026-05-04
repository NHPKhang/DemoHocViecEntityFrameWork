using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private readonly IStudentService _service;  

    public StudentsController(IStudentService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _service.GetAllAsync();
        if (!result.Success) return BadRequest(result.Message);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var student = await _service.GetByIdAsync(id);
        if (!student.Success) return BadRequest(student.Message);
        return Ok(student);
    }

    [HttpGet("search")]
    public async Task<IActionResult> GetBySearch([FromQuery] string keyword)
    {
        var student = await _service.Search(keyword);
        return Ok(student);
    }

    [HttpPost]
    public async Task<IActionResult> Create(StudentRequestDTO request)
    {
        var student = await _service.CreateAsync(request);
        if (!student.Success) return BadRequest(student.Message);
        return CreatedAtAction(nameof(GetById), new { id = student.Data!.Id }, student);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, StudentRequestDTO request)
    {
        var result = await _service.UpdateAsync(id, request);
        if (!result.Success) return BadRequest(result.Message);
        return Ok(result);
    }
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _service.DeleteAsync(id);
        if (!result.Success) return BadRequest(result.Message);
        return Ok(result);
    }

    [HttpGet("page")]
    public async Task<IActionResult> Page([FromQuery] int page = 1, [FromQuery] int pageSize = 5)
    {
        var result = await _service.Page(page, pageSize);
        if (!result.Success) return BadRequest(result.Message);
        return Ok(result);
    }
    [HttpGet("class/{classId}")]
    public async Task<IActionResult> GetByClassId(int classId)
    {
        var student = await _service.GetByClassId(classId);
        if (student == null) { return NotFound(); }
        return Ok(new
        {
            data = student
        });
    }

    [HttpGet("count")]
    public async Task<IActionResult> Count()
    {
        var total = await _service.CountAsync();
        return Ok(total);
    }

    [HttpGet("exists/{email}")]
    public async Task<IActionResult> ExistsEmail(string email)
    {
       var check = await _service.ExistsEmailAsync(email);
        return Ok(check);
    }

}

