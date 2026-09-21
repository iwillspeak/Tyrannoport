using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace Tyrannoport.Tests
{
    /// <summary>
    ///   Tests for the per-class detail pages rendered from
    ///   <c>class_details.liquid</c>.
    /// </summary>
    public sealed class ClassDetailsTemplateTests
    {
        private static readonly string FixturePath =
            Path.Join("fixture_data", "MissingDuration.trx");

        [Fact]
        public async Task ResultWithoutADurationRendersAPlaceholderRatherThanAnError()
        {
        //Given
            // MissingDuration.trx holds one executed test and one NotExecuted
            // test whose result has no duration attribute.
            var outputProvider = new TestOutputProvider();
            var report = new Tyrannoport(
                new AssemblyTemplateRepository(),
                new[] { FixturePath });

        //When
            await report.RenderAsync(outputProvider);

        //Then
            var classPage = outputProvider.Outputs
                .Single(o => Path.GetFileName(o.Key) == "Tyrannoport.Tests.UnitTest1.html")
                .Value;

            // DotLiquid swallows a throwing getter and writes the failure into
            // the page, so this has to be asserted on the rendered output.
            Assert.DoesNotContain("Liquid error", classPage);
            Assert.Contains("00:00:00.0075530", classPage);
            Assert.Contains("&mdash;", classPage);
        }
    }
}