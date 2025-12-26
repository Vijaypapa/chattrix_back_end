namespace TLAB.Domain.Models.ResponseModel
{
    public class ResponseModel<T>
    {
        public T Data { get; set; }

        public int StatusCode { get; set; }

        public string Message { get; set; }

        public bool Success { get; set; }

        public bool IsSuccess() => StatusCode == 200;

        // Constructor with status code only
        public ResponseModel(int statusCode, string message = null)
        {
            StatusCode = statusCode;
            Message = message ?? GetDefaultMessageForStatusCode(statusCode);
            Success = statusCode == 200;
        }

        // Constructor with only message (assumes 400 error)
        public ResponseModel(string message)
        {
            StatusCode = 400;
            Message = message ?? GetDefaultMessageForStatusCode(400);
            Success = false;
        }

        // Constructor with data and message (assumes 200 success)
        public ResponseModel(T data, string message)
        {
            StatusCode = 200;
            Data = data;
            Message = message;
            Success = true;
        }

        // Constructor with data only (assumes 200 success)
        public ResponseModel(T data)
        {
            StatusCode = 200;
            Data = data;
            Message = "Request successful";
            Success = true;
        }

        // Full custom constructor: status, message, success, and data
        public ResponseModel(int statusCode, string message, bool success, T data = default)
        {
            StatusCode = statusCode;
            Message = message ?? GetDefaultMessageForStatusCode(statusCode);
            Success = success;
            Data = data;
        }

        // Default constructor (success)
        public ResponseModel()
        {
            StatusCode = 200;
            Message = "Request successful";
            Success = true;
        }

        private string GetDefaultMessageForStatusCode(int statusCode)
        {
            return statusCode switch
            {
                200 => "Success",
                400 => "Bad Request",
                401 => "Unauthorized",
                403 => "Forbidden",
                404 => "Resource Not Found",
                409 => "Conflict",
                500 => "Internal Server Error",
                _ => "Request Processed"
            };
        }
    }
}
