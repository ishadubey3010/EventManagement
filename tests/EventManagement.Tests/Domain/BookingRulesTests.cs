using EventManagement.Domain.Enums;
using EventManagement.Domain.Rules;
using Xunit;

namespace EventManagement.Tests.Domain;

public class BookingRulesTests
{
    [Theory]
    [InlineData(10, 0, BookingStatus.Confirmed)]
    [InlineData(10, 9, BookingStatus.Confirmed)]
    [InlineData(10, 10, BookingStatus.Waitlisted)]
    [InlineData(10, 11, BookingStatus.Waitlisted)]
    [InlineData(1, 0, BookingStatus.Confirmed)]
    [InlineData(1, 1, BookingStatus.Waitlisted)]
    public void StatusForNewBooking_ConfirmsOnlyWhenSeatIsFree(
        int capacity, int confirmed, BookingStatus expected)
    {
        Assert.Equal(expected, BookingRules.StatusForNewBooking(capacity, confirmed));
    }

    [Theory]
    [InlineData(5, 3, 10, 2)]   // 2 free seats, many waiting
    [InlineData(5, 3, 1, 1)]    // 2 free seats, only 1 waiting
    [InlineData(5, 5, 4, 0)]    // event is full
    [InlineData(5, 7, 4, 0)]    // over capacity never gives a negative number
    [InlineData(5, 0, 0, 0)]    // nobody waiting
    public void SlotsToPromote_NeverExceedsFreeSeatsOrWaitlist(
        int capacity, int confirmed, int waitlisted, int expected)
    {
        Assert.Equal(expected, BookingRules.SlotsToPromote(capacity, confirmed, waitlisted));
    }
}
