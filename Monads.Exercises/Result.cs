namespace Monads.Exercises;

// TODO: реализовать успешный результат, ошибку и Bind.
internal sealed class Result<T>
{
    public static Result<T> Success(T value) => throw new NotImplementedException();

    public static Result<T> Failure(string error) => throw new NotImplementedException();

    public Result<TResult> Bind<TResult>(Func<T, Result<TResult>> next) =>
        throw new NotImplementedException();
}
