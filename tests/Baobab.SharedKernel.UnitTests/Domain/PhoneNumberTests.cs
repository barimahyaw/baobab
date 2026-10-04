using Baobab.SharedKernel.Domain.ValueObjects;

namespace Baobab.SharedKernel.UnitTests.Domain;

public class PhoneNumberTests
{
    [Theory]
    [InlineData("+233", "241234567")]
    [InlineData("233", "241234567")]
    [InlineData("+1", "2025550123")]
    [InlineData("1", "2025550123")]
    [InlineData("+44", "7911123456")]
    [InlineData("+234", "8031234567")]
    public void Valid_country_codes_of_one_to_three_digits_are_accepted(string code, string value)
    {
        var result = PhoneNumber.Validate(code, value);

        Assert.True(result.Succeeded);
    }

    [Theory]
    [InlineData("+2335")]
    [InlineData("2335")]
    [InlineData("+")]
    [InlineData("+0")]
    [InlineData("044")]
    [InlineData("+2a3")]
    [InlineData("++233")]
    public void Invalid_country_codes_are_rejected(string code)
    {
        var result = PhoneNumber.Validate(code, "241234567");

        Assert.False(result.Succeeded);
        Assert.Contains(result.Messages, e => e.Code == "phone_number_invalid_country_code");
    }

    [Theory]
    [InlineData("24 123 4567")]
    [InlineData("24-123-4567")]
    [InlineData("+241234567")]
    public void Numbers_with_non_digit_characters_are_rejected(string value)
    {
        var result = PhoneNumber.Validate("+233", value);

        Assert.False(result.Succeeded);
        Assert.Contains(result.Messages, e => e.Code == "phone_number_invalid");
    }

    [Fact]
    public void Country_code_is_normalised_to_a_plus_prefix()
    {
        Assert.Equal("+233", PhoneNumber.Create("233", "241234567").CountryCode);
        Assert.Equal("+233", PhoneNumber.Create("+233", "241234567").CountryCode);
        Assert.Equal(PhoneNumber.Create("233", "241234567"), PhoneNumber.Create("+233", "241234567"));
    }

    [Fact]
    public void Same_number_with_different_country_codes_is_not_equal()
    {
        Assert.NotEqual(PhoneNumber.Create("+233", "2025550123"), PhoneNumber.Create("+1", "2025550123"));
    }
}
