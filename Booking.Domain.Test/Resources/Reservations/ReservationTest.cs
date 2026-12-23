using Booking.Domain.Resources.Reservations;
using Booking.Domain.Resources.TimeSlots;

namespace Booking.Domain.Test.Resources.Reservations
{
    public class ReservationTest
    {
        [Theory]
        [InlineData(8, 0)]
        public void PendingToCancelled_NowTimeBeforeStart_StatusTest(int nowH, int nowM)
        {
            var id = new ReservationId(Guid.NewGuid());

            var start = new DateTimeOffset(2000, 1, 1, 10, 0, 0, TimeSpan.Zero);
            var end = new DateTimeOffset(2000, 1, 1, 11, 0, 0, TimeSpan.Zero);

            var slot = TimeSlot.Create(start, end).Data;

            var reservation = new Reservation(id, slot, Guid.NewGuid());

            var now = new DateTimeOffset(2000, 1, 1, nowH, nowM, 0, TimeSpan.Zero);
            var cancelResult = reservation.Cancel(now);

            Assert.True(cancelResult.Success);
        }

        [Fact]
        public void PendingToCancelled_NowTimeAfterStart_StatusTest()
        {
            var id = new ReservationId(Guid.NewGuid());

            var start = new DateTimeOffset(2000, 1, 1, 10, 0, 0, TimeSpan.Zero);
            var end = new DateTimeOffset(2000, 1, 1, 11, 0, 0, TimeSpan.Zero);

            var slot = TimeSlot.Create(start, end).Data;

            var reservation = new Reservation(id, slot, Guid.NewGuid());

            var now = new DateTimeOffset(2000, 1, 1, 10, 0, 0, TimeSpan.Zero);
            var cancelResult = reservation.Cancel(now);

            Assert.False(cancelResult.Success);
            Assert.Equal("Reservation.StartTimeAlreadyPassed", cancelResult.Errors[0].Code);
        }

        [Fact]
        public void PendingToConfirmed_NowTimeBeforeStart_StatusTest()
        {
            var id = new ReservationId(Guid.NewGuid());

            var start = new DateTimeOffset(2000, 1, 1, 10, 0, 0, TimeSpan.Zero);
            var end = new DateTimeOffset(2000, 1, 1, 11, 0, 0, TimeSpan.Zero);

            var slot = TimeSlot.Create(start, end).Data;

            var reservation = new Reservation(id, slot, Guid.NewGuid());

            var now = new DateTimeOffset(2000, 1, 1, 8, 0, 0, TimeSpan.Zero);
            var cancelResult = reservation.Confirm(now);

            Assert.True(cancelResult.Success);
        }

        [Fact]
        public void PendingToConfirmed_NowTimeAfterStart_StatusTest()
        {
            var id = new ReservationId(Guid.NewGuid());

            var start = new DateTimeOffset(2000, 1, 1, 10, 0, 0, TimeSpan.Zero);
            var end = new DateTimeOffset(2000, 1, 1, 11, 0, 0, TimeSpan.Zero);

            var slot = TimeSlot.Create(start, end).Data;

            var reservation = new Reservation(id, slot, Guid.NewGuid());

            var now = new DateTimeOffset(2000, 1, 1, 10, 0, 0, TimeSpan.Zero);
            var confirmResult = reservation.Confirm(now);

            Assert.False(confirmResult.Success);
            Assert.Equal("Reservation.StartTimeAlreadyPassed", confirmResult.Errors[0].Code);
        }

        [Fact]
        public void PendingToCompleted_CompleteBeforeReservationEnd_StatusTest()
        {
            var id = new ReservationId(Guid.NewGuid());

            var start = new DateTimeOffset(2000, 1, 1, 10, 0, 0, TimeSpan.Zero);
            var end = new DateTimeOffset(2000, 1, 1, 11, 0, 0, TimeSpan.Zero);

            var slot = TimeSlot.Create(start, end).Data;

            var reservation = new Reservation(id, slot, Guid.NewGuid());

            var now = new DateTimeOffset(2000, 1, 1, 8, 0, 0, TimeSpan.Zero);
            var completeResult = reservation.Complete(now);

            Assert.False(completeResult.Success);
            Assert.Equal("Reservation.NotConfirmed", completeResult.Errors[0].Code);
        }

        [Fact]
        public void PendingToCompleted_CompleteAfterReservationEnd_StatusTest()
        {
            var id = new ReservationId(Guid.NewGuid());

            var start = new DateTimeOffset(2000, 1, 1, 10, 0, 0, TimeSpan.Zero);
            var end = new DateTimeOffset(2000, 1, 1, 11, 0, 0, TimeSpan.Zero);

            var slot = TimeSlot.Create(start, end).Data;

            var reservation = new Reservation(id, slot, Guid.NewGuid());

            var now = new DateTimeOffset(2000, 1, 1, 12, 0, 0, TimeSpan.Zero);
            var completeResult = reservation.Complete(now);

            Assert.False(completeResult.Success);
            Assert.Equal("Reservation.NotConfirmed", completeResult.Errors[0].Code);
        }

        [Fact]
        public void ConfirmedToCancelled_NowTimeBeforeStart_StatusTest()
        {
            var id = new ReservationId(Guid.NewGuid());

            var start = new DateTimeOffset(2000, 1, 1, 10, 0, 0, TimeSpan.Zero);
            var end = new DateTimeOffset(2000, 1, 1, 11, 0, 0, TimeSpan.Zero);

            var slot = TimeSlot.Create(start, end).Data;

            var reservation = new Reservation(id, slot, Guid.NewGuid());

            var now = new DateTimeOffset(2000, 1, 1, 8, 0, 0, TimeSpan.Zero);
            var confirmedResult = reservation.Confirm(now);

            Assert.True(confirmedResult.Success);

            now = new DateTimeOffset(2000, 1, 1, 8, 0, 0, TimeSpan.Zero);
            var cancelResult = reservation.Cancel(now);

            Assert.True(cancelResult.Success);
        }

        [Fact]
        public void ConfirmedToCancelled_NowTimeAfterStart_StatusTest()
        {
            var id = new ReservationId(Guid.NewGuid());

            var start = new DateTimeOffset(2000, 1, 1, 10, 0, 0, TimeSpan.Zero);
            var end = new DateTimeOffset(2000, 1, 1, 11, 0, 0, TimeSpan.Zero);

            var slot = TimeSlot.Create(start, end).Data;

            var reservation = new Reservation(id, slot, Guid.NewGuid());

            var now = new DateTimeOffset(2000, 1, 1, 8, 0, 0, TimeSpan.Zero);
            var confirmedResult = reservation.Confirm(now);

            Assert.True(confirmedResult.Success);

            now = new DateTimeOffset(2000, 1, 1, 10, 0, 0, TimeSpan.Zero);
            var cancelResult = reservation.Cancel(now);

            Assert.False(cancelResult.Success);
            Assert.Equal("Reservation.StartTimeAlreadyPassed", cancelResult.Errors[0].Code);
        }

        [Fact]
        public void ConfirmedToConfirmed_StatusTest()
        {
            var id = new ReservationId(Guid.NewGuid());

            var start = new DateTimeOffset(2000, 1, 1, 10, 0, 0, TimeSpan.Zero);
            var end = new DateTimeOffset(2000, 1, 1, 11, 0, 0, TimeSpan.Zero);

            var slot = TimeSlot.Create(start, end).Data;

            var reservation = new Reservation(id, slot, Guid.NewGuid());

            var now = new DateTimeOffset(2000, 1, 1, 8, 0, 0, TimeSpan.Zero);
            var confirmedResult = reservation.Confirm(now);

            Assert.True(confirmedResult.Success);

            now = new DateTimeOffset(2000, 1, 1, 9, 0, 0, TimeSpan.Zero);
            var confirmResult = reservation.Confirm(now);

            Assert.True(confirmResult.Success);
        }

        [Fact]
        public void ConfirmedToCompleted_NowTimeAfterEnd_StatusTest()
        {
            var id = new ReservationId(Guid.NewGuid());

            var start = new DateTimeOffset(2000, 1, 1, 10, 0, 0, TimeSpan.Zero);
            var end = new DateTimeOffset(2000, 1, 1, 11, 0, 0, TimeSpan.Zero);

            var slot = TimeSlot.Create(start, end).Data;

            var reservation = new Reservation(id, slot, Guid.NewGuid());

            var now = new DateTimeOffset(2000, 1, 1, 8, 0, 0, TimeSpan.Zero);
            var confirmedResult = reservation.Confirm(now);

            Assert.True(confirmedResult.Success);

            now = new DateTimeOffset(2000, 1, 1, 12, 0, 0, TimeSpan.Zero);
            var completeResult = reservation.Complete(now);

            Assert.True(completeResult.Success);
        }

        [Fact]
        public void ConfirmedToCompleted_NowTimeBeforeEnd_StatusTest()
        {
            var id = new ReservationId(Guid.NewGuid());

            var start = new DateTimeOffset(2000, 1, 1, 10, 0, 0, TimeSpan.Zero);
            var end = new DateTimeOffset(2000, 1, 1, 11, 0, 0, TimeSpan.Zero);

            var slot = TimeSlot.Create(start, end).Data;

            var reservation = new Reservation(id, slot, Guid.NewGuid());

            var now = new DateTimeOffset(2000, 1, 1, 8, 0, 0, TimeSpan.Zero);
            var confirmedResult = reservation.Confirm(now);

            Assert.True(confirmedResult.Success);

            now = new DateTimeOffset(2000, 1, 1, 8, 0, 0, TimeSpan.Zero);
            var completeResult = reservation.Complete(now);

            Assert.False(completeResult.Success);
            Assert.Equal("Reservation.NotFinished", completeResult.Errors[0].Code);
        }

        [Fact]
        public void CancelledToCancelled_StatusTest()
        {
            var id = new ReservationId(Guid.NewGuid());

            var start = new DateTimeOffset(2000, 1, 1, 10, 0, 0, TimeSpan.Zero);
            var end = new DateTimeOffset(2000, 1, 1, 11, 0, 0, TimeSpan.Zero);

            var slot = TimeSlot.Create(start, end).Data;

            var reservation = new Reservation(id, slot, Guid.NewGuid());

            var now = new DateTimeOffset(2000, 1, 1, 8, 0, 0, TimeSpan.Zero);
            var cancelResult = reservation.Cancel(now);

            Assert.True(cancelResult.Success);

            now = new DateTimeOffset(2000, 1, 1, 9, 0, 0, TimeSpan.Zero);
            cancelResult = reservation.Cancel(now);

            Assert.True(cancelResult.Success);
        }

        [Theory]
        [InlineData(8, 0, "Reservation.AlreadyCancelled")]
        [InlineData(12, 0, "Reservation.AlreadyCancelled")]
        public void CancelledToConfirmed_StatusTest(int nowH, int nowM, string code)
        {
            var id = new ReservationId(Guid.NewGuid());

            var start = new DateTimeOffset(2000, 1, 1, 10, 0, 0, TimeSpan.Zero);
            var end = new DateTimeOffset(2000, 1, 1, 11, 0, 0, TimeSpan.Zero);

            var slot = TimeSlot.Create(start, end).Data;

            var reservation = new Reservation(id, slot, Guid.NewGuid());

            var now = new DateTimeOffset(2000, 1, 1, 8, 0, 0, TimeSpan.Zero);
            var cancelResult = reservation.Cancel(now);

            Assert.True(cancelResult.Success);

            now = new DateTimeOffset(2000, 1, 1, nowH, nowM, 0, TimeSpan.Zero);
            var confirmResult = reservation.Confirm(now);

            Assert.False(confirmResult.Success);
            Assert.Equal(code, confirmResult.Errors[0].Code);
        }

        [Theory]
        [InlineData(8, 0, "Reservation.AlreadyCancelled")]
        [InlineData(12, 0, "Reservation.AlreadyCancelled")]
        public void CancelledToCompleted_StatusTest(int nowH, int nowM, string code)
        {
            var id = new ReservationId(Guid.NewGuid());

            var start = new DateTimeOffset(2000, 1, 1, 10, 0, 0, TimeSpan.Zero);
            var end = new DateTimeOffset(2000, 1, 1, 11, 0, 0, TimeSpan.Zero);

            var slot = TimeSlot.Create(start, end).Data;

            var reservation = new Reservation(id, slot, Guid.NewGuid());

            var now = new DateTimeOffset(2000, 1, 1, 8, 0, 0, TimeSpan.Zero);
            var cancelResult = reservation.Cancel(now);

            Assert.True(cancelResult.Success);

            now = new DateTimeOffset(2000, 1, 1, nowH, nowM, 0, TimeSpan.Zero);
            var confirmResult = reservation.Complete(now);

            Assert.False(confirmResult.Success);
            Assert.Equal(code, confirmResult.Errors[0].Code);
        }

        [Fact]
        public void CompletedToCompleted_StatusTest()
        {
            var id = new ReservationId(Guid.NewGuid());

            var start = new DateTimeOffset(2000, 1, 1, 10, 0, 0, TimeSpan.Zero);
            var end = new DateTimeOffset(2000, 1, 1, 11, 0, 0, TimeSpan.Zero);

            var slot = TimeSlot.Create(start, end).Data;

            var reservation = new Reservation(id, slot, Guid.NewGuid());

            var now = new DateTimeOffset(2000, 1, 1, 9, 0, 0, TimeSpan.Zero);
            var confirmResult = reservation.Confirm(now);

            Assert.True(confirmResult.Success);

            now = new DateTimeOffset(2000, 1, 1, 12, 0, 0, TimeSpan.Zero);
            var completeResult = reservation.Complete(now);

            Assert.True(completeResult.Success);

            now = new DateTimeOffset(2000, 1, 1, 13, 0, 0, TimeSpan.Zero);
            completeResult = reservation.Complete(now);

            Assert.True(completeResult.Success);
        }

        [Fact]
        public void CompletedToCancelled_StatusTest()
        {
            var id = new ReservationId(Guid.NewGuid());

            var start = new DateTimeOffset(2000, 1, 1, 10, 0, 0, TimeSpan.Zero);
            var end = new DateTimeOffset(2000, 1, 1, 11, 0, 0, TimeSpan.Zero);

            var slot = TimeSlot.Create(start, end).Data;

            var reservation = new Reservation(id, slot, Guid.NewGuid());

            var now = new DateTimeOffset(2000, 1, 1, 9, 0, 0, TimeSpan.Zero);
            var confirmResult = reservation.Confirm(now);

            Assert.True(confirmResult.Success);

            now = new DateTimeOffset(2000, 1, 1, 12, 0, 0, TimeSpan.Zero);
            var completeResult = reservation.Complete(now);

            Assert.True(completeResult.Success);

            now = new DateTimeOffset(2000, 1, 1, 13, 0, 0, TimeSpan.Zero);
            var cancelResult = reservation.Cancel(now);

            Assert.False(cancelResult.Success);
            Assert.Equal("Reservation.AlreadyCompleted", cancelResult.Errors[0].Code);
        }

        [Fact]
        public void CompletedToConfirmed_StatusTest()
        {
            var id = new ReservationId(Guid.NewGuid());

            var start = new DateTimeOffset(2000, 1, 1, 10, 0, 0, TimeSpan.Zero);
            var end = new DateTimeOffset(2000, 1, 1, 11, 0, 0, TimeSpan.Zero);

            var slot = TimeSlot.Create(start, end).Data;

            var reservation = new Reservation(id, slot, Guid.NewGuid());

            var now = new DateTimeOffset(2000, 1, 1, 9, 0, 0, TimeSpan.Zero);
            var confirmResult = reservation.Confirm(now);

            Assert.True(confirmResult.Success);

            now = new DateTimeOffset(2000, 1, 1, 12, 0, 0, TimeSpan.Zero);
            var completeResult = reservation.Complete(now);

            Assert.True(completeResult.Success);

            now = new DateTimeOffset(2000, 1, 1, 13, 0, 0, TimeSpan.Zero);
            confirmResult = reservation.Confirm(now);

            Assert.False(confirmResult.Success);
            Assert.Equal("Reservation.AlreadyCompleted", confirmResult.Errors[0].Code);
        }
    }
}
