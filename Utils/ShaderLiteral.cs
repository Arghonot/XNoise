using System;
using System.Globalization;

namespace XNoise
{
    /// <summary>
    /// Formats numeric values for generated HLSL and ShaderLab source.
    /// Values are emitted as 32-bit floats (the precision the legacy GPU path uploads with
    /// Material.SetFloat) using invariant culture and a representation that parses back to the
    /// exact same float, so a value such as 0.005 survives generation unchanged.
    /// </summary>
    public static class ShaderLiteral
    {
        /// <summary>Formats a value as a float literal, e.g. 3 -> "3.0", 0.005 -> "0.005".</summary>
        public static string Float(double value) => Float((float)value);

        /// <summary>Formats a value as a float literal, e.g. 3 -> "3.0", 0.005 -> "0.005".</summary>
        public static string Float(float value)
        {
            if (float.IsNaN(value) || float.IsInfinity(value))
                throw new ArgumentOutOfRangeException(nameof(value), value, "Shader literals must be finite.");

            var text = value.ToString("R", CultureInfo.InvariantCulture);

            // Avoid exponent notation, which ShaderLab property defaults do not reliably accept.
            if (text.IndexOfAny(new[] { 'E', 'e' }) >= 0)
            {
                var expanded = ((double)value).ToString("0.0" + new string('#', 60), CultureInfo.InvariantCulture);
                if (float.Parse(expanded, NumberStyles.Float, CultureInfo.InvariantCulture) == value)
                    text = expanded;
            }

            if (text.IndexOf('.') < 0 && text.IndexOfAny(new[] { 'E', 'e' }) < 0)
                text += ".0";

            return text;
        }
    }
}
