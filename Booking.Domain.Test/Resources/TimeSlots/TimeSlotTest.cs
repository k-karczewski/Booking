using Booking.Domain.Common.Errors;
using Booking.Domain.Resources.TimeSlots;
using Booking.Domain.Results;

namespace Booking.Domain.Test.Resources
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

        private (DateTimeOffset StartTime, DateTimeOffset EndTime) GetStartEndTimesWithDifferentOffsets(int startHour, int endHour, int day = 1, TimeSpan? startOffset = null, TimeSpan? endOffset = null)
        {
            if (startOffset is null)
                startOffset = TimeSpan.Zero;

            if (endOffset is null)
                endOffset = TimeSpan.Zero;

            var start = new DateTimeOffset(2000, 1, day, startHour, 0, 0, startOffset.Value);
            var end = new DateTimeOffset(2000, 1, day, endHour, 0, 0, endOffset.Value);

            return (start, end);
        }

        private DomainResult<TimeSlot> GetTimeSlot(int startHour, int endHour, int day = 1, TimeSpan? offset = null)
        {
            var (slotStart, slotEnd) = GetStartEndTimes(startHour, endHour, day, offset);
            return TimeSlot.Create(slotStart, slotEnd);
        }

        private DomainResult<TimeSlot> GetTimeSlotWithDifferentOffsets(int startHour, int endHour, int day = 1, TimeSpan? startOffset = null, TimeSpan? endOffset = null)
        {
            var (slotStart, slotEnd) = GetStartEndTimesWithDifferentOffsets(startHour, endHour, day, startOffset, endOffset);
            return TimeSlot.Create(slotStart, slotEnd);
        }

        [Fact]
        public void TimeSlotCreation_StartTimeBeforeEndTime_SuccessResult()
        {
            var (slotStart, slotEnd) = GetStartEndTimes(12, 15);
            var slot = TimeSlot.Create(slotStart, slotEnd);

            Assert.True(slot.Success);
            Assert.Empty(slot.Errors);
            Assert.NotNull(slot.Data);
        }

        [Fact]
        public void TimeSlotCreation_StartTimeEqualsEndTime_FailedResult()
        {
            var (slotStart, slotEnd) = GetStartEndTimes(12, 12);

            var slot = TimeSlot.Create(slotStart, slotEnd);

            Assert.False(slot.Success);
            Assert.Throws<InvalidOperationException>(() => slot.Data);
            Assert.Single(slot.Errors);
            Assert.Equal(DomainErrors.TimeSlot.StartDateAfterEndDate, slot.Errors[0]);
        }

        [Fact]
        public void TimeSlotCreation_StartTimeAfterEndTime_FailedResult()
        {
            var (slotStart, slotEnd) = GetStartEndTimes(15, 12);

            var slot = TimeSlot.Create(slotStart, slotEnd);

            Assert.False(slot.Success);
            Assert.Throws<InvalidOperationException>(() => slot.Data);
            Assert.Single(slot.Errors);
            Assert.Equal(DomainErrors.TimeSlot.StartDateAfterEndDate, slot.Errors[0]);
        }

        [Fact]
        public void OverlapCheck_SameTimeDifferentDay_NoOverlap()
        {
            var (firstSlotStart, firstSlotEnd) = GetStartEndTimes(12, 15);
            var (secondSlotStart, secondSlotEnd) = GetStartEndTimes(12, 15, 2);

            var firstSlot = TimeSlot.Create(firstSlotStart, firstSlotEnd).Data;
            var secondSlot = TimeSlot.Create(secondSlotStart, secondSlotEnd).Data;
            var overlapResult = secondSlot.OverlapsWith(firstSlot, TimeSpan.Zero);

            Assert.False(overlapResult);
        }

        [Theory]
        [InlineData(12, 15, 1, 15, 17, 1)]
        [InlineData(15, 17, 1, 12, 15, 1)]
        public void OverlapCheck_SecondStartsWhenFirstEnds_NoOverlap(int firstStart, int firstEnd, int firstDay, int secondStart, int secondEnd, int secondDay)
        {
            var firstSlot = GetTimeSlot(firstStart, firstEnd, firstDay).Data;
            var secondSlot = GetTimeSlot(secondStart, secondEnd, secondDay).Data;
            var overlapResult = firstSlot.OverlapsWith(secondSlot, TimeSpan.Zero);

            Assert.False(overlapResult);
        }

        [Theory]
        [InlineData(12, 15, 1, 9, 12, 1)]
        [InlineData(9, 12, 1, 12, 15, 1)]
        public void OverlapCheck_SecondEndsWhenFirstStarts_NoOverlap(int firstStart, int firstEnd, int firstDay, int secondStart, int secondEnd, int secondDay)
        {
            var firstSlot = GetTimeSlot(firstStart, firstEnd, firstDay).Data;
            var secondSlot = GetTimeSlot(secondStart, secondEnd, secondDay).Data;
            var overlapResult = firstSlot.OverlapsWith(secondSlot, TimeSpan.Zero);

            Assert.False(overlapResult);
        }

        [Theory]
        [InlineData(12, 15, 1, 12, 15, 1)]
        public void OverlapCheck_TheSameTimeSlots_Overlap(int firstStart, int firstEnd, int firstDay, int secondStart, int secondEnd, int secondDay)
        {
            var firstSlot = GetTimeSlot(firstStart, firstEnd, firstDay).Data;
            var secondSlot = GetTimeSlot(secondStart, secondEnd, secondDay).Data;
            var overlapResult = firstSlot.OverlapsWith(secondSlot, TimeSpan.Zero);

            Assert.True(overlapResult);
        }

        [Theory]
        [InlineData(12, 15, 1, 14, 17, 1)]
        [InlineData(14, 17, 1, 12, 15, 1)]
        public void OverlapCheck_StartTimeOverlapsFirstSlot_EndTimeAfterFirstSlot_Overlap(int firstStart, int firstEnd, int firstDay, int secondStart, int secondEnd, int secondDay)
        {
            var firstSlot = GetTimeSlot(firstStart, firstEnd, firstDay).Data;
            var secondSlot = GetTimeSlot(secondStart, secondEnd, secondDay).Data;
            var overlapResult = firstSlot.OverlapsWith(secondSlot, TimeSpan.Zero);

            Assert.True(overlapResult);
        }

        [Theory]
        [InlineData(12, 15, 1, 13, 14, 1)]
        [InlineData(13, 14, 1, 12, 15, 1)]
        public void OverlapCheck_SecondSlotDuringFirstSlot_Overlap(int firstStart, int firstEnd, int firstDay, int secondStart, int secondEnd, int secondDay)
        {
            var firstSlot = GetTimeSlot(firstStart, firstEnd, firstDay).Data;
            var secondSlot = GetTimeSlot(secondStart, secondEnd, secondDay).Data;

            var overlapResult = firstSlot.OverlapsWith(secondSlot, TimeSpan.Zero);

            Assert.True(overlapResult);
        }

        [Theory]
        [InlineData(12, 15, 1, 10, 17, 1)]
        [InlineData(10, 17, 1, 12, 15, 1)]
        public void OverlapCheck_FirstSlotDuringSecondSlot_Overlap(int firstStart, int firstEnd, int firstDay, int secondStart, int secondEnd, int secondDay)
        {
            var firstSlot = GetTimeSlot(firstStart, firstEnd, firstDay).Data;
            var secondSlot = GetTimeSlot(secondStart, secondEnd, secondDay).Data;

            var overlapResult = firstSlot.OverlapsWith(secondSlot, TimeSpan.Zero);

            Assert.True(overlapResult);
        }

        [Theory]
        [InlineData(12, 15, 1, 14, 16, 1)]
        [InlineData(14, 16, 1, 12, 15, 1)]
        public void OverlapCheck_UTCOffset_Overlap(int firstStart, int firstEnd, int firstDay, int secondStart, int secondEnd, int secondDay)
        {
            var firstSlot = GetTimeSlot(firstStart, firstEnd, firstDay, TimeSpan.FromHours(1)).Data;
            var secondSlot = GetTimeSlot(secondStart, secondEnd, secondDay, TimeSpan.FromHours(1)).Data;

            var overlapResult = secondSlot.OverlapsWith(firstSlot, TimeSpan.Zero);

            Assert.True(overlapResult);
        }

        [Theory]
        [InlineData(12, 15, 1, 14, 16, 1)]
        [InlineData(14, 16, 1, 12, 15, 1)]
        public void OverlapCheck_NegativeUTCOffset_Overlap(int firstStart, int firstEnd, int firstDay, int secondStart, int secondEnd, int secondDay)
        {
            var firstSlot = GetTimeSlot(firstStart, firstEnd, firstDay, TimeSpan.FromHours(-5)).Data;
            var secondSlot = GetTimeSlot(secondStart, secondEnd, secondDay, TimeSpan.FromHours(-5)).Data;

            var overlapResult = secondSlot.OverlapsWith(firstSlot, TimeSpan.Zero);

            Assert.True(overlapResult);
        }

        [Fact]
        public void UTC_Normalization_PositiveOffsetTest()
        {
            var slot = GetTimeSlot(10, 12, 1, TimeSpan.FromHours(2));

            Assert.Equal(TimeSpan.Zero, slot.Data.Start.Offset);
            Assert.Equal(TimeSpan.Zero, slot.Data.End.Offset);
            Assert.Equal(new DateTimeOffset(2000, 1, 1, 8, 0, 0, TimeSpan.Zero), slot.Data.Start);
            Assert.Equal(new DateTimeOffset(2000, 1, 1, 10, 0, 0, TimeSpan.Zero), slot.Data.End);
        }

        [Fact]
        public void UTC_Normalization_NegativeOffsetTest()
        {
            var slot = GetTimeSlot(10, 12, 1, TimeSpan.FromHours(-5));

            Assert.Equal(TimeSpan.Zero, slot.Data.Start.Offset);
            Assert.Equal(TimeSpan.Zero, slot.Data.End.Offset);
            Assert.Equal(new DateTimeOffset(2000, 1, 1, 15, 0, 0, TimeSpan.Zero), slot.Data.Start);
            Assert.Equal(new DateTimeOffset(2000, 1, 1, 17, 0, 0, TimeSpan.Zero), slot.Data.End);
        }

        [Fact]
        public void UTC_Normalization_PartTimeOffsetTest()
        {
            var slot = GetTimeSlot(10, 11, 1, TimeSpan.FromHours(5, 30));

            Assert.Equal(TimeSpan.Zero, slot.Data.Start.Offset);
            Assert.Equal(TimeSpan.Zero, slot.Data.End.Offset);
            Assert.Equal(new DateTimeOffset(2000, 1, 1, 4, 30, 0, TimeSpan.Zero), slot.Data.Start);
            Assert.Equal(new DateTimeOffset(2000, 1, 1, 5, 30, 0, TimeSpan.Zero), slot.Data.End);
        }

        [Fact]
        public void UTC_Normalization_CrossingTheDayThresholdOffsetTest()
        {
            var slot = GetTimeSlot(1, 3, 1, TimeSpan.FromHours(2));

            Assert.Equal(TimeSpan.Zero, slot.Data.Start.Offset);
            Assert.Equal(TimeSpan.Zero, slot.Data.End.Offset);
            Assert.Equal(new DateTimeOffset(1999, 12, 31, 23, 0, 0, TimeSpan.Zero), slot.Data.Start);
            Assert.Equal(new DateTimeOffset(2000, 1, 1, 1, 0, 0, TimeSpan.Zero), slot.Data.End);
        }

        [Fact]
        public void UTC_Normalization_DifferentOffsets_CorrectRangeTest()
        {
            var slot = GetTimeSlotWithDifferentOffsets(10, 9, 1, TimeSpan.FromHours(2), TimeSpan.Zero);

            Assert.Equal(TimeSpan.Zero, slot.Data.Start.Offset);
            Assert.Equal(TimeSpan.Zero, slot.Data.End.Offset);
            Assert.Equal(new DateTimeOffset(2000, 1, 1, 8, 0, 0, TimeSpan.Zero), slot.Data.Start);
            Assert.Equal(new DateTimeOffset(2000, 1, 1, 9, 0, 0, TimeSpan.Zero), slot.Data.End);
        }

        [Fact]
        public void UTC_Normalization_DifferentOffsets_StartAfterEndTest()
        {
            var result = GetTimeSlotWithDifferentOffsets(9, 10, 1, TimeSpan.Zero, TimeSpan.FromHours(2));
            Assert.False(result.Success);
            Assert.Equal("TimeSlot.StartDateAfterEndDate", result.Errors[0].Code);
        }

        [Fact]
        public void UTC_Normalization_DifferentOffsets_StartEqualsEndTest()
        {
            var result = GetTimeSlotWithDifferentOffsets(10, 8, 1, TimeSpan.FromHours(2), TimeSpan.Zero);
            Assert.False(result.Success);
            Assert.Equal("TimeSlot.StartDateAfterEndDate", result.Errors[0].Code);
        }

        [Fact]
        public void UTC_NoNormalization_SameOffsets_StartAfterEndTest()
        {
            var result = GetTimeSlotWithDifferentOffsets(12, 10, 1, TimeSpan.Zero, TimeSpan.Zero);
            Assert.False(result.Success);
            Assert.Equal("TimeSlot.StartDateAfterEndDate", result.Errors[0].Code);
        }

        [Fact]
        public void UTC_Normalization_SlotComparison_DifferentSlotOffsets_SameMomentTest()
        {
            var slot1 = GetTimeSlotWithDifferentOffsets(10, 12, 1, TimeSpan.FromHours(2), TimeSpan.FromHours(2)).Data;
            var slot2 = GetTimeSlotWithDifferentOffsets(8, 10, 1, TimeSpan.Zero, TimeSpan.Zero).Data;

            Assert.Equal(TimeSpan.Zero, slot1.Start.Offset);
            Assert.Equal(TimeSpan.Zero, slot1.End.Offset);

            Assert.Equal(TimeSpan.Zero, slot2.Start.Offset);
            Assert.Equal(TimeSpan.Zero, slot2.End.Offset);

            Assert.Equal(slot1, slot2);
        }

        [Fact]
        public void UTC_Normalization_OverlapsWith_DifferentSlotOffsetsTest()
        {
            var slot1 = GetTimeSlotWithDifferentOffsets(10, 12, 1, TimeSpan.FromHours(2), TimeSpan.FromHours(2)).Data;
            var slot2 = GetTimeSlotWithDifferentOffsets(9, 11, 1, TimeSpan.Zero, TimeSpan.Zero).Data;

            var overlaps = slot1.OverlapsWith(slot2, TimeSpan.Zero);

            Assert.True(overlaps);
        }

        [Theory]
        [InlineData(10, 12, 2, 9, 11, 0, 0)]
        [InlineData(10, 12, 2, 10, 12, 0, 1)]
        public void UTC_Normalization_OverlapsWith_PositiveBreak_DifferentSlotOffsetsTest(int firstStartH, int firstEndH, int firstHoursOffset, int secondStartH, int secondEndH, int secondHoursOffset, int breakInHours)
        {
            var slot1 = GetTimeSlotWithDifferentOffsets(firstStartH, firstEndH, 1, TimeSpan.FromHours(firstHoursOffset), TimeSpan.FromHours(firstHoursOffset)).Data;
            var slot2 = GetTimeSlotWithDifferentOffsets(secondStartH, secondEndH, 1, TimeSpan.FromHours(secondHoursOffset), TimeSpan.FromHours(secondHoursOffset)).Data;

            var overlaps = slot1.OverlapsWith(slot2, TimeSpan.FromHours(breakInHours));

            Assert.True(overlaps);
        }

        [Fact]
        public void UTC_Normalization_OverlapsWith_PositiveBreak_NoOverlap_DifferentSlotOffsetsTest()
        {
            var slot1 = GetTimeSlotWithDifferentOffsets(10, 12, 1, TimeSpan.FromHours(2), TimeSpan.FromHours(2)).Data;
            var slot2 = GetTimeSlotWithDifferentOffsets(11, 13, 1, TimeSpan.FromHours(0), TimeSpan.FromHours(0)).Data;

            var overlaps = slot1.OverlapsWith(slot2, TimeSpan.FromMinutes(15));

            Assert.False(overlaps);
        }
    }
}
