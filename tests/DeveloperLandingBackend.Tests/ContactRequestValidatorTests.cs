using DeveloperLandingBackend.Application.Contacts.Dtos;
using DeveloperLandingBackend.Application.Contacts.Validators;

namespace DeveloperLandingBackend.Tests;

public sealed class ContactRequestValidatorTests
{
    private readonly ContactRequestDtoValidator _validator = new();

    [Fact]
    public void Validate_accepts_valid_request()
    {
        var request = new ContactRequestDto(
            "Ivan Petrov",
            "+7 999 123-45-67",
            "ivan@example.com",
            "I would like to discuss a backend project.");

        var result = _validator.Validate(request);

        Assert.True(result.IsValid);
    }

    [Theory]
    [InlineData("", "+7 999 123-45-67", "ivan@example.com", "A valid long enough comment.")]
    [InlineData("I", "+7 999 123-45-67", "ivan@example.com", "A valid long enough comment.")]
    [InlineData("Ivan Petrov", "bad-phone", "ivan@example.com", "A valid long enough comment.")]
    [InlineData("Ivan Petrov", "+7 999 123-45-67", "bad-email", "A valid long enough comment.")]
    [InlineData("Ivan Petrov", "+7 999 123-45-67", "ivan@example.com", "short")]
    public void Validate_rejects_invalid_request(string name, string phone, string email, string comment)
    {
        var request = new ContactRequestDto(name, phone, email, comment);

        var result = _validator.Validate(request);

        Assert.False(result.IsValid);
    }
}
