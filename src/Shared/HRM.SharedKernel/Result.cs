namespace HRM.SharedKernel;

/// <summary>Kết quả của handler: thành công, hoặc một mã lỗi kèm danh sách vi phạm (422 violations[]).</summary>
public class Result
{
    protected Result(bool isSuccess, string? errorCode, IReadOnlyList<Error> errors)
    {
        IsSuccess = isSuccess;
        ErrorCode = errorCode;
        Errors = errors;
    }

    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public string? ErrorCode { get; }
    public IReadOnlyList<Error> Errors { get; }

    public static Result Success() => new(true, null, []);
    public static Result Failure(string errorCode, params Error[] errors) => new(false, errorCode, errors);
    public static Result<T> Success<T>(T value) => Result<T>.Success(value);
}

public sealed class Result<T> : Result
{
    private readonly T? _value;

    private Result(T? value, bool isSuccess, string? errorCode, IReadOnlyList<Error> errors)
        : base(isSuccess, errorCode, errors) => _value = value;

    public T Value => IsSuccess
        ? _value!
        : throw new InvalidOperationException("Không có giá trị khi kết quả thất bại.");

    public static Result<T> Success(T value) => new(value, true, null, []);
    public static new Result<T> Failure(string errorCode, params Error[] errors) => new(default, false, errorCode, errors);
}
