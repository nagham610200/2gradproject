namespace MedicalRobot.API.Common
{
    public class ApiResponse<T>
    {
        public bool Success { get; set; } = true;
        public string Message { get; set; } = "Success";
        public T Data { get; set; }

        public ApiResponse(T data, string message = "Success")
        {
            Data = data;
            Message = message;
            Success = true;
        }

        public ApiResponse(string message)
        {
            Success = false;
            Message = message;
            Data = default!;
        }
    }
}