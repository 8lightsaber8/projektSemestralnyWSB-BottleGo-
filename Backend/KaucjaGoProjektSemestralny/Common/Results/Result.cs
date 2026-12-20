

namespace KaucjaGoProjektSemestralny.Common.Results;

public class Result<T>
{
    public bool IsSuccess { get; }
    public T? Value { get; }
    public ResultStatus Status { get; }
    public string? Error { get; }
    public string? Code { get; }

    private Result(
        bool isSuccess,
        T? value,
        ResultStatus status,
        string? error,
        string? code)
    {
        IsSuccess = isSuccess;
        Value = value;
        Status = status;
        Error = error;
        Code = code;
    }
    public static Result<T> Success(T value)
    {
        if (value == null)
            ArgumentNullException.ThrowIfNull(value);

        return new Result<T>(
            true,
            value,
            ResultStatus.Success,
            null,
            null
        );
    }
    public static Result<T> Failure(
        ResultStatus status,
        string error,
        string code)
         {
        if (!Enum.IsDefined(status) || status == ResultStatus.Success)
            throw new ArgumentException("Invalid failure status.", nameof(status));
        ArgumentException.ThrowIfNullOrWhiteSpace(error);
        ArgumentException.ThrowIfNullOrWhiteSpace(code);
        return new Result<T>(
            false,
            default,
            status,
            error,
            code
        );
    }
}
