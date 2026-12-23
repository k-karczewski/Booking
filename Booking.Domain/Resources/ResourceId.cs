namespace Booking.Domain.Resources
{
    public readonly record struct ResourceId
    {
        public Guid Value { get; private init; }

        public ResourceId(Guid value)
        {
            if (value == default)
                throw new ArgumentException("Id cannot be default");

            Value = value;
        }
    }
}
