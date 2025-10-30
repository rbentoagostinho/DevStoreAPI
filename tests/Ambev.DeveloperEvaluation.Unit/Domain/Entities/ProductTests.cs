using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Unit.Domain.Entities.TestData;
using FluentAssertions;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Domain.Entities;

/// <summary>
/// Contains unit tests for the <see cref="Product"/> entity.
/// </summary>
public class ProductTests
{
    [Fact(DisplayName = "Given valid product data When creating product Then product is created successfully")]
    public void Product_ValidData_CreatesSuccessfully()
    {
        // Given / When
        var product = ProductTestData.GenerateValidProduct();

        // Then
        product.Should().NotBeNull();
        product.Id.Should().NotBeEmpty();
        product.Title.Should().NotBeNullOrEmpty();
        product.Price.Should().BeGreaterThan(0);
        product.CreatedAt.Should().NotBe(default(DateTime));
    }

    [Fact(DisplayName = "Given valid product When validating Then validation succeeds")]
    public void Product_ValidData_ValidationSucceeds()
    {
        // Given
        var product = ProductTestData.GenerateValidProduct();

        // When
        var validationResult = product.Validate();

        // Then
        validationResult.Should().NotBeNull();
        validationResult.IsValid.Should().BeTrue();
    }

    [Fact(DisplayName = "Given product with empty title When validating Then validation fails")]
    public void Product_EmptyTitle_ValidationFails()
    {
        // Given
        var product = ProductTestData.GenerateProductWithInvalidTitle();

        // When
        var validationResult = product.Validate();

        // Then
        validationResult.Should().NotBeNull();
        validationResult.IsValid.Should().BeFalse();
        validationResult.Errors.Should().Contain(e => e.Detail.Contains("Title"));
    }

    [Fact(DisplayName = "Given product with negative price When validating Then validation fails")]
    public void Product_NegativePrice_ValidationFails()
    {
        // Given
        var product = ProductTestData.GenerateProductWithInvalidPrice();

        // When
        var validationResult = product.Validate();

        // Then
        validationResult.Should().NotBeNull();
        validationResult.IsValid.Should().BeFalse();
        validationResult.Errors.Should().Contain(e => e.Detail.Contains("Price"));
    }

    [Fact(DisplayName = "Given product with empty category When validating Then validation fails")]
    public void Product_EmptyCategory_ValidationFails()
    {
        // Given
        var product = ProductTestData.GenerateProductWithInvalidCategory();

        // When
        var validationResult = product.Validate();

        // Then
        validationResult.Should().NotBeNull();
        validationResult.IsValid.Should().BeFalse();
        validationResult.Errors.Should().Contain(e => e.Detail.Contains("Category"));
    }

    [Fact(DisplayName = "Given product When created Then CreatedAt is set to current UTC time")]
    public void Product_WhenCreated_CreatedAtIsSet()
    {
        // Given
        var beforeCreation = DateTime.UtcNow;

        // When
        var product = new Product
        {
            Title = "Test Product",
            Price = 100,
            Category = "Electronics"
        };

        var afterCreation = DateTime.UtcNow;

        // Then
        product.CreatedAt.Should().BeOnOrAfter(beforeCreation);
        product.CreatedAt.Should().BeOnOrBefore(afterCreation);
    }

    [Fact(DisplayName = "Given product When rating is set Then rating is stored correctly")]
    public void Product_SetRating_RatingIsStoredCorrectly()
    {
        // Given
        var product = ProductTestData.GenerateValidProduct();
        var rating = new Rating
        {
            Rate = 4.5m,
            Count = 10
        };

        // When
        product.Rating = rating;

        // Then
        product.Rating.Should().NotBeNull();
        product.Rating.Rate.Should().Be(4.5m);
        product.Rating.Count.Should().Be(10);
    }

    [Fact(DisplayName = "Given product When UpdatedAt is set Then UpdatedAt is stored correctly")]
    public void Product_SetUpdatedAt_UpdatedAtIsStoredCorrectly()
    {
        // Given
        var product = ProductTestData.GenerateValidProduct();
        var updateTime = DateTime.UtcNow;

        // When
        product.UpdatedAt = updateTime;

        // Then
        product.UpdatedAt.Should().NotBeNull();
        product.UpdatedAt.Should().Be(updateTime);
    }

    [Fact(DisplayName = "Given new product When UpdatedAt is not set Then UpdatedAt is null")]
    public void Product_NewProduct_UpdatedAtIsNull()
    {
        // Given / When
        var product = new Product
        {
            Title = "Test Product",
            Price = 100,
            Category = "Electronics"
        };

        // Then
        product.UpdatedAt.Should().BeNull();
    }
}
