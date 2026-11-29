namespace CourseHub.Lab19.Responses
{
    public class ApiResponse<T>
    {
        public int Status { get; set; }

        public string Message { get; set; } = string.Empty;

        public bool Success { get; set; }

        public T? Data { get; set; }

        public static ApiResponse<T> CreateSuccess(
            T? data,
            string message,
            int status)
        {
            return new ApiResponse<T>
            {
                Status = status,
                Message = message,
                Success = true,
                Data = data
            };
        }

        public static ApiResponse<T> CreateFailure(
            string message,
            int status)
        {
            return new ApiResponse<T>
            {
                Status = status,
                Message = message,
                Success = false,
                Data = default
            };
        }
    }
}
