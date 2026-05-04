public class ServiceResult<T>
{
    public bool Success { get; set; }
    public string? Message { get; set; }
    public T? Data { get; set; }

    public static ServiceResult<T> Ok(string? message, T data) => 
        new () {Success = true, Message = message, Data = data };

    public static ServiceResult<T> Fail(string message) =>
        new() { Success = false, Message = message};
}
public class ServiceResultPage<T>
{
    public bool Success { get; set; }
    public string? Message { get; set; }
    public int page { get; set; }
    public int pageSize { get; set; }
    public int total { get; set; } = 0;
    public T? Data { get; set; }

    public static ServiceResultPage<T> OkPage(int page, int pageSize, int total,T data) =>
    new() { Success = true, page = page, pageSize = pageSize, total = total, Data = data };

    public static ServiceResultPage<T> Fail(string message) =>
    new() { Success = false, Message = message };
}
