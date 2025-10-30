using Ambev.DeveloperEvaluation.Application.Products.GetAllProducts;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using FluentAssertions;
using NSubstitute;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Application;

/// <summary>
/// Contains unit tests for the <see cref="GetAllProductsHandler"/> class.
/// </summary>
public class GetAllProductsHandlerTests
{
    private readonly IProductRepository _productRepository;
    private readonly GetAllProductsHandler _handler;

    public GetAllProductsHandlerTests()
    {
        _productRepository = Substitute.For<IProductRepository>();
        _handler = new GetAllProductsHandler(_productRepository);
    }

    [Fact(DisplayName = "Given valid request When getting all products Then returns product list")]
    public async Task Handle_ValidRequest_ReturnsProductList()
    {
        // Given
        var command = new GetAllProductsCommand { Page = 1, Size = 10, Order = "asc" };
        var products = new List<Product>
        {
            new Product { Id = Guid.NewGuid(), Title = "Product 1", Price = 10 },
            new Product { Id = Guid.NewGuid(), Title = "Product 2", Price = 20 }
        };

        _productRepository.GetAllAsync(command.Page, command.Size, command.Order, Arg.Any<CancellationToken>())
            .Returns(products);

        // When
        var result = await _handler.Handle(command, CancellationToken.None);

        // Then
        result.Should().NotBeNull();
        result.Should().HaveCount(2);
        await _productRepository.Received(1).GetAllAsync(command.Page, command.Size, command.Order, Arg.Any<CancellationToken>());
    }

    [Fact(DisplayName = "Given valid request When no products exist Then returns empty list")]
    public async Task Handle_NoProducts_ReturnsEmptyList()
    {
        // Given
        var command = new GetAllProductsCommand { Page = 1, Size = 10, Order = "asc" };
        _productRepository.GetAllAsync(command.Page, command.Size, command.Order, Arg.Any<CancellationToken>())
            .Returns(new List<Product>());

        // When
        var result = await _handler.Handle(command, CancellationToken.None);

        // Then
        result.Should().NotBeNull();
        result.Should().BeEmpty();
    }

    [Fact(DisplayName = "Given invalid page number When getting products Then throws validation exception")]
    public async Task Handle_InvalidPage_ThrowsValidationException()
    {
        // Given
        var command = new GetAllProductsCommand { Page = 0, Size = 10, Order = "asc" };

        // When
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Then
        await act.Should().ThrowAsync<FluentValidation.ValidationException>();
    }
}
