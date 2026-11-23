using System.Collections.Generic;

namespace Florya.Application.Shared;

public class ApiResponse<T>
{
	public bool Success { get; private set; }

	public T? Data { get; private set; }

	public string? Message { get; private set; }

	public IEnumerable<string>? Errors { get; private set; }

	protected ApiResponse()
	{
	}

	public static ApiResponse<T> Ok(T data, string? message = null)
	{
		return new ApiResponse<T>
		{
			Success = true,
			Data = data,
			Message = message
		};
	}

	public static ApiResponse<T> Fail(string message, IEnumerable<string>? errors = null)
	{
		return new ApiResponse<T>
		{
			Success = false,
			Message = message,
			Errors = errors
		};
	}

	public static ApiResponse<T> Fail(IEnumerable<string> errors)
	{
		return new ApiResponse<T>
		{
			Success = false,
			Message = "Validasiya xətası.",
			Errors = errors
		};
	}
}
public class ApiResponse : ApiResponse<object>
{
	public static ApiResponse<object> Ok(string? message = null)
	{
		return ApiResponse<object>.Ok(null, message);
	}
}
