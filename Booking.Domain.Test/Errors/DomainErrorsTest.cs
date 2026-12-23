using Booking.Domain.Common.Errors;
using System.Reflection;

namespace Booking.Domain.Test.Errors
{
    public class DomainErrorsTest
    {
        [Fact]
        public void DomainErrorsConsistencyTest()
        {
            var types = typeof(DomainErrors).GetNestedTypes();
            Assert.NotEmpty(types);

            var errorCodes = new HashSet<string>();

            foreach (var type in types)
            {
                var fields = type.GetFields(BindingFlags.Static | BindingFlags.Public);
                Assert.NotEmpty(fields);

                foreach (var field in fields)
                {
                    var value = field.GetValue(null);
                    Assert.NotNull(value);

                    var error = (ErrorDefinition)value;

                    Assert.NotEmpty(error.Code);
                    Assert.DoesNotContain(error.Code, errorCodes);

                    errorCodes.Add(error.Code);
                }
            }
        }
    }
}
