using Booking.Domain.Common.Errors;
using Booking.Domain.Common.Exceptions;
using Booking.Domain.Resource;
using Booking.Domain.Results;

namespace Booking.Domain.Test.Resource
{
    public class TimeSlotTest
    {
        private (DateTimeOffset StartTime, DateTimeOffset EndTime) GetStartEndTimes(int startHour, int endHour, int day = 1, TimeSpan? offset = null)
        {
            if (offset is null)
                offset = TimeSpan.Zero;

            var start = new DateTimeOffset(2000, 1, day, startHour, 0, 0, offset.Value);
            var end = new DateTimeOffset(2000, 1, day, endHour, 0, 0, offset.Value);

            return (start, end);
        }

        private DomainResult<TimeSlot> GetTimeSlot(int startHour, int endHour, int day = 1, TimeSpan? offset = null)
        {
            var (slotStart, slotEnd) = GetStartEndTimes(startHour, endHour, day, offset);
            return TimeSlot.Create(slotStart, slotEnd);
        }

        [Fact]
        public void TimeSlotCreation_StartTimeBeforeEndTime_SuccessResult()
        {
            var (secondSlotStart, secondSlotEnd) = GetStartEndTimes(12, 15);
            var secondSlot = TimeSlot.Create(secondSlotStart, secondSlotEnd);

            Assert.True(secondSlot.Success);
            Assert.Empty(secondSlot.Errors);
            Assert.NotNull(secondSlot.Data);
        }

        [Fact]
        public void TimeSlotCreation_StartTimeEqualsEndTime_FailedResult()
        {
            var (secondSlotStart, secondSlotEnd) = GetStartEndTimes(12, 12);

            var secondSlot = TimeSlot.Create(secondSlotStart, secondSlotEnd);

            Assert.False(secondSlot.Success);
            Assert.Throws<DomainResultException>(() => secondSlot.Data);
            Assert.Single(secondSlot.Errors);
            Assert.Equal(DomainErrors.TimeSlot.StartDateAfterEndDate, secondSlot.Errors[0]);
        }

        [Fact]
        public void TimeSlotCreation_StartTimeAfterEndTime_FailedResult()
        {
            var (secondSlotStart, secondSlotEnd) = GetStartEndTimes(15, 12);

            var secondSlot = TimeSlot.Create(secondSlotStart, secondSlotEnd);

            Assert.False(secondSlot.Success);
            Assert.Throws<DomainResultException>(() => secondSlot.Data);
            Assert.Single(secondSlot.Errors);
            Assert.Equal(DomainErrors.TimeSlot.StartDateAfterEndDate, secondSlot.Errors[0]);
        }

        [Fact]
        public void OverlapCheck_SameTimeDifferentDay_NoOverlap()
        {
            var (firstSlotStart, firstSlotEnd) = GetStartEndTimes(12, 15);
            var (secondSlotStart, secondSlotEnd) = GetStartEndTimes(12, 15, 2);

            var firstSlot = TimeSlot.Create(firstSlotStart, firstSlotEnd).Data;
            var secondSlot = TimeSlot.Create(secondSlotStart, secondSlotEnd).Data;
            var overlapResult = secondSlot.OverlapsWith(firstSlot);

            Assert.False(overlapResult);
        }

        [Theory]
        [InlineData(12, 15, 1, 15, 17, 1)]
        [InlineData(15, 17, 1, 12, 15, 1)]
        public void OverlapCheck_SecondStartsWhenFirstEnds_NoOverlap(int firstStart, int firstEnd, int firstDay, int secondStart, int secondEnd, int secondDay)
        {
            var firstSlot = GetTimeSlot(firstStart, firstEnd, firstDay).Data;
            var secondSlot = GetTimeSlot(secondStart, secondEnd, secondDay).Data;
            var overlapResult = firstSlot.OverlapsWith(secondSlot);

            Assert.False(overlapResult);
        }

        [Theory]
        [InlineData(12, 15, 1, 9, 12, 1)]
        [InlineData(9, 12, 1, 12, 15, 1)]
        public void OverlapCheck_SecondEndsWhenFirstStarts_NoOverlap(int firstStart, int firstEnd, int firstDay, int secondStart, int secondEnd, int secondDay)
        {
            var firstSlot = GetTimeSlot(firstStart, firstEnd, firstDay).Data;
            var secondSlot = GetTimeSlot(secondStart, secondEnd, secondDay).Data;
            var overlapResult = firstSlot.OverlapsWith(secondSlot);

            Assert.False(overlapResult);
        }

        [Theory]
        [InlineData(12, 15, 1, 12, 15, 1)]
        public void OverlapCheck_TheSameTimeSlots_Overlap(int firstStart, int firstEnd, int firstDay, int secondStart, int secondEnd, int secondDay)
        {
            var firstSlot = GetTimeSlot(firstStart, firstEnd, firstDay).Data;
            var secondSlot = GetTimeSlot(secondStart, secondEnd, secondDay).Data;
            var overlapResult = firstSlot.OverlapsWith(secondSlot);

            Assert.True(overlapResult);
        }

        [Theory]
        [InlineData(12, 15, 1, 14, 17, 1)]
        [InlineData(14, 17, 1, 12, 15, 1)]
        public void OverlapCheck_StartTimeOverlapsFirstSlot_EndTimeAfterFirstSlot_Overlap(int firstStart, int firstEnd, int firstDay, int secondStart, int secondEnd, int secondDay)
        {
            var firstSlot = GetTimeSlot(firstStart, firstEnd, firstDay).Data;
            var secondSlot = GetTimeSlot(secondStart, secondEnd, secondDay).Data;
            var overlapResult = firstSlot.OverlapsWith(secondSlot);

            Assert.True(overlapResult);
        }

        [Theory]
        [InlineData(12, 15, 1, 13, 14, 1)]
        [InlineData(13, 14, 1, 12, 15, 1)]
        public void OverlapCheck_SecondSlotDuringFirstSlot_Overlap(int firstStart, int firstEnd, int firstDay, int secondStart, int secondEnd, int secondDay)
        {
            var firstSlot = GetTimeSlot(firstStart, firstEnd, firstDay).Data;
            var secondSlot = GetTimeSlot(secondStart, secondEnd, secondDay).Data;

            var overlapResult = firstSlot.OverlapsWith(secondSlot);

            Assert.True(overlapResult);
        }

        [Theory]
        [InlineData(12, 15, 1, 10, 17, 1)]
        [InlineData(10, 17, 1, 12, 15, 1)]
        public void OverlapCheck_FirstSlotDuringSecondSlot_Overlap(int firstStart, int firstEnd, int firstDay, int secondStart, int secondEnd, int secondDay)
        {
            var firstSlot = GetTimeSlot(firstStart, firstEnd, firstDay).Data;
            var secondSlot = GetTimeSlot(secondStart, secondEnd, secondDay).Data;

            var overlapResult = firstSlot.OverlapsWith(secondSlot);

            Assert.True(overlapResult);
        }

        [Theory]
        [InlineData(12, 15, 1, 14, 16, 1)]
        [InlineData(14, 16, 1, 12, 15, 1)]
        public void OverlapCheck_UTCOffset_Overlap(int firstStart, int firstEnd, int firstDay, int secondStart, int secondEnd, int secondDay)
        {
            var firstSlot = GetTimeSlot(firstStart, firstEnd, firstDay, TimeSpan.FromHours(1)).Data;
            var secondSlot = GetTimeSlot(secondStart, secondEnd, secondDay, TimeSpan.FromHours(1)).Data;

            var overlapResult = secondSlot.OverlapsWith(firstSlot);

            Assert.True(overlapResult);
        }

        [Theory]
        [InlineData(12, 15, 1, 14, 16, 1)]
        [InlineData(14, 16, 1, 12, 15, 1)]
        public void OverlapCheck_NegativeUTCOffset_Overlap(int firstStart, int firstEnd, int firstDay, int secondStart, int secondEnd, int secondDay)
        {
            var firstSlot = GetTimeSlot(firstStart, firstEnd, firstDay, TimeSpan.FromHours(-5)).Data;
            var secondSlot = GetTimeSlot(secondStart, secondEnd, secondDay, TimeSpan.FromHours(-5)).Data;

            var overlapResult = secondSlot.OverlapsWith(firstSlot);

            Assert.True(overlapResult);
        }
    }
}
