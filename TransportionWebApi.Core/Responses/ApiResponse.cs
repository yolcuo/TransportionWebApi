using TransportionWebApi.Core.Constants;
namespace TransportionWebApi.Core.Responses
{
    public class ApiResponse<T> : ILocalizableApiResponse
    {
        public bool Success { get; set; }

        public string Message { get; set; } = string.Empty;

        public T? Data { get; set; }

        public List<string> Errors { get; set; } = new();

        public static ApiResponse<T> Ok(
            T data,
            string message = ApiMessageKeys.Success)
        {
            return new ApiResponse<T>
            {
                Success = true,
                Message = message,
                Data = data
            };
        }
        public void LocalizeMessage(Func<string, string> translate)
        {
            if (!string.IsNullOrWhiteSpace(Message))
            {
                Message = translate(Message);
            }
        }
        public static ApiResponse<T> Fail(
            string message,
            List<string>? errors = null)
        {
            return new ApiResponse<T>
            {
                Success = false,
                Message = message,
                Data = default,
                Errors = errors ?? new List<string>()
            };
        }
    }
}