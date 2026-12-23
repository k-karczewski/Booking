using Booking.Domain.Resources;
using Booking.Domain.Resources.Reservations;
using Booking.Domain.Resources.TimeSlots;

namespace Booking.Domain.Test.Helpers
{
    internal static class ResourceHelpers
    {
        internal static Resource CreateResourceWithReservation(int minutesFromNow, int minutesBetweenReservations)
        {
            var r = Resource.Create(new ResourceId(Guid.NewGuid()), "test", TimeSpan.FromMinutes(minutesFromNow), TimeSpan.FromMinutes(minutesBetweenReservations)).Data;

            var start = new DateTimeOffset(2000, 1, 1, 10, 0, 0, TimeSpan.Zero);
            var end = new DateTimeOffset(2000, 1, 1, 11, 0, 0, TimeSpan.Zero);
            var slot = TimeSlot.Create(start, end).Data;

            var reservationId = new ReservationId(Guid.NewGuid());
            var result = r.Reserve(reservationId, slot, Guid.NewGuid(), new DateTimeOffset(2000, 1, 1, 8, 0, 0, TimeSpan.Zero));

            return r;
        }
    }
}
