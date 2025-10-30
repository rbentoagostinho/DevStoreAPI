using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Validation;
using FluentAssertions;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Domain.Validation;

/// <summary>
/// Contains unit tests for the <see cref="ProductValidator"/> class.
/// </summary>
public class ProductValidatorTests
{
    private readonly ProductValidator _validator;

    public ProductValidatorTests()
    {
        _validator = new ProductValidator();
    }

    [Fact(DisplayName = "Given valid product When validating Then validation succeeds")]
    public void Validate_ValidProduct_ReturnsTrue()
    {
        // Given
        var product = new Product
        {
            Title = "Test Product",
            Description = "A test product",
            Price = 99.99m,
            Category = "Electronics",
            Image = "https://example.com/image.jpg",
            Rating = new Rating { Rate = 4.5m, Count = 10 }
        };

        // When
        var result = _validator.Validate(product);

        // Then
        result.IsValid.Should().BeTrue();
    }

    [Theory(DisplayName = "Given product with empty title When validating Then validation fails")]
    [InlineData("")]
    [InlineData(null)]
    public void Validate_EmptyTitle_ReturnsFalse(string title)
    {
        // Given
        var product = new Product
        {
            Title = title,
            Price = 99.99m,
            Category = "Electronics",
            Image = "https://example.com/image.jpg"
        };

        // When
        var result = _validator.Validate(product);

        // Then
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(Product.Title));
    }

    [Fact(DisplayName = "Given product with title too long When validating Then validation fails")]
    public void Validate_TitleTooLong_ReturnsFalse()
    {
        // Given
        var product = new Product
        {
            Title = new string('A', 101),
            Price = 99.99m,
            Category = "Electronics",
            Image = "https://example.com/image.jpg"
        };

        // When
        var result = _validator.Validate(product);

        // Then
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(Product.Title));
    }

    [Theory(DisplayName = "Given product with invalid price When validating Then validation fails")]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-100)]
    public void Validate_InvalidPrice_ReturnsFalse(decimal price)
    {
        // Given
        var product = new Product
        {
            Title = "Test Product",
            Price = price,
            Category = "Electronics",
            Image = "https://example.com/image.jpg"
        };

        // When
        var result = _validator.Validate(product);

        // Then
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(Product.Price));
    }

    [Theory(DisplayName = "Given product with empty category When validating Then validation fails")]
    [InlineData("")]
    [InlineData(null)]
    public void Validate_EmptyCategory_ReturnsFalse(string category)
    {
        // Given
        var product = new Product
        {
            Title = "Test Product",
            Price = 99.99m,
            Category = category,
            Image = "https://example.com/image.jpg"
        };

        // When
        var result = _validator.Validate(product);

        // Then
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(Product.Category));
    }

    [Theory(DisplayName = "Given product with invalid image URL When validating Then validation fails")]
    [InlineData("")]
    [InlineData(null)]
    [InlineData("not-a-valid-url")]
    [InlineData("ftp://example.com")]
    public void Validate_InvalidImageUrl_ReturnsFalse(string imageUrl)
    {
        // Given
        var product = new Product
        {
            Title = "Test Product",
            Price = 99.99m,
            Category = "Electronics",
            Image = imageUrl
        };

        // When
        var result = _validator.Validate(product);

        // Then
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(Product.Image));
    }

    [Theory(DisplayName = "Given product with invalid rating rate When validating Then validation fails")]
    [InlineData(-1)]
    [InlineData(6)]
    [InlineData(10)]
    public void Validate_InvalidRatingRate_ReturnsFalse(decimal rate)
    {
        // Given
        var product = new Product
        {
            Title = "Test Product",
            Price = 99.99m,
            Category = "Electronics",
            Image = "https://example.com/image.jpg",
            Rating = new Rating { Rate = rate, Count = 10 }
        };

        // When
        var result = _validator.Validate(product);

        // Then
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Rating.Rate");
    }

    [Fact(DisplayName = "Given product with negative rating count When validating Then validation fails")]
    public void Validate_NegativeRatingCount_ReturnsFalse()
    {
        // Given
        var product = new Product
        {
            Title = "Test Product",
            Price = 99.99m,
            Category = "Electronics",
            Image = "https://example.com/image.jpg",
            Rating = new Rating { Rate = 4.5m, Count = -1 }
        };

        // When
        var result = _validator.Validate(product);

        // Then
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Rating.Count");
    }

    [Theory(DisplayName = "Given valid rating rate When validating Then validation succeeds")]
    [InlineData(0)]
    [InlineData(2.5)]
    [InlineData(5)]
    public void Validate_ValidRatingRate_ReturnsTrue(decimal rate)
    {
        // Given
        var product = new Product
        {
            Title = "Test Product",
            Price = 99.99m,
            Category = "Electronics",
            Image = "https://example.com/image.jpg",
            Rating = new Rating { Rate = rate, Count = 10 }
        };

        // When
        var result = _validator.Validate(product);

        // Then
        result.IsValid.Should().BeTrue();
    }
}
