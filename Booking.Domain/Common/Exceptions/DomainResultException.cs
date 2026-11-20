using Booking.Domain.Common.Errors;

namespace Booking.Domain.Common.Exceptions
{
    public class DomainResultException : Exception
    {
        public string ErrorCode { get; private init; }
        public DomainResultException(ErrorDefinition error): base(error.Message) 
        { 
            ErrorCode = error.Code;
        }
    }
}
