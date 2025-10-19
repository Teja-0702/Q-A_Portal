// Models/ApiResponse.cs
namespace Backend.Presentation;
// Generic version for successful responses with data
public class ApiResponse<T>
{
    public T Data { get; set; }
    public int StatusCode { get; set; }
    public List<string> ErrorList { get; set; } = new();
}

// Non-generic version for responses without data
public class ApiResponse
{
    public object Data { get; set; } = null!;
    public int StatusCode { get; set; }
    public List<string> ErrorList { get; set; } = new();
}