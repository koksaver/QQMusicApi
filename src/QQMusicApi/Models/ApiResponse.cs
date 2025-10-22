using Newtonsoft.Json;

namespace QQMusicApi.Models;

public class ApiResponse<T>
{
    [JsonProperty("result")]
    public int Result { get; set; }

    [JsonProperty("data")]
    public T? Data { get; set; }

    [JsonProperty("errMsg")]
    public string? ErrMsg { get; set; }
}

public class ApiResponse : ApiResponse<object>
{
}
