namespace Booking.Domain.Common.Errors
{
    public record ErrorDefinition
    {
        public string Code { get; }
        public string Message { get; }

        public ErrorDefinition(string code, string message)
        {
            Code = code;
            Message = message;
        }
    }
}
