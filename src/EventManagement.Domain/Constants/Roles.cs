namespace EventManagement.Domain.Constants;

public static class Roles
{
    public const string Admin = "Admin";
    public const string Organiser = "Organiser";
    public const string Participant = "Participant";

    public static readonly string[] All = [Admin, Organiser, Participant];
}