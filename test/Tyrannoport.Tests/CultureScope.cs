using System;
using System.Globalization;

namespace Tyrannoport.Tests
{
    /// <summary>
    ///   Sets <see cref="CultureInfo.CurrentCulture" /> for the duration of a
    ///   <c>using</c> block and restores it afterwards.
    /// </summary>
    internal sealed class CultureScope : IDisposable
    {
        private readonly CultureInfo _previous;

        private CultureScope(string culture)
        {
            _previous = CultureInfo.CurrentCulture;
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(culture);
        }

        /// <summary>Enter a scope rendering under the given culture.</summary>
        /// <param name="culture">The culture name, for example <c>de-DE</c>.</param>
        /// <returns>A scope restoring the previous culture when disposed.</returns>
        public static IDisposable Use(string culture) => new CultureScope(culture);

        public void Dispose() => CultureInfo.CurrentCulture = _previous;
    }
}