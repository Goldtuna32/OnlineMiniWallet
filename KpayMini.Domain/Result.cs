using KpayMini.Domain.Models;

namespace KpayMini.Domain
{
    public class Result<T>
    {
        public bool IsSuccess { get; set; }
        public bool IsError { get { return !IsSuccess; } }
        public bool IsNotFound { get { return Type == ResponseEnu.NotFound; } }
        public bool IsValidationError { get { return Type == ResponseEnu.ValidationError; } }
        public bool IsUnauthorized { get { return Type == ResponseEnu.Unauthorized; } }
        public bool IsBadRequest { get { return Type == ResponseEnu.BadRequest; } }
        private ResponseEnu Type { get; set; }
        public T? Data { get; set; }
        public string Message { get; set; }

        public static Result<T> Sucess(T data, string message = "Success")
        {
            return new Result<T>
            {
                IsSuccess = true,
                Type = ResponseEnu.Success,
                Data = data,
                Message = message
            };
        }
        public static Result<T> Sucess(string message = "Success", T? data = default)
        {
            return new Result<T>
            {
                IsSuccess = true,
                Type = ResponseEnu.Success,
                Data = data,
                Message = message
            };
        }

        public static Result<T> Error(string message, T? data = default)
        {
            return new Result<T>
            {
                IsSuccess = false,
                Type = ResponseEnu.Error,
                Data = data,
                Message = message
            };
        }
        public static Result<T> ValidationError(string message, T? data = default)
        {
            return new Result<T>
            {
                IsSuccess = false,
                Type = ResponseEnu.ValidationError,
                Data = data,
                Message = message
            };
        }
        public static Result<T> NotFound(string message, T? data = default)
        {
            return new Result<T>
            {
                IsSuccess = false,
                Type = ResponseEnu.NotFound,
                Data = data,
                Message = message
            };
        }
        public static Result<T> UnAuthorized(string message, T? data = default)
        {
            return new Result<T>
            {
                IsSuccess = false,
                Type = ResponseEnu.Unauthorized,
                Data = data,
                Message = message
            };
        }
        public static Result<T> BadRequest(string message, T? data = default)
        {
            return new Result<T>
            {
                IsSuccess = false,
                Type = ResponseEnu.BadRequest,
                Data = data,
                Message = message
            };
        }



    }
}
