namespace ComplaintSystem.Domain.Enums;

// Enum guarantees only valid workflow states can exist in code and database.
public enum ComplaintStatus
{
    Pending = 0,
    InProgress = 1,
    Resolved = 2
}
