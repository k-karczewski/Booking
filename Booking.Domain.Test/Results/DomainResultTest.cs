using Booking.Domain.Common.Errors;
using Booking.Domain.Resources.Reservations;
using Booking.Domain.Results;

namespace Booking.Domain.Test.Results
{
    public class DomainResultTest
    {
        private static ErrorDefinition TestError = ErrorDefinition.Create("Test.TestError", "Incorrect");

        [Fact]
        public void DomainResultCreation_SuccessResultGuid_CorrectCreation()
        {
            var result = DomainResult<Guid>.SuccessResult(Guid.NewGuid());
            Assert.True(result.Success);
            Assert.Empty(result.Errors);
        }

        [Fact]
        public void DomainResultCreation_SuccessResultGuid_CorrectCreationOfEmptyGuid()
        {
            var result = DomainResult<Guid>.SuccessResult(Guid.Empty);
            Assert.True(result.Success);
            Assert.Equal(Guid.Empty, result.Data);
            Assert.Empty(result.Errors);
        }

        [Fact]
        public void DomainResultCreation_FailedResultGuid_DataAccessThrowsException()
        {
            var result = DomainResult<Guid>.FailedResult(new List<ErrorDefinition>() { TestError });
            Assert.False(result.Success);
            Assert.Throws<InvalidOperationException>(() => result.Data);
        }

        [Fact]
        public void DomainResultCreation_FailedResultGuid_ThrowsEmptyErrorListOrNullException()
        {
            Assert.Throws<ArgumentNullException>(() => DomainResult<Guid>.FailedResult(new List<ErrorDefinition>()));
        }

        [Fact]
        public void DomainResultCreation_FailedResultGuid_ErrorListIsNull_ThrowsEmptyErrorListOrNullException()
        {
            Assert.Throws<ArgumentNullException>(() => DomainResult<Guid>.FailedResult(errors: null!));
        }

        [Fact]
        public void DomainResultCreation_ReadOnlyErrorListCheck_NoErrorAdded()
        {
            var errorList = new List<ErrorDefinition>() { TestError };
            var result = DomainResult<Guid>.FailedResult(errorList);
            Assert.False(result.Success);
            Assert.Throws<InvalidOperationException>(() => result.Data);

            errorList.Add(TestError);
            Assert.Single(result.Errors);
        }

        [Fact]
        public void DomainResultCreation_SuccessResultString_CorrectCreation()
        {
            var result = DomainResult<string>.SuccessResult("12345");
            Assert.True(result.Success);
            Assert.Equal("12345", result.Data);
            Assert.Empty(result.Errors);
        }

        [Fact]
        public void DomainResultCreation_FailedResultString_DataAccessThrowsException()
        {
            var result = DomainResult<string>.FailedResult(new List<ErrorDefinition>() { TestError });
            Assert.False(result.Success);
            Assert.Throws<InvalidOperationException>(() => result.Data);
        }

        [Fact]
        public void DomainResultCreation_SuccessResult_DataIsNull_ThrowsException()
        {
            Assert.Throws<ArgumentNullException>(() => DomainResult<string>.SuccessResult(null!));
        }

        [Fact]
        public void DomainResultCreation_SuccessResult_CorrectCreation()
        {
            var result = DomainResult.SuccessResult();
            Assert.True(result.Success);
        }

        [Fact]
        public void DomainResultCreation_FailedResult_CorrectCreation()
        {
            var result = DomainResult.FailedResult(new List<ErrorDefinition>() { TestError });
            Assert.False(result.Success);
            Assert.Single(result.Errors);
        }

        [Fact]
        public void DomainResultCreation_FailedResult_ErrorListIsNull_ThrowsException()
        {
            Assert.Throws<ArgumentNullException>(() => DomainResult.FailedResult(errors: null!));
        }

        [Fact]
        public void DomainResultCreation_FailedResult_ErrorListIsEmpty_ThrowsException()
        {
            Assert.Throws<ArgumentNullException>(() => DomainResult.FailedResult([]));
        }
    }
}
