namespace BaseLibrary;

public abstract class BaseClass
{
    // produces error
    public required string? Test { get; init => field = string.IsNullOrEmpty(value) ? null : value; }

    // works
    //public required string? Test { get; init; }
}
