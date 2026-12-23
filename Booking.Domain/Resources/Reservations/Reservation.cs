using Booking.Domain.Common.Errors;
using Booking.Domain.Resources.TimeSlots;
using Booking.Domain.Results;

namespace Booking.Domain.Resources.Reservations
{
    public class Reservation
    {
        internal ReservationId Id { get; private init; }
        internal ReservationStatus Status { get; private set; }
        internal TimeSlot Slot { get; private init; }
        internal Guid UserId { get; private init; }

        internal Reservation(ReservationId id, TimeSlot slot, Guid userId)
        {
            ArgumentNullException.ThrowIfNull(slot);

            Id = id;
            Status = ReservationStatus.Pending;
            Slot = slot;
            UserId = userId;
        }

        internal DomainResult Confirm(DateTimeOffset now)
        {
            if (Status == ReservationStatus.Completed)
                return DomainResult.FailedResult(DomainErrors.Reservation.AlreadyCompleted);

            if (Status == ReservationStatus.Cancelled)
                return DomainResult.FailedResult(DomainErrors.Reservation.AlreadyCancelled);

            if (now >= Slot.Start)
                return DomainResult.FailedResult(DomainErrors.Reservation.StartTimeAlreadyPassed);

            Status = ReservationStatus.Confirmed;
            return DomainResult.SuccessResult();
        }

        internal DomainResult Cancel(DateTimeOffset now)
        {
            if (Status == ReservationStatus.Completed)
                return DomainResult.FailedResult(DomainErrors.Reservation.AlreadyCompleted);

            if (now >= Slot.Start)
                return DomainResult.FailedResult(DomainErrors.Reservation.StartTimeAlreadyPassed);

            Status = ReservationStatus.Cancelled;
            return DomainResult.SuccessResult();
        }

        internal DomainResult Complete(DateTimeOffset now)
        {
            if (Status == ReservationStatus.Cancelled)
                return DomainResult.FailedResult(DomainErrors.Reservation.AlreadyCancelled);

            if (Status == ReservationStatus.Pending)
                return DomainResult.FailedResult(DomainErrors.Reservation.NotConfirmed);

            if (now < Slot.End)
                return DomainResult.FailedResult(DomainErrors.Reservation.NotFinished);

            Status = ReservationStatus.Completed;
            return DomainResult.SuccessResult();
        }
    }
}
