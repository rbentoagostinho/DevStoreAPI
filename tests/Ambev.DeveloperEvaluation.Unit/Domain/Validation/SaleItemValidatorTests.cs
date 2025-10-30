using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Validation;
using FluentAssertions;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Domain.Validation;

/// <summary>
/// Contains unit tests for the <see cref="SaleItemValidator"/> class.
/// </summary>
public class SaleItemValidatorTests
{
    private readonly SaleItemValidator _validator;

    public SaleItemValidatorTests()
    {
        _validator = new SaleItemValidator();
    }

    [Fact(DisplayName = "Given valid sale item When validating Then validation succeeds")]
    public void Validate_ValidSaleItem_ReturnsTrue()
    {
        // Given
        var saleItem = new SaleItem
        {
            ProductId = Guid.NewGuid(),
            Quantity = 5,
            UnitPrice = 100,
            Discount = 50 // 10% discount for 5 items
        };

        // When
        var result = _validator.Validate(saleItem);

        // Then
        result.IsValid.Should().BeTrue();
    }

    [Fact(DisplayName = "Given sale item with empty ProductId When validating Then validation fails")]
    public void Validate_EmptyProductId_ReturnsFalse()
    {
        // Given
        var saleItem = new SaleItem
        {
            ProductId = Guid.Empty,
            Quantity = 5,
            UnitPrice = 100,
            Discount = 0
        };

        // When
        var result = _validator.Validate(saleItem);

        // Then
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(SaleItem.ProductId));
    }

    [Theory(DisplayName = "Given sale item with invalid quantity When validating Then validation fails")]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(21)]
    [InlineData(100)]
    public void Validate_InvalidQuantity_ReturnsFalse(int quantity)
    {
        // Given
        var saleItem = new SaleItem
        {
            ProductId = Guid.NewGuid(),
            Quantity = quantity,
            UnitPrice = 100,
            Discount = 0
        };

        // When
        var result = _validator.Validate(saleItem);

        // Then
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(SaleItem.Quantity));
    }

    [Theory(DisplayName = "Given sale item with invalid unit price When validating Then validation fails")]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-100)]
    public void Validate_InvalidUnitPrice_ReturnsFalse(decimal unitPrice)
    {
        // Given
        var saleItem = new SaleItem
        {
            ProductId = Guid.NewGuid(),
            Quantity = 5,
            UnitPrice = unitPrice,
            Discount = 0
        };

        // When
        var result = _validator.Validate(saleItem);

        // Then
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(SaleItem.UnitPrice));
    }

    [Fact(DisplayName = "Given sale item with discount and less than 4 items When validating Then validation fails")]
    public void Validate_DiscountWithLessThan4Items_ReturnsFalse()
    {
        // Given
        var saleItem = new SaleItem
        {
            ProductId = Guid.NewGuid(),
            Quantity = 3,
            UnitPrice = 100,
            Discount = 10
        };

        // When
        var result = _validator.Validate(saleItem);

        // Then
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.ErrorMessage.Contains("Não é permitido desconto para compras com menos de 4 itens"));
    }

    [Fact(DisplayName = "Given sale item with 4-9 items and 10% discount When validating Then validation succeeds")]
    public void Validate_FourToNineItemsWith10PercentDiscount_ReturnsTrue()
    {
        // Given
        var saleItem = new SaleItem
        {
            ProductId = Guid.NewGuid(),
            Quantity = 5,
            UnitPrice = 100,
            Discount = 50 // 10% of 500
        };

        // When
        var result = _validator.Validate(saleItem);

        // Then
        result.IsValid.Should().BeTrue();
    }

    [Fact(DisplayName = "Given sale item with 10+ items and 20% discount When validating Then validation succeeds")]
    public void Validate_TenOrMoreItemsWith20PercentDiscount_ReturnsTrue()
    {
        // Given
        var saleItem = new SaleItem
        {
            ProductId = Guid.NewGuid(),
            Quantity = 10,
            UnitPrice = 100,
            Discount = 200 // 20% of 1000
        };

        // When
        var result = _validator.Validate(saleItem);

        // Then
        result.IsValid.Should().BeTrue();
    }

    [Fact(DisplayName = "Given sale item with excessive discount When validating Then validation fails")]
    public void Validate_ExcessiveDiscount_ReturnsFalse()
    {
        // Given
        var saleItem = new SaleItem
        {
            ProductId = Guid.NewGuid(),
            Quantity = 5,
            UnitPrice = 100,
            Discount = 100 // More than 10% allowed
        };

        // When
        var result = _validator.Validate(saleItem);

        // Then
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.ErrorMessage.Contains("desconto máximo permitido"));
    }

    [Fact(DisplayName = "Given sale item with no discount and less than 4 items When validating Then validation succeeds")]
    public void Validate_NoDiscountWithLessThan4Items_ReturnsTrue()
    {
        // Given
        var saleItem = new SaleItem
        {
            ProductId = Guid.NewGuid(),
            Quantity = 2,
            UnitPrice = 100,
            Discount = 0
        };

        // When
        var result = _validator.Validate(saleItem);

        // Then
        result.IsValid.Should().BeTrue();
    }

    [Fact(DisplayName = "Given sale item with maximum allowed quantity When validating Then validation succeeds")]
    public void Validate_MaximumQuantity_ReturnsTrue()
    {
        // Given
        var saleItem = new SaleItem
        {
            ProductId = Guid.NewGuid(),
            Quantity = 20,
            UnitPrice = 100,
            Discount = 400 // 20% of 2000
        };

        // When
        var result = _validator.Validate(saleItem);

        // Then
        result.IsValid.Should().BeTrue();
    }
}
