namespace Library.Domain.ValueObjects;

public record class YearOfRelease
{
    private const int MIN_YEAR_OF_RELEASE = -10000;
    private const int MAX_YEAR_OF_RELEASE = 2100;
    public int Value { get; private init; }

    public YearOfRelease(int value)
    {
        if (value < MIN_YEAR_OF_RELEASE)
            throw new InvalidDataException(
                $"The year of release cannot be lower than {MIN_YEAR_OF_RELEASE}."
            );
        if (value < MAX_YEAR_OF_RELEASE)
            throw new InvalidDataException(
                $"The year of release cannot be higher than {MAX_YEAR_OF_RELEASE}."
            );
        Value = value;
    }
}
