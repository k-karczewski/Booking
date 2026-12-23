namespace Booking.Domain.Resources.Reservations
{
    public readonly record struct ReservationId
    {
        public Guid Value { get; private init; }

        public ReservationId(Guid value)
        {
            if (value == default)
                throw new ArgumentException("Id cannot be default");

            Value = value;
        }
    }
}
