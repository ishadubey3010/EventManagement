using EventManagement.Domain.Enums;

namespace EventManagement.Domain.Rules;

public static class BookingRules
{
    public static BookingStatus StatusForNewBooking(int capacity, int confirmedCount) =>
        confirmedCount < capacity ? BookingStatus.Confirmed : BookingStatus.Waitlisted;

    public static int SlotsToPromote(int capacity, int confirmedCount, int waitlistedCount) =>
        Math.Clamp(capacity - confirmedCount, 0, waitlistedCount);
}
