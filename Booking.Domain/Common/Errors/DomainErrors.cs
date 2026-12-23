namespace Booking.Domain.Common.Errors
{
    public static class DomainErrors
    {
        public static class Result
        {
            public static readonly ErrorDefinition DataAccessedFromFailedResult = ErrorDefinition.Create("Result.DataAccessedFromFailedResult", "Tried to access data from failed result");
            public static readonly ErrorDefinition FailedResultCreatedWithoutErrors = ErrorDefinition.Create("Result.FailedResultCreatedWithoutErrors", "Failed result object has to have at least one error");
            public static readonly ErrorDefinition PassedNullToSuccessResult = ErrorDefinition.Create("Result.PassedNullToSuccessResult", "Success result cannot store null data");
        }

        public static class TimeSlot
        {
            public static readonly ErrorDefinition StartDateAfterEndDate = ErrorDefinition.Create("TimeSlot.StartDateAfterEndDate", "Start date cannot be later than the end date");
        }

        public static class Reservation
        {
            public static readonly ErrorDefinition AlreadyCompleted = ErrorDefinition.Create("Reservation.AlreadyCompleted", "Reservation has been already completed");
            public static readonly ErrorDefinition AlreadyCancelled = ErrorDefinition.Create("Reservation.AlreadyCancelled", "Reservation has been already cancelled");
            public static readonly ErrorDefinition NotConfirmed = ErrorDefinition.Create("Reservation.NotConfirmed", "Reservation is not confirmed");
            public static readonly ErrorDefinition StartTimeAlreadyPassed = ErrorDefinition.Create("Reservation.StartTimeAlreadyPassed", "The reservation start time has already passed");
            public static readonly ErrorDefinition NotFinished = ErrorDefinition.Create("Reservation.NotFinished", "Reservation slot has not finished yet");
        }

        public static class Resource
        {
            public static readonly ErrorDefinition TimeSlotOverlapsWithExistingReservation = ErrorDefinition.Create("Resource.TimeSlotOverlapsWithExistingReservation", "Time slot overlaps with existing reservation");
            public static readonly ErrorDefinition TimeSlotStartsInThePast = ErrorDefinition.Create("Resource.TimeSlotStartsInThePast", "Reservation cannot start in the past");
            public static readonly ErrorDefinition TimeStartTooCloseToNow = ErrorDefinition.Create("Resource.TimeStartTooCloseToNow", "Reservation start is too close to now");
            public static readonly ErrorDefinition ReservationNotFound = ErrorDefinition.Create("Resource.ReservationNotFound", "Reservation not found");
            public static readonly ErrorDefinition NameCannotBeEmpty = ErrorDefinition.Create("Resource.NameCannotBeEmpty", "Name cannot be empty");
            public static readonly ErrorDefinition MinimumTimeFromNowIsLessThanZero = ErrorDefinition.Create("Resource.MinimumTimeFromNowIsLessThanZero", "Minimum time from now cannot be less than zero");
            public static readonly ErrorDefinition MinimumTimeBetweenReservationsIsLessThanZero = ErrorDefinition.Create("Resource.MinimumTimeBetweenReservationsIsLessThanZero", "Minimum time between reservations cannot be less than zero");
            public static readonly ErrorDefinition TimeSlotOverlapsWithMinimumTimeBetweenReservations = ErrorDefinition.Create("Resource.TimeSlotOverlapsWithMinimumTimeBetweenReservations", "Time slot overlaps with minimum time between reservations");
        }
    }
}
