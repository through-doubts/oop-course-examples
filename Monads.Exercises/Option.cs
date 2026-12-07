namespace Monads.Exercises;

// TODO: реализовать Some, None и операции над ними.
internal sealed class Option<T> where T : notnull
{
    public static Option<T> None => throw new NotImplementedException();

    public static Option<T> Some(T value) => throw new NotImplementedException();

    public Option<TResult> Bind<TResult>(Func<T, Option<TResult>> next)
        where TResult : notnull => throw new NotImplementedException();

    public Option<TResult> Map<TResult>(Func<T, TResult> transform)
        where TResult : notnull => throw new NotImplementedException();

    public T IfNone(T fallback) => throw new NotImplementedException();
}
