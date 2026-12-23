namespace Booking.Domain.Common.Errors
{
    public record ErrorDefinition
    {
        public string Code { get; }
        public string Message { get; }

        private ErrorDefinition(string code, string message)
        {
            Code = code;
            Message = message;
        }

        public static ErrorDefinition Create(string code, string message) => new ErrorDefinition(code, message);
    }
}
