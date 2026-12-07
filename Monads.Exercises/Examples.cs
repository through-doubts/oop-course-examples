namespace Monads.Exercises;

internal sealed class Examples
{
    public string ExampleNullable(int id) =>
        FindPersonOrNull(id)?.Address?.City?.Name ?? "Unknown";

    public string ExampleOption(int id) =>
        FindPerson(id)
            .Bind(person => ToOption(person.Address))
            .Bind(address => ToOption(address.City))
            .Map(city => city.Name)
            .IfNone("Unknown");

    public Option<Person> FindPerson(int id) => ToOption(FindPersonOrNull(id));

    public bool TryParseInt(string input, out int result) =>
        int.TryParse(input, out result);

    public Result<int> ParseInt(string input) =>
        TryParseInt(input, out var result)
            ? Result<int>.Success(result)
            : Result<int>.Failure("Invalid number format");

    public Result<int> ExampleResult(string input) =>
        ParseInt(input).Bind(RequirePositive);

    private static Result<int> RequirePositive(int value) =>
        value > 0
            ? Result<int>.Success(value)
            : Result<int>.Failure("Expected a positive number");

    private static Option<T> ToOption<T>(T? value) where T : class =>
        value is null ? Option<T>.None : Option<T>.Some(value);

    private static Person? FindPersonOrNull(int id) => id switch
    {
        123 => new Person(new Address(new City("Пермь"))),
        124 => new Person(new Address(null)),
        _ => null
    };
}

internal sealed record Person(Address? Address);
internal sealed record Address(City? City);
internal sealed record City(string Name);
