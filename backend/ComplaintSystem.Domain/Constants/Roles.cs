namespace ComplaintSystem.Domain.Constants;

// Central constants prevent typos when checking roles in controllers, services, and JWT claims.
public static class Roles
{
    public const string User = "User";
    public const string Admin = "Admin";
}
