using System;
using System.Globalization;

namespace Tyrannoport
{
    /// <summary>
    ///   Liquid filters for values that are read by a machine rather than by a
    ///   person.
    /// </summary>
    internal static class CssFilters
    {
        /// <summary>
        ///   Decimal places kept by <see cref="CssNumber" />. Four is already
        ///   sub-pixel for any realistic element size.
        /// </summary>
        private const string NumberFormat = "0.####";

        /// <summary>Format a number for use inside a CSS declaration.</summary>
        /// <remarks>
        ///   Reports are rendered with the current culture so that dates and
        ///   displayed numbers are localised. CSS has no such notion: a number
        ///   is always written with a full stop, and a browser discards any
        ///   declaration that uses something else. Values that end up in a
        ///   <c>style</c> attribute therefore have to be formatted invariantly,
        ///   independently of how the rest of the page is rendered.
        /// </remarks>
        /// <param name="input">The value to format.</param>
        /// <returns>
        ///   The value formatted with an invariant decimal separator.
        /// </returns>
        public static string CssNumber(object? input) =>
            input switch
            {
                double value => value.ToString(NumberFormat, CultureInfo.InvariantCulture),
                decimal value => value.ToString(NumberFormat, CultureInfo.InvariantCulture),
                IConvertible value => value.ToString(CultureInfo.InvariantCulture),
                _ => input?.ToString() ?? string.Empty,
            };
    }
}