using Booking.Domain.Common.Errors;
using Booking.Domain.Common.Exceptions;

namespace Booking.Domain.Results
{
    public sealed class DomainResult
    {
        public bool Success { get; private init; }
        public IReadOnlyList<ErrorDefinition> Errors { get; private init; } = [];

        private DomainResult(bool success, IEnumerable<ErrorDefinition> errors)
        {
            Success = success;
            Errors = errors.ToList().AsReadOnly();
        }

        public static DomainResult SuccessResult()
        {
            return new DomainResult(true, []);
        }

        public static DomainResult FailedResult(List<ErrorDefinition> errors)
        {
            if (errors is null || errors.Count == 0)
                throw new DomainResultException(DomainErrors.Result.FailedResultCreatedWithoutErrors);

            return new DomainResult(false, errors);
        }
    }

    public sealed class DomainResult<T>
    {
        private DomainResult _innerResult;

        public bool Success => _innerResult.Success;
        public IReadOnlyList<ErrorDefinition> Errors => _innerResult.Errors;

        public T Data 
        {
            get
            {
                if (!Success)
                    throw new DomainResultException(DomainErrors.Result.DataAccessedFromFailedResult);

                return field;
            }
            private init; 
        } = default!;

        private DomainResult(DomainResult innerResult, T data)
        {
            _innerResult = innerResult;
            Data = data;
        }

        private DomainResult(DomainResult innerResult)
        {
            _innerResult = innerResult;
        }

        public static DomainResult<T> SuccessResult(T data)
        {
            if(data is null)
                throw new DomainResultException(DomainErrors.Result.PassedNullToSuccessResult);

            return new DomainResult<T>(DomainResult.SuccessResult(), data);
        }

        public static DomainResult<T> FailedResult(List<ErrorDefinition> errors)
        { 
            return new DomainResult<T>(DomainResult.FailedResult(errors));
        }
    }
}
