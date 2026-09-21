using System.Globalization;
using DotLiquid;
using Xunit;

namespace Tyrannoport.Tests
{
    public sealed class CssFiltersTests
    {
        [Theory]
        [InlineData(66.66666666666666, "66.6667")]
        [InlineData(22.22222222222222, "22.2222")]
        [InlineData(2.5, "2.5")]
        [InlineData(100.0, "100")]
        [InlineData(0.0, "0")]
        public void CssNumberFormatsInvariantlyWhateverTheCurrentCultureIs(
            double input, string expected)
        {
        //Given
            using var _ = CultureScope.Use("de-DE");

        //When
            var formatted = CssFilters.CssNumber(input);

        //Then
            Assert.Equal(expected, formatted);
        }

        [Fact]
        public void CssNumberIsAvailableToTemplatesUnderItsLiquidName()
        {
        //Given
            // Constructing the repository is what registers the filter.
            _ = new AssemblyTemplateRepository();
            var template = Template.Parse("{{ value | css_number }}");

        //When
            var rendered = template.Render(
                new RenderParameters(CultureInfo.GetCultureInfo("de-DE"))
                {
                    LocalVariables = new Hash { ["value"] = 66.66666666666666 },
                });

        //Then
            // An unregistered filter is silently ignored by DotLiquid, which
            // would put the culture's decimal separator back into the output.
            Assert.Equal("66.6667", rendered);
        }
    }
}