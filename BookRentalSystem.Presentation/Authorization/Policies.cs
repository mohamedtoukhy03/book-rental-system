namespace BookRentalSystem.Presentation.Authorization
{
    // Define policies
    public static class Policies
    {
        public const string AdminOnly = "AdminOnly";
        public const string SuperAdminOnly = "SuperAdminOnly";
        public const string UserOnly = "UserOnly";
    }
}
