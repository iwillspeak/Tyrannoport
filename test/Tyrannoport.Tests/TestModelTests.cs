using System;
using Tyrannoport.Trx.Models;
using Xunit;

namespace Tyrannoport.Tests
{
    public sealed class TestModelTests
    {
        [Fact]
        public void DurationIsParsedWhenTheResultCarriesOne()
        {
        //Given
            var result = new UnitTestResult { Duration = "00:00:01.5000000" };

        //When
            var test = new Models.Test(new UnitTest(), result);

        //Then
            Assert.Equal(TimeSpan.FromSeconds(1.5), test.Duration);
        }

        [Fact]
        public void DurationIsNullWhenTheResultCarriesNone()
        {
        //Given
            // A result for a test that was never executed. The trx omits the
            // duration attribute entirely, so the deserialised value is null.
            var result = new UnitTestResult { Outcome = "NotExecuted" };

        //When
            var test = new Models.Test(new UnitTest(), result);

        //Then
            Assert.Null(test.Duration);
        }
    }
}