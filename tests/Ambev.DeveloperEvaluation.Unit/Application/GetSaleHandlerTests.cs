using Ambev.DeveloperEvaluation.Application.Sales.GetSale;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using AutoMapper;
using FluentAssertions;
using NSubstitute;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Application;

/// <summary>
/// Contains unit tests for the <see cref="GetSaleHandler"/> class.
/// </summary>
public class GetSaleHandlerTests
{
    private readonly ISaleRepository _saleRepository;
    private readonly IMapper _mapper;
    private readonly GetSaleHandler _handler;

    public GetSaleHandlerTests()
    {
        _saleRepository = Substitute.For<ISaleRepository>();
        _mapper = Substitute.For<IMapper>();
        _handler = new GetSaleHandler(_saleRepository, _mapper);
    }

    [Fact(DisplayName = "Given valid sale ID When getting sale Then returns sale details")]
    public async Task Handle_ValidRequest_ReturnsSaleDetails()
    {
        // Given
        var saleId = Guid.NewGuid();
        var command = new GetSaleCommand { Id = saleId };
        var sale = new Sale
        {
            Id = saleId,
            CustomerName = "John Doe",
            BranchName = "Main Branch",
            Items = new List<SaleItem>
            {
                new SaleItem
                {
                    ProductId = Guid.NewGuid(),
                    Quantity = 2,
                    UnitPrice = 50,
                    Discount = 0
                }
            }
        };

        var result = new GetSaleResult
        {
            Id = sale.Id,
            CustomerName = sale.CustomerName,
            BranchName = sale.BranchName
        };

        _saleRepository.GetByIdAsync(saleId).Returns(sale);
        _mapper.Map<GetSaleResult>(sale).Returns(result);

        // When
        var getSaleResult = await _handler.Handle(command, CancellationToken.None);

        // Then
        getSaleResult.Should().NotBeNull();
        getSaleResult.Id.Should().Be(saleId);
        getSaleResult.CustomerName.Should().Be("John Doe");
        await _saleRepository.Received(1).GetByIdAsync(saleId);
    }

    [Fact(DisplayName = "Given invalid sale ID When getting sale Then throws validation exception")]
    public async Task Handle_InvalidRequest_ThrowsValidationException()
    {
        // Given
        var command = new GetSaleCommand { Id = Guid.Empty };

        // When
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Then
        await act.Should().ThrowAsync<FluentValidation.ValidationException>();
    }

    [Fact(DisplayName = "Given non-existent sale ID When getting sale Then returns null")]
    public async Task Handle_SaleNotFound_ReturnsNull()
    {
        // Given
        var saleId = Guid.NewGuid();
        var command = new GetSaleCommand { Id = saleId };
        _saleRepository.GetByIdAsync(saleId).Returns((Sale?)null);

        // When
        var result = await _handler.Handle(command, CancellationToken.None);

        // Then
        result.Should().BeNull();
    }

    [Fact(DisplayName = "Given valid request When handling Then maps sale to result")]
    public async Task Handle_ValidRequest_MapsSaleToResult()
    {
        // Given
        var saleId = Guid.NewGuid();
        var command = new GetSaleCommand { Id = saleId };
        var sale = new Sale
        {
            Id = saleId,
            CustomerName = "John Doe",
            BranchName = "Main Branch"
        };

        _saleRepository.GetByIdAsync(saleId).Returns(sale);
        _mapper.Map<GetSaleResult>(sale).Returns(new GetSaleResult());

        // When
        await _handler.Handle(command, CancellationToken.None);

        // Then
        _mapper.Received(1).Map<GetSaleResult>(Arg.Is<Sale>(s =>
            s.Id == sale.Id &&
            s.CustomerName == sale.CustomerName &&
            s.BranchName == sale.BranchName));
    }
}
