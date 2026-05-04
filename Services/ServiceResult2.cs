public class ServiceResult2<T>
{
    public bool? Success { get; set; }
    public string? Message { get; set; }
    public T? Data { get; set; }

    public static ServiceResult2<T> Ok(string? message, T? data) =>
        new() { Success = true, Message = message, Data = data };
    public static ServiceResult2<T> False(string? message) =>
        new() { Success = false, Message = message };

}

