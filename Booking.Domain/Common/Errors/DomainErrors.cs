namespace Booking.Domain.Common.Errors
{
    public static class DomainErrors
    {
        public static class Result
        {
            public static readonly ErrorDefinition DataAccessedFromFailedResult = new("0000", "Tried to access data from failed result");
            public static readonly ErrorDefinition FailedResultCreatedWithoutErrors = new("0001", "Failed result object has to have at least one error");
            public static readonly ErrorDefinition PassedNullToSuccessResult = new("0002", "Success result cannot store null data");
        }

        public static class TimeSlot
        {
            public static readonly ErrorDefinition StartDateAfterEndDate = new("1000", "Start date cannot be later than the end date");
        }
    }
}
