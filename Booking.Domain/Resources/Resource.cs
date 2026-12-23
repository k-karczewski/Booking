using Booking.Domain.Common.Errors;
using Booking.Domain.Resources.Reservations;
using Booking.Domain.Resources.TimeSlots;
using Booking.Domain.Results;

namespace Booking.Domain.Resources
{
    public class Resource
    {
        public ResourceId Id { get; private init; }
        public string Name { get; private init; }
        public TimeSpan MinimumTimeFromNow { get; private init; }
        public TimeSpan MinimumTimeBetweenReservations { get; private init; }

        private List<Reservation> Reservations { get; init; }

        private Resource() { }

        private Resource(ResourceId id, string name, TimeSpan minimumTimeFromNow, TimeSpan minimumTimeBetweenReservations)
        {
            Id = id;
            Name = name;
            Reservations = new List<Reservation>();
            MinimumTimeFromNow = minimumTimeFromNow;
            MinimumTimeBetweenReservations = minimumTimeBetweenReservations;
        }

        public static DomainResult<Resource> Create(ResourceId id, string name, TimeSpan minimumTimeFromNow, TimeSpan minimumTimeBetweenReservations)
        {
            if (id.Value == default)
                throw new ArgumentException("Resource id must have a value");

            if (name is null || name.Trim() == string.Empty)
                return DomainResult<Resource>.FailedResult(DomainErrors.Resource.NameCannotBeEmpty);

            if (minimumTimeFromNow < TimeSpan.Zero)
                return DomainResult<Resource>.FailedResult(DomainErrors.Resource.MinimumTimeFromNowIsLessThanZero);

            if (minimumTimeBetweenReservations < TimeSpan.Zero)
                return DomainResult<Resource>.FailedResult(DomainErrors.Resource.MinimumTimeBetweenReservationsIsLessThanZero);

            var resource = new Resource(id, name, minimumTimeFromNow, minimumTimeBetweenReservations);

            return DomainResult<Resource>.SuccessResult(resource);
        }

        public DomainResult Reserve(ReservationId id, TimeSlot slot, Guid userId, DateTimeOffset now)
        {
            if (id.Value == default)
                throw new ArgumentException("Reservation id must have a value");

            if (slot.Start < now)
                return DomainResult.FailedResult(DomainErrors.Resource.TimeSlotStartsInThePast);

            if (slot.Start < now + MinimumTimeFromNow)
                return DomainResult.FailedResult(DomainErrors.Resource.TimeStartTooCloseToNow);

            var blockingReservations = Reservations.Where(x => x.Status != ReservationStatus.Cancelled);

            if (blockingReservations.Any(x => x.Slot.OverlapsWith(slot, TimeSpan.Zero)))
                return DomainResult.FailedResult(DomainErrors.Resource.TimeSlotOverlapsWithExistingReservation);

            if (blockingReservations.Any(x => x.Slot.OverlapsWith(slot, MinimumTimeBetweenReservations)))
                return DomainResult.FailedResult(DomainErrors.Resource.TimeSlotOverlapsWithMinimumTimeBetweenReservations);

            var reservation = new Reservation(id, slot, userId);
            Reservations.Add(reservation);

            return DomainResult.SuccessResult();
        }

        public DomainResult CancelReservation(ReservationId id, DateTimeOffset now)
        {
            var reservation = Reservations.FirstOrDefault(x => x.Id == id);

            if(reservation is null)
                return DomainResult.FailedResult(DomainErrors.Resource.ReservationNotFound);

            var cancelResult = reservation.Cancel(now);

            return cancelResult;
        }

        public DomainResult ConfirmReservation(ReservationId id, DateTimeOffset now)
        {
            var reservation = Reservations.FirstOrDefault(x => x.Id == id);

            if (reservation is null)
                return DomainResult.FailedResult(DomainErrors.Resource.ReservationNotFound);

            var confirmationResult = reservation.Confirm(now);
            return confirmationResult;
        }

        public DomainResult CompleteReservation(ReservationId id, DateTimeOffset now)
        {
            var reservation = Reservations.FirstOrDefault(x => x.Id == id);

            if (reservation is null)
                return DomainResult.FailedResult(DomainErrors.Resource.ReservationNotFound);

            var completeResult = reservation.Complete(now);
            return completeResult;
        }
    }
}
