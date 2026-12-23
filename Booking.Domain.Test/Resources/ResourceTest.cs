using Booking.Domain.Resources;
using Booking.Domain.Resources.Reservations;
using Booking.Domain.Resources.TimeSlots;

namespace Booking.Domain.Test.Resources
{
    public class ResourceTest
    {
        [Fact]
        public void Reserve_MinimumTimeFromNow_CorrectReservation()
        {
            var r = Resource.Create(new ResourceId(Guid.NewGuid()), "test", TimeSpan.FromMinutes(5), TimeSpan.FromMinutes(5)).Data;

            var start = new DateTimeOffset(2000, 1, 1, 12, 5, 0, TimeSpan.Zero);
            var end = new DateTimeOffset(2000, 1, 1, 13, 0, 0, TimeSpan.Zero);

            var slot = TimeSlot.Create(start, end).Data;

            var result = r.Reserve(new ReservationId(Guid.NewGuid()), slot, Guid.NewGuid(), new DateTimeOffset(2000, 1, 1, 12, 0, 0, TimeSpan.Zero));

            Assert.True(result.Success);
        }

        [Fact]
        public void Reserve_MinimumTimeFromNow_FailedReservation()
        {
            var r = Resource.Create(new ResourceId(Guid.NewGuid()), "test", TimeSpan.FromMinutes(5), TimeSpan.FromMinutes(5)).Data;

            var start = new DateTimeOffset(2000, 1, 1, 12, 0, 0, TimeSpan.Zero);
            var end = new DateTimeOffset(2000, 1, 1, 13, 0, 0, TimeSpan.Zero);

            var slot = TimeSlot.Create(start, end).Data;

            var result = r.Reserve(new ReservationId(Guid.NewGuid()), slot, Guid.NewGuid(), new DateTimeOffset(2000, 1, 1, 12, 0, 0, TimeSpan.Zero));

            Assert.False(result.Success);
            Assert.Equal("Resource.TimeStartTooCloseToNow", result.Errors[0].Code);
        }

        [Fact]
        public void Reserve_MinimumTimeBetweenReservations_CorrectReservation()
        {
            var r = Resource.Create(new ResourceId(Guid.NewGuid()), "test", TimeSpan.FromMinutes(5), TimeSpan.FromMinutes(60)).Data;

            var start = new DateTimeOffset(2000, 1, 1, 9, 0, 0, TimeSpan.Zero);
            var end = new DateTimeOffset(2000, 1, 1, 10, 0, 0, TimeSpan.Zero);
            var slot = TimeSlot.Create(start, end).Data;
            var result = r.Reserve(new ReservationId(Guid.NewGuid()), slot, Guid.NewGuid(), new DateTimeOffset(2000, 1, 1, 8, 0, 0, TimeSpan.Zero));

            Assert.True(result.Success);

            start = new DateTimeOffset(2000, 1, 1, 11, 0, 0, TimeSpan.Zero);
            end = new DateTimeOffset(2000, 1, 1, 12, 0, 0, TimeSpan.Zero);
            slot = TimeSlot.Create(start, end).Data;

            result = r.Reserve(new ReservationId(Guid.NewGuid()), slot, Guid.NewGuid(), new DateTimeOffset(2000, 1, 1, 10, 5, 0, TimeSpan.Zero));

            Assert.True(result.Success);
        }

        [Fact]
        public void Reserve_MinimumTimeBetweenReservations_PendingReservation_OverlapsWithReservation_FailedReservation()
        {
            var r = Resource.Create(new ResourceId(Guid.NewGuid()), "test", TimeSpan.FromMinutes(5), TimeSpan.FromMinutes(60)).Data;

            var start = new DateTimeOffset(2000, 1, 1, 9, 0, 0, TimeSpan.Zero);
            var end = new DateTimeOffset(2000, 1, 1, 10, 0, 0, TimeSpan.Zero);
            var slot = TimeSlot.Create(start, end).Data;
            var result = r.Reserve(new ReservationId(Guid.NewGuid()), slot, Guid.NewGuid(), new DateTimeOffset(2000, 1, 1, 8, 0, 0, TimeSpan.Zero));

            Assert.True(result.Success);

            start = new DateTimeOffset(2000, 1, 1, 9, 30, 0, TimeSpan.Zero);
            end = new DateTimeOffset(2000, 1, 1, 11, 0, 0, TimeSpan.Zero);
            slot = TimeSlot.Create(start, end).Data;

            result = r.Reserve(new ReservationId(Guid.NewGuid()), slot, Guid.NewGuid(), new DateTimeOffset(2000, 1, 1, 9, 0, 0, TimeSpan.Zero));

            Assert.False(result.Success);
            Assert.Equal("Resource.TimeSlotOverlapsWithExistingReservation", result.Errors[0].Code);
        }

        [Fact]
        public void Reserve_MinimumTimeBetweenReservations_ConfirmedReservation_OverlapsWithReservation_FailedReservation()
        {
            var r = Resource.Create(new ResourceId(Guid.NewGuid()), "test", TimeSpan.FromMinutes(5), TimeSpan.FromMinutes(60)).Data;

            var start = new DateTimeOffset(2000, 1, 1, 9, 0, 0, TimeSpan.Zero);
            var end = new DateTimeOffset(2000, 1, 1, 10, 0, 0, TimeSpan.Zero);
            var slot = TimeSlot.Create(start, end).Data;
            var reservationId = new ReservationId(Guid.NewGuid());
            var result = r.Reserve(reservationId, slot, Guid.NewGuid(), new DateTimeOffset(2000, 1, 1, 8, 0, 0, TimeSpan.Zero));

            Assert.True(result.Success);

            var confirmResult = r.ConfirmReservation(reservationId, new DateTimeOffset(2000, 1, 1, 8, 5, 0, TimeSpan.Zero));
            Assert.True(confirmResult.Success);

            start = new DateTimeOffset(2000, 1, 1, 9, 30, 0, TimeSpan.Zero);
            end = new DateTimeOffset(2000, 1, 1, 11, 0, 0, TimeSpan.Zero);
            slot = TimeSlot.Create(start, end).Data;

            result = r.Reserve(new ReservationId(Guid.NewGuid()), slot, Guid.NewGuid(), new DateTimeOffset(2000, 1, 1, 9, 0, 0, TimeSpan.Zero));

            Assert.False(result.Success);
            Assert.Equal("Resource.TimeSlotOverlapsWithExistingReservation", result.Errors[0].Code);
        }

        [Fact]
        public void Reserve_MinimumTimeBetweenReservations_CompletedReservation_OverlapsWithTimeBetweenReservations_FailedReservation()
        {
            var r = Resource.Create(new ResourceId(Guid.NewGuid()), "test", TimeSpan.FromMinutes(5), TimeSpan.FromMinutes(60)).Data;

            var start = new DateTimeOffset(2000, 1, 1, 9, 0, 0, TimeSpan.Zero);
            var end = new DateTimeOffset(2000, 1, 1, 10, 0, 0, TimeSpan.Zero);
            var slot = TimeSlot.Create(start, end).Data;
            var reservationId = new ReservationId(Guid.NewGuid());
            var result = r.Reserve(reservationId, slot, Guid.NewGuid(), new DateTimeOffset(2000, 1, 1, 8, 0, 0, TimeSpan.Zero));

            Assert.True(result.Success);

            var confirmResult = r.ConfirmReservation(reservationId, new DateTimeOffset(2000, 1, 1, 8, 5, 0, TimeSpan.Zero));
            Assert.True(confirmResult.Success);

            var completeResult = r.CompleteReservation(reservationId, new DateTimeOffset(2000, 1, 1, 10, 5, 0, TimeSpan.Zero));
            Assert.True(completeResult.Success);

            start = new DateTimeOffset(2000, 1, 1, 10, 30, 0, TimeSpan.Zero);
            end = new DateTimeOffset(2000, 1, 1, 11, 0, 0, TimeSpan.Zero);
            slot = TimeSlot.Create(start, end).Data;

            result = r.Reserve(new ReservationId(Guid.NewGuid()), slot, Guid.NewGuid(), new DateTimeOffset(2000, 1, 1, 10, 10, 0, TimeSpan.Zero));

            Assert.False(result.Success);
            Assert.Equal("Resource.TimeSlotOverlapsWithMinimumTimeBetweenReservations", result.Errors[0].Code);
        }

        [Fact]
        public void Reserve_MinimumTimeBetweenReservations_OverlapsWithTimeBetweenReservations_FailedReservation()
        {
            var r = Resource.Create(new ResourceId(Guid.NewGuid()), "test", TimeSpan.FromMinutes(5), TimeSpan.FromMinutes(60)).Data;

            var start = new DateTimeOffset(2000, 1, 1, 9, 0, 0, TimeSpan.Zero);
            var end = new DateTimeOffset(2000, 1, 1, 10, 0, 0, TimeSpan.Zero);
            var slot = TimeSlot.Create(start, end).Data;
            var result = r.Reserve(new ReservationId(Guid.NewGuid()), slot, Guid.NewGuid(), new DateTimeOffset(2000, 1, 1, 8, 0, 0, TimeSpan.Zero));

            Assert.True(result.Success);

            start = new DateTimeOffset(2000, 1, 1, 10, 59, 0, TimeSpan.Zero);
            end = new DateTimeOffset(2000, 1, 1, 12, 0, 0, TimeSpan.Zero);
            slot = TimeSlot.Create(start, end).Data;

            result = r.Reserve(new ReservationId(Guid.NewGuid()), slot, Guid.NewGuid(), new DateTimeOffset(2000, 1, 1, 10, 5, 0, TimeSpan.Zero));

            Assert.False(result.Success);
            Assert.Equal("Resource.TimeSlotOverlapsWithMinimumTimeBetweenReservations", result.Errors[0].Code);
        }

        [Fact]
        public void Reserve_MinimumTimeBetweenReservations_ReservationStartEqualsTimeAfterBreak_CorrectReservation()
        {
            var r = Resource.Create(new ResourceId(Guid.NewGuid()), "test", TimeSpan.FromMinutes(5), TimeSpan.FromMinutes(60)).Data;

            var start = new DateTimeOffset(2000, 1, 1, 9, 0, 0, TimeSpan.Zero);
            var end = new DateTimeOffset(2000, 1, 1, 10, 0, 0, TimeSpan.Zero);
            var slot = TimeSlot.Create(start, end).Data;
            var result = r.Reserve(new ReservationId(Guid.NewGuid()), slot, Guid.NewGuid(), new DateTimeOffset(2000, 1, 1, 8, 0, 0, TimeSpan.Zero));

            Assert.True(result.Success);

            start = new DateTimeOffset(2000, 1, 1, 11, 0, 0, TimeSpan.Zero);
            end = new DateTimeOffset(2000, 1, 1, 12, 0, 0, TimeSpan.Zero);
            slot = TimeSlot.Create(start, end).Data;

            result = r.Reserve(new ReservationId(Guid.NewGuid()), slot, Guid.NewGuid(), new DateTimeOffset(2000, 1, 1, 10, 5, 0, TimeSpan.Zero));

            Assert.True(result.Success);
        }

        [Fact]
        public void ConfirmReservation_NowTimeTest_CorrectReservation()
        {
            var r = Resource.Create(new ResourceId(Guid.NewGuid()), "test", TimeSpan.FromMinutes(5), TimeSpan.FromMinutes(5)).Data;

            var start = new DateTimeOffset(2000, 1, 1, 10, 0, 0, TimeSpan.Zero);
            var end = new DateTimeOffset(2000, 1, 1, 11, 0, 0, TimeSpan.Zero);
            var slot = TimeSlot.Create(start, end).Data;

            var reservationId = new ReservationId(Guid.NewGuid());
            var result = r.Reserve(reservationId, slot, Guid.NewGuid(), new DateTimeOffset(2000, 1, 1, 8, 0, 0, TimeSpan.Zero));

            Assert.True(result.Success);

            var confirmResult = r.ConfirmReservation(reservationId, new DateTimeOffset(2000, 1, 1, 9, 59, 0, TimeSpan.Zero));
            Assert.True(confirmResult.Success);
        }

        [Theory]
        [InlineData(10, 0)]
        [InlineData(10, 1)]
        public void ConfirmReservation_NowTimeTest_FailedReservation(int nowH, int nowM)
        {
            var r = Resource.Create(new ResourceId(Guid.NewGuid()), "test", TimeSpan.FromMinutes(5), TimeSpan.FromMinutes(5)).Data;

            var start = new DateTimeOffset(2000, 1, 1, 10, 0, 0, TimeSpan.Zero);
            var end = new DateTimeOffset(2000, 1, 1, 11, 0, 0, TimeSpan.Zero);
            var slot = TimeSlot.Create(start, end).Data;

            var reservationId = new ReservationId(Guid.NewGuid());
            var result = r.Reserve(reservationId, slot, Guid.NewGuid(), new DateTimeOffset(2000, 1, 1, 8, 0, 0, TimeSpan.Zero));

            Assert.True(result.Success);

            var confirmResult = r.ConfirmReservation(reservationId, new DateTimeOffset(2000, 1, 1, nowH, nowM, 0, TimeSpan.Zero));

            Assert.False(confirmResult.Success);
            Assert.Equal("Reservation.StartTimeAlreadyPassed", confirmResult.Errors[0].Code);
        }

        [Fact]
        public void Reserve_DefaultReservationIdTest()
        {
            var r = Resource.Create(new ResourceId(Guid.NewGuid()), "test", TimeSpan.FromMinutes(5), TimeSpan.FromMinutes(5)).Data;

            var start = new DateTimeOffset(2000, 1, 1, 10, 0, 0, TimeSpan.Zero);
            var end = new DateTimeOffset(2000, 1, 1, 11, 0, 0, TimeSpan.Zero);
            var slot = TimeSlot.Create(start, end).Data;

            var reservationId = default(ReservationId);
            Assert.Throws<ArgumentException>(() => r.Reserve(reservationId, slot, Guid.NewGuid(), new DateTimeOffset(2000, 1, 1, 8, 0, 0, TimeSpan.Zero)));
        }

        [Fact]
        public void Reserve_ReservationStartInPastTest()
        {
            var r = Resource.Create(new ResourceId(Guid.NewGuid()), "test", TimeSpan.FromMinutes(5), TimeSpan.FromMinutes(5)).Data;

            var start = new DateTimeOffset(2000, 1, 1, 10, 0, 0, TimeSpan.Zero);
            var end = new DateTimeOffset(2000, 1, 1, 11, 0, 0, TimeSpan.Zero);
            var slot = TimeSlot.Create(start, end).Data;

            var reservationId = new ReservationId(Guid.NewGuid());
            var reservationResult = r.Reserve(reservationId, slot, Guid.NewGuid(), new DateTimeOffset(2000, 1, 1, 12, 0, 0, TimeSpan.Zero));

            Assert.False(reservationResult.Success);
            Assert.Equal("Resource.TimeSlotStartsInThePast", reservationResult.Errors[0].Code);
        }

        [Fact]
        public void Reserve_CancelAndReserveTheSameSlotTest()
        {
            var r = Resource.Create(new ResourceId(Guid.NewGuid()), "test", TimeSpan.FromMinutes(5), TimeSpan.FromMinutes(5)).Data;

            var start = new DateTimeOffset(2000, 1, 1, 10, 0, 0, TimeSpan.Zero);
            var end = new DateTimeOffset(2000, 1, 1, 11, 0, 0, TimeSpan.Zero);
            var slot = TimeSlot.Create(start, end).Data;

            var reservationId = new ReservationId(Guid.NewGuid());
            var reservationResult = r.Reserve(reservationId, slot, Guid.NewGuid(), new DateTimeOffset(2000, 1, 1, 8, 0, 0, TimeSpan.Zero));

            Assert.True(reservationResult.Success);

            var cancelResult = r.CancelReservation(reservationId, new DateTimeOffset(2000, 1, 1, 8, 30, 0, TimeSpan.Zero));
            Assert.True(cancelResult.Success);

            reservationId = new ReservationId(Guid.NewGuid());
            reservationResult = r.Reserve(reservationId, slot, Guid.NewGuid(), new DateTimeOffset(2000, 1, 1, 8, 0, 0, TimeSpan.Zero));

            Assert.True(reservationResult.Success);
        }

        [Fact]
        public void CancelReservation_NotFoundTest()
        {
            var r = Resource.Create(new ResourceId(Guid.NewGuid()), "test", TimeSpan.FromMinutes(5), TimeSpan.FromMinutes(5)).Data;

            var start = new DateTimeOffset(2000, 1, 1, 10, 0, 0, TimeSpan.Zero);
            var end = new DateTimeOffset(2000, 1, 1, 11, 0, 0, TimeSpan.Zero);
            var slot = TimeSlot.Create(start, end).Data;

            var reservationId = new ReservationId(Guid.NewGuid());
            var reservationResult = r.Reserve(reservationId, slot, Guid.NewGuid(), new DateTimeOffset(2000, 1, 1, 8, 0, 0, TimeSpan.Zero));

            Assert.True(reservationResult.Success);

            var cancelResult = r.CancelReservation(new ReservationId(Guid.NewGuid()), new DateTimeOffset(2000, 1, 1, 8, 30, 0, TimeSpan.Zero));
            Assert.False(cancelResult.Success);
            Assert.Equal("Resource.ReservationNotFound", cancelResult.Errors[0].Code);
        }

        [Fact]
        public void ConfirmReservation_NotFoundTest()
        {
            var r = Resource.Create(new ResourceId(Guid.NewGuid()), "test", TimeSpan.FromMinutes(5), TimeSpan.FromMinutes(5)).Data;

            var start = new DateTimeOffset(2000, 1, 1, 10, 0, 0, TimeSpan.Zero);
            var end = new DateTimeOffset(2000, 1, 1, 11, 0, 0, TimeSpan.Zero);
            var slot = TimeSlot.Create(start, end).Data;

            var reservationId = new ReservationId(Guid.NewGuid());
            var reservationResult = r.Reserve(reservationId, slot, Guid.NewGuid(), new DateTimeOffset(2000, 1, 1, 8, 0, 0, TimeSpan.Zero));

            Assert.True(reservationResult.Success);

            var confirmResult = r.ConfirmReservation(new ReservationId(Guid.NewGuid()), new DateTimeOffset(2000, 1, 1, 8, 30, 0, TimeSpan.Zero));
            Assert.False(confirmResult.Success);
            Assert.Equal("Resource.ReservationNotFound", confirmResult.Errors[0].Code);
        }

        [Fact]
        public void Reserve_SlotAlreadyBlockedByPendingReservationTest()
        {
            var r = Resource.Create(new ResourceId(Guid.NewGuid()), "test", TimeSpan.FromMinutes(5), TimeSpan.FromMinutes(5)).Data;

            var start = new DateTimeOffset(2000, 1, 1, 10, 0, 0, TimeSpan.Zero);
            var end = new DateTimeOffset(2000, 1, 1, 11, 0, 0, TimeSpan.Zero);
            var slot = TimeSlot.Create(start, end).Data;

            var reservationId = new ReservationId(Guid.NewGuid());
            var reservationResult = r.Reserve(reservationId, slot, Guid.NewGuid(), new DateTimeOffset(2000, 1, 1, 8, 0, 0, TimeSpan.Zero));

            Assert.True(reservationResult.Success);

            reservationId = new ReservationId(Guid.NewGuid());
            reservationResult = r.Reserve(reservationId, slot, Guid.NewGuid(), new DateTimeOffset(2000, 1, 1, 8, 10, 0, TimeSpan.Zero));

            Assert.False(reservationResult.Success);
            Assert.Equal("Resource.TimeSlotOverlapsWithExistingReservation", reservationResult.Errors[0].Code);
        }

        [Fact]
        public void Reserve_SlotAlreadyBlockedByConfirmedReservationTest()
        {
            var r = Resource.Create(new ResourceId(Guid.NewGuid()), "test", TimeSpan.FromMinutes(5), TimeSpan.FromMinutes(5)).Data;

            var start = new DateTimeOffset(2000, 1, 1, 10, 0, 0, TimeSpan.Zero);
            var end = new DateTimeOffset(2000, 1, 1, 11, 0, 0, TimeSpan.Zero);
            var slot = TimeSlot.Create(start, end).Data;

            var reservationId = new ReservationId(Guid.NewGuid());
            var reservationResult = r.Reserve(reservationId, slot, Guid.NewGuid(), new DateTimeOffset(2000, 1, 1, 8, 0, 0, TimeSpan.Zero));

            Assert.True(reservationResult.Success);

            var confirmResult = r.ConfirmReservation(reservationId, new DateTimeOffset(2000, 1, 1, 8, 30, 0, TimeSpan.Zero));
            Assert.True(confirmResult.Success);

            reservationId = new ReservationId(Guid.NewGuid());
            reservationResult = r.Reserve(reservationId, slot, Guid.NewGuid(), new DateTimeOffset(2000, 1, 1, 8, 10, 0, TimeSpan.Zero));

            Assert.False(reservationResult.Success);
            Assert.Equal("Resource.TimeSlotOverlapsWithExistingReservation", reservationResult.Errors[0].Code);
        }

        [Fact]
        public void CancelReservation_NowTimeBeforeReservationStartTest()
        {
            var r = Resource.Create(new ResourceId(Guid.NewGuid()), "test", TimeSpan.FromMinutes(5), TimeSpan.FromMinutes(5)).Data;

            var start = new DateTimeOffset(2000, 1, 1, 10, 0, 0, TimeSpan.Zero);
            var end = new DateTimeOffset(2000, 1, 1, 11, 0, 0, TimeSpan.Zero);
            var slot = TimeSlot.Create(start, end).Data;

            var reservationId = new ReservationId(Guid.NewGuid());
            var result = r.Reserve(reservationId, slot, Guid.NewGuid(), new DateTimeOffset(2000, 1, 1, 8, 0, 0, TimeSpan.Zero));

            Assert.True(result.Success);

            var cancelResult = r.CancelReservation(reservationId, new DateTimeOffset(2000, 1, 1, 9, 59, 0, TimeSpan.Zero));

            Assert.True(cancelResult.Success);
        }

        [Theory]
        [InlineData(10, 0)]
        [InlineData(10, 1)]
        public void CancelReservation_NowTimeAfterReservationStartTest(int nowH, int nowM)
        {
            var r = Resource.Create(new ResourceId(Guid.NewGuid()), "test", TimeSpan.FromMinutes(5), TimeSpan.FromMinutes(5)).Data;

            var start = new DateTimeOffset(2000, 1, 1, 10, 0, 0, TimeSpan.Zero);
            var end = new DateTimeOffset(2000, 1, 1, 11, 0, 0, TimeSpan.Zero);
            var slot = TimeSlot.Create(start, end).Data;

            var reservationId = new ReservationId(Guid.NewGuid());
            var result = r.Reserve(reservationId, slot, Guid.NewGuid(), new DateTimeOffset(2000, 1, 1, 8, 0, 0, TimeSpan.Zero));

            Assert.True(result.Success);

            var cancelResult = r.CancelReservation(reservationId, new DateTimeOffset(2000, 1, 1, nowH, nowM, 0, TimeSpan.Zero));

            Assert.False(cancelResult.Success);
            Assert.Equal("Reservation.StartTimeAlreadyPassed", cancelResult.Errors[0].Code);
        }

        [Fact]
        public void CompleteReservation_NowTimeBeforeReservationEndTest()
        {
            var r = Resource.Create(new ResourceId(Guid.NewGuid()), "test", TimeSpan.FromMinutes(5), TimeSpan.FromMinutes(5)).Data;

            var start = new DateTimeOffset(2000, 1, 1, 10, 0, 0, TimeSpan.Zero);
            var end = new DateTimeOffset(2000, 1, 1, 11, 0, 0, TimeSpan.Zero);
            var slot = TimeSlot.Create(start, end).Data;

            var reservationId = new ReservationId(Guid.NewGuid());
            var result = r.Reserve(reservationId, slot, Guid.NewGuid(), new DateTimeOffset(2000, 1, 1, 8, 0, 0, TimeSpan.Zero));

            Assert.True(result.Success);

            var confirmResult = r.ConfirmReservation(reservationId, new DateTimeOffset(2000, 1, 1, 8, 0, 0, TimeSpan.Zero));
            Assert.True(confirmResult.Success);

            var completeResult = r.CompleteReservation(reservationId, new DateTimeOffset(2000, 1, 1, 10, 59, 0, TimeSpan.Zero));

            Assert.False(completeResult.Success);
            Assert.Equal("Reservation.NotFinished", completeResult.Errors[0].Code);
        }

        [Fact]
        public void CompleteReservation_UnknownReservationTest()
        {
            var r = Resource.Create(new ResourceId(Guid.NewGuid()), "test", TimeSpan.FromMinutes(5), TimeSpan.FromMinutes(5)).Data;
            var completeResult = r.CompleteReservation(new ReservationId(Guid.NewGuid()), new DateTimeOffset(2000, 1, 1, 10, 59, 0, TimeSpan.Zero));

            Assert.False(completeResult.Success);
            Assert.Equal("Resource.ReservationNotFound", completeResult.Errors[0].Code);
        }

        [Theory]
        [InlineData(11, 0)]
        [InlineData(11, 1)]
        public void CompleteReservation_NowTimeAfterReservationEndTest(int nowH, int nowM)
        {
            var r = Resource.Create(new ResourceId(Guid.NewGuid()), "test", TimeSpan.FromMinutes(5), TimeSpan.FromMinutes(5)).Data;

            var start = new DateTimeOffset(2000, 1, 1, 10, 0, 0, TimeSpan.Zero);
            var end = new DateTimeOffset(2000, 1, 1, 11, 0, 0, TimeSpan.Zero);
            var slot = TimeSlot.Create(start, end).Data;

            var reservationId = new ReservationId(Guid.NewGuid());
            var result = r.Reserve(reservationId, slot, Guid.NewGuid(), new DateTimeOffset(2000, 1, 1, 8, 0, 0, TimeSpan.Zero));

            Assert.True(result.Success);

            var confirmResult = r.ConfirmReservation(reservationId, new DateTimeOffset(2000, 1, 1, 8, 0, 0, TimeSpan.Zero));
            Assert.True(confirmResult.Success);

            var completeResult = r.CompleteReservation(reservationId, new DateTimeOffset(2000, 1, 1, nowH, nowM, 0, TimeSpan.Zero));

            Assert.True(completeResult.Success);
        }

        [Fact]
        public void Create_CorrectCreation()
        {
            var r = Resource.Create(new ResourceId(Guid.NewGuid()), "test", TimeSpan.FromMinutes(5), TimeSpan.FromMinutes(5));

            Assert.True(r.Success);
        }

        [Fact]
        public void Create_MinimumTimeFromNow_NegativeValue_FailedCreation()
        {
            var r = Resource.Create(new ResourceId(Guid.NewGuid()), "test", TimeSpan.FromMinutes(-5), TimeSpan.FromMinutes(5));

            Assert.False(r.Success);
            Assert.Equal("Resource.MinimumTimeFromNowIsLessThanZero", r.Errors[0].Code);
        }

        [Fact]
        public void Create_MinimumTimeBetweenReservations_NegativeValue_FailedCreation()
        {
            var r = Resource.Create(new ResourceId(Guid.NewGuid()), "test", TimeSpan.FromMinutes(5), TimeSpan.FromMinutes(-60));

            Assert.False(r.Success);
            Assert.Equal("Resource.MinimumTimeBetweenReservationsIsLessThanZero", r.Errors[0].Code);
        }

        [Fact]
        public void Create_MinimumTimeFromNow_ZeroValue_CorrectCreation()
        {
            var r = Resource.Create(new ResourceId(Guid.NewGuid()), "test", TimeSpan.FromMinutes(0), TimeSpan.FromMinutes(5));

            Assert.True(r.Success);
        }

        [Fact]
        public void Create_MinimumTimeBetweenReservations_ZeroValue_CorrectCreation()
        {
            var r = Resource.Create(new ResourceId(Guid.NewGuid()), "test", TimeSpan.FromMinutes(5), TimeSpan.FromMinutes(0));

            Assert.True(r.Success);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public void Create_EmptyName_FailedCreation(string name)
        {
            var r = Resource.Create(new ResourceId(Guid.NewGuid()), name, TimeSpan.FromMinutes(0), TimeSpan.FromMinutes(0));

            Assert.False(r.Success);
            Assert.Equal("Resource.NameCannotBeEmpty", r.Errors[0].Code);
        }

        [Fact]
        public void Create_DefaultId_FailedCreation()
        {
            Assert.Throws<ArgumentException>(() => Resource.Create(default(ResourceId), "test name", TimeSpan.FromMinutes(0), TimeSpan.FromMinutes(0)));
        }
        [Fact]
        public void Reserve_ReservationsOverlap_DifferentTimeOffsets_FailedReservation()
        {
            var r = Resource.Create(new ResourceId(Guid.NewGuid()), "test", TimeSpan.FromMinutes(5), TimeSpan.FromMinutes(5)).Data;

            var start = new DateTimeOffset(2000, 1, 1, 12, 0, 0, TimeSpan.Zero);
            var end = new DateTimeOffset(2000, 1, 1, 13, 0, 0, TimeSpan.Zero);

            var slot = TimeSlot.Create(start, end).Data;

            var result = r.Reserve(new ReservationId(Guid.NewGuid()), slot, Guid.NewGuid(), new DateTimeOffset(2000, 1, 1, 8, 0, 0, TimeSpan.Zero));
            Assert.True(result.Success);

            start = new DateTimeOffset(2000, 1, 1, 14, 30, 0, TimeSpan.FromHours(2));
            end = new DateTimeOffset(2000, 1, 1, 16, 0, 0, TimeSpan.FromHours(2));

            slot = TimeSlot.Create(start, end).Data;

            result = r.Reserve(new ReservationId(Guid.NewGuid()), slot, Guid.NewGuid(), new DateTimeOffset(2000, 1, 1, 9, 0, 0, TimeSpan.Zero));

            Assert.False(result.Success);
            Assert.Equal("Resource.TimeSlotOverlapsWithExistingReservation", result.Errors[0].Code);
        }
    }
}
