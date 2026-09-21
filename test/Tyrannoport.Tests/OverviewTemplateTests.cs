using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using DotLiquid;
using Tyrannoport.Trx;
using Xunit;

namespace Tyrannoport.Tests
{
    /// <summary>
    ///   Tests for the summary progress bar in <c>overview.liquid</c>. The
    ///   segment widths are written into a CSS <c>style</c> attribute, so they
    ///   have to use an invariant decimal separator no matter which culture the
    ///   report happens to be rendered with.
    /// </summary>
    public sealed class OverviewTemplateTests
    {
        private static readonly Regex WidthDeclaration =
            new(@"style=""width:\s*(?<value>[^;""]*)%;""", RegexOptions.Compiled);

        /// <summary>A CSS number: digits, optionally followed by a dot and more digits.</summary>
        private static readonly Regex CssNumberPattern =
            new(@"^[0-9]+(\.[0-9]+)?$", RegexOptions.Compiled);

        private static readonly string FixturePath =
            Path.Join("fixture_data", "FailsAndSkipped.trx");

        [Theory]
        [InlineData("")]        // Invariant
        [InlineData("en-US")]   // Dot as the decimal separator
        [InlineData("de-DE")]   // Comma as the decimal separator
        [InlineData("fr-FR")]   // Comma, plus a group separator that isn't a dot
        public async Task ProgressBarWidthsAreValidCssInEveryCulture(string culture)
        {
        //Given
            var report = new ReportContext(TrxReader.LoadPath(FixturePath));
            var template = await new AssemblyTemplateRepository().LoadAsync("overview");

        //When
            var html = template.Render(
                new RenderParameters(CultureInfo.GetCultureInfo(culture))
                {
                    // Built by hand rather than with Hash.FromAnonymousObject:
                    // DotLiquid caches the accessor for an anonymous type in a
                    // way that collides with the identically shaped one in
                    // Tyrannoport.RenderOverviewAsync.
                    LocalVariables = new Hash
                    {
                        ["navs"] = new Navs(report.Title),
                        ["timings"] = report.Timings,
                        ["summary"] = report.Summary,
                        ["tests"] = report.TestGroups,
                    },
                });

        //Then
            AssertProgressBarIsVisible(html);
        }

        [Fact]
        public async Task ProgressBarWidthsAreValidCssWhenRenderedUnderACommaCulture()
        {
        //Given
            var outputProvider = new TestOutputProvider();
            var report = new Tyrannoport(
                new AssemblyTemplateRepository(),
                new[] { FixturePath });

        //When
            using (CultureScope.Use("de-DE"))
            {
                await report.RenderAsync(outputProvider);
            }

        //Then
            var overview = outputProvider.Outputs
                .Single(o => Path.GetFileName(o.Key) == "FailsAndSkipped.html")
                .Value;
            AssertProgressBarIsVisible(overview);
        }

        private static void AssertProgressBarIsVisible(string html)
        {
            var widths = WidthDeclaration.Matches(html)
                .Select(m => m.Groups["value"].Value)
                .ToArray();

            // FailsAndSkipped.trx has 6 passed, 2 failed and 1 skipped test and
            // nothing in "other", so the template suppresses the last segment.
            Assert.Equal(3, widths.Length);

            Assert.All(widths, width =>
            {
                Assert.Matches(CssNumberPattern, width);
                Assert.True(
                    double.Parse(width, CultureInfo.InvariantCulture) > 0,
                    $"Progress bar segment collapsed to zero width: '{width}'");
            });
        }
    }
}