namespace CollatzSequence.Core;

public class CollatzResult
{
    public required string Input { get; init; }
    public required long Operations2k { get; init; }
    public required long Operations3k1 { get; init; }
    public required BigNumber MaximumMember { get; init; }
}
