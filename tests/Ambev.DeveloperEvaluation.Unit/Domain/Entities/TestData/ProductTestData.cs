using Ambev.DeveloperEvaluation.Domain.Entities;
using Bogus;

namespace Ambev.DeveloperEvaluation.Unit.Domain.Entities.TestData;

/// <summary>
/// Provides methods for generating test data for Product entity tests.
/// </summary>
public static class ProductTestData
{
    private static readonly Faker<Product> productFaker = new Faker<Product>()
        .RuleFor(p => p.Id, f => Guid.NewGuid())
        .RuleFor(p => p.Title, f => f.Commerce.ProductName())
        .RuleFor(p => p.Description, f => f.Commerce.ProductDescription())
        .RuleFor(p => p.Price, f => f.Random.Decimal(1, 1000))
        .RuleFor(p => p.Category, f => f.Commerce.Categories(1)[0])
        .RuleFor(p => p.Image, f => f.Image.PicsumUrl())
        .RuleFor(p => p.Rating, f => new Rating
        {
            Rate = f.Random.Decimal(1, 5),
            Count = f.Random.Int(1, 100)
        })
        .RuleFor(p => p.CreatedAt, f => f.Date.Past());

    /// <summary>
    /// Generates a valid Product entity.
    /// </summary>
    /// <returns>A valid Product entity.</returns>
    public static Product GenerateValidProduct()
    {
        return productFaker.Generate();
    }

    /// <summary>
    /// Generates a product with invalid title (empty).
    /// </summary>
    /// <returns>A Product with invalid title.</returns>
    public static Product GenerateProductWithInvalidTitle()
    {
        var product = GenerateValidProduct();
        product.Title = string.Empty;
        return product;
    }

    /// <summary>
    /// Generates a product with invalid price (negative).
    /// </summary>
    /// <returns>A Product with invalid price.</returns>
    public static Product GenerateProductWithInvalidPrice()
    {
        var product = GenerateValidProduct();
        product.Price = -10;
        return product;
    }

    /// <summary>
    /// Generates a product with invalid category (empty).
    /// </summary>
    /// <returns>A Product with invalid category.</returns>
    public static Product GenerateProductWithInvalidCategory()
    {
        var product = GenerateValidProduct();
        product.Category = string.Empty;
        return product;
    }
}
