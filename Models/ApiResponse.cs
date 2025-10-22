namespace QQMusicApi.Models;

public class ApiResponse<T>
{
    public int Result { get; set; }
    public T? Data { get; set; }
    public string? ErrMsg { get; set; }
    public string? Message { get; set; }
}

public class ApiResponse : ApiResponse<object>
{
}
