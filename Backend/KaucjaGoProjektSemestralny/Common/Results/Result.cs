

namespace KaucjaGoProjektSemestralny.Common.Results;

public class Result<T>
{
    public bool IsSuccess { get; }
    public T? Value { get; }
    public ResultStatus Status { get; }
    public string? Error { get; }

    private Result(
        bool isSuccess,
        T? value,
        ResultStatus status,
        string? error)
    {
        IsSuccess = isSuccess;
        Value = value;
        Status = status;
        Error = error;
    }
    public static Result<T> Success(T value)
    {
        if (value == null)
            ArgumentNullException.ThrowIfNull(value);
        return new Result<T>(
            true,
            value,
            ResultStatus.Success,
            null
        );
    }
    public static Result<T> Failure(
        ResultStatus status,
        string error)
    {
        if (status == ResultStatus.Success)
            throw new ArgumentException("Failure status cannot be Success.");
        if (!Enum.IsDefined(status) || status == ResultStatus.Success)
            throw new ArgumentException("Invalid failure status.", nameof(status));
        return new Result<T>(
            false,
            default,
            status,
            error
        );
    }
}
