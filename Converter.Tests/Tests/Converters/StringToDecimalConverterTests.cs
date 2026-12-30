using System.Globalization;
using System.Threading.Tasks;

namespace Majipro.Converter.Tests.Tests.Converters;

[TestClass]
public sealed class StringToDecimalConverterTests : ConversionTestBase
{
    [TestMethod]
    [DataRow("123.45", NumberStyles.AllowDecimalPoint, "en-US", "123.45")]
    [DataRow("123,45", NumberStyles.AllowDecimalPoint, "cs-CZ", "123.45")]
    [DataRow("1.345,978", NumberStyles.AllowDecimalPoint | NumberStyles.AllowThousands, "es-ES", "1345.978")]
    [DataRow("invalid", NumberStyles.AllowExponent, "en-US", "0")]
    public async Task WhenInputIsCanBeDecimalThenReturnDecimalOtherwiseDefault(string source, NumberStyles numberStyles, string culture, string expected)
    {
        // Arrange
        var convertingService = await CreateConvertingServiceAsync(o =>
        {
            o.NumberStyles = numberStyles;
            o.FormatProvider = new CultureInfo(culture);
        });
        
        // Act
        var actual = convertingService.Convert<string, decimal>(source);
        
        // Assert
        // The expectation is text because an attribute can not carry a decimal, and a double is
        // not a stand in for one: since .NET 11 the cast gives the exact value of the double
        // (123.45000000000000284...) where it used to round to 123.45.
        Assert.AreEqual(decimal.Parse(expected, CultureInfo.InvariantCulture), actual);
    }  
}