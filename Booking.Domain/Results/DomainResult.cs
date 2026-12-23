using Booking.Domain.Common.Errors;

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

        public static DomainResult FailedResult(ErrorDefinition error)
        {
            ArgumentNullException.ThrowIfNull(error);

            return new DomainResult(false, new List<ErrorDefinition> { error });
        }

        public static DomainResult FailedResult(List<ErrorDefinition> errors)
        {
            if (errors is null || errors.Count == 0)
                throw new ArgumentNullException(nameof(errors));

            return new DomainResult(false, errors);
        }
    }

    public sealed class DomainResult<T>
    {
        private readonly DomainResult _innerResult;

        public bool Success => _innerResult.Success;
        public IReadOnlyList<ErrorDefinition> Errors => _innerResult.Errors;

        public T Data 
        {
            get
            {
                if (!Success)
                    throw new InvalidOperationException(DomainErrors.Result.DataAccessedFromFailedResult.Message);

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
            ArgumentNullException.ThrowIfNull(data, DomainErrors.Result.PassedNullToSuccessResult.Message);

            return new DomainResult<T>(DomainResult.SuccessResult(), data);
        }

        public static DomainResult<T> FailedResult(ErrorDefinition error)
        {
            ArgumentNullException.ThrowIfNull(error, DomainErrors.Result.FailedResultCreatedWithoutErrors.Message);

            return new DomainResult<T>(DomainResult.FailedResult(error));
        }

        public static DomainResult<T> FailedResult(List<ErrorDefinition> errors)
        { 
            return new DomainResult<T>(DomainResult.FailedResult(errors));
        }
    }
}
