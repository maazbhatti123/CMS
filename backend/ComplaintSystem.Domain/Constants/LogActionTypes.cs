namespace ComplaintSystem.Domain.Constants;

// The only three kinds of log entries; constants prevent typos.
public static class LogActionTypes
{
    public const string Submitted = "Submitted";
    public const string Comment = "Comment";
    public const string StatusChange = "Status Change";
}
