using Booking.Domain.Common.Errors;
using Booking.Domain.Results;

namespace Booking.Domain.Resource
{
    public record TimeSlot
    {
        /// <summary>
        /// Inclusive start date of the time slot
        /// </summary>
        public DateTimeOffset Start { get; private init; }

        /// <summary>
        /// Exclusive end date of the time slot
        /// </summary>
        public DateTimeOffset End { get; private init; }

        private TimeSlot(DateTimeOffset start, DateTimeOffset end)
        {
            Start = start;
            End = end;
        }

        public bool OverlapsWith(TimeSlot slot)
        {
            return Start < slot.End && End > slot.Start;
        }

        public static DomainResult<TimeSlot> Create(DateTimeOffset start, DateTimeOffset end)
        {
            List<ErrorDefinition> errors = [];

            if(start >= end)
            {
                errors.Add(DomainErrors.TimeSlot.StartDateAfterEndDate);
                return DomainResult<TimeSlot>.FailedResult(errors);
            }

            var timeSlot = new TimeSlot(start, end);
            return DomainResult<TimeSlot>.SuccessResult(timeSlot);
        }
    }
}
