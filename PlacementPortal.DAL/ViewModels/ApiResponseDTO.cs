namespace PlacementPortal.DAL.ViewModels;

public class ApiResponseDTO<T> 
{
    public bool Success { get; set; } = false;
    public string? Message { get; set; }
    public T? Data { get; set; }

    public ApiResponseDTO(bool success, string message, T? data = default)
    {
        Success = success;
        Message = message;
        Data = data;
    }
}
