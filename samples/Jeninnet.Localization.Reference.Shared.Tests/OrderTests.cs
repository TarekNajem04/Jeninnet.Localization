//
// Copyright (c) Jeninnet.
// Part of the Jeninnet Platform.
// Repository: https://github.com/TarekNajem04/Jeninnet.Localization
// Licensed under the MIT License.
//

using Jeninnet.Assertions;

namespace Jeninnet.Localization.Reference.Shared.Tests;

/// <summary>
/// Contains the order tests.
/// </summary>
[TestClass]
public sealed class OrderTests {
    /// <summary>
    /// Verifies that place order creates order with deterministic shape.
    /// </summary>
    [TestMethod]
    public void PlaceOrder_CreatesOrderWithDeterministicShape() {
        var request = new CreateOrderRequest { BookId = "book-001", Quantity = 2 };

        var result = OrderService.PlaceOrder(request);

        result.Succeeded.Should().BeTrue();
        result.Order.Should().NotBeNull();
        result.Order!.Id.Should().MatchRegex("^ORD-\\d{4}$");
        result.Order.Items.Should().HaveCount(1);
        var item = result.Order.Items[0];
        item.BookId.Should().Be("book-001");
        item.TitleKey.Should().Be(ReferenceKeys.BOOK_PROPHET_TITLE);
        item.Author.Should().Be("Kahlil Gibran");
        item.Quantity.Should().Be(2);
        item.UnitPrice.Should().Be(19.99m);
        item.LineTotal.Should().Be(39.98m);
        result.Order.Total.Should().Be(39.98m);
    }

    /// <summary>
    /// Verifies that place order generates monotonically increasing ids.
    /// </summary>
    [TestMethod]
    public void PlaceOrder_GeneratesMonotonicallyIncreasingIds() {
        var first = OrderService.PlaceOrder(new CreateOrderRequest { BookId = "book-002", Quantity = 1 });
        var second = OrderService.PlaceOrder(new CreateOrderRequest { BookId = "book-002", Quantity = 1 });

        (first.Succeeded && second.Succeeded).Should().BeTrue();
        var firstNumber = int.Parse(first.Order!.Id["ORD-".Length..], CultureInfo.InvariantCulture);
        var secondNumber = int.Parse(second.Order!.Id["ORD-".Length..], CultureInfo.InvariantCulture);
        secondNumber.Should().Be(firstNumber + 1);
    }

    /// <summary>
    /// Verifies that place order returns book not found key for unknown book.
    /// </summary>
    [TestMethod]
    public void PlaceOrder_ReturnsBookNotFoundKeyForUnknownBook() {
        var result = OrderService.PlaceOrder(new CreateOrderRequest { BookId = "book-999", Quantity = 1 });

        result.Succeeded.Should().BeFalse();
        result.Order.Should().BeNull();
        result.ErrorMessageKey.Should().Be(ReferenceKeys.BOOK_NOT_FOUND_VALIDATION);
        result.ErrorMessageArguments.ToArray().Should().Equal(["book-999"]);
    }

    /// <summary>
    /// Verifies that place order returns quantity range key for out of bounds quantity.
    /// </summary>
    /// <param name="quantity">The quantity.</param>
    [TestMethod]
    [DataRow(0)]
    [DataRow(-5)]
    [DataRow(100)]
    public void PlaceOrder_ReturnsQuantityRangeKeyForOutOfBoundsQuantity(int quantity) {
        var result = OrderService.PlaceOrder(new CreateOrderRequest { BookId = "book-001", Quantity = quantity });

        result.Succeeded.Should().BeFalse();
        result.ErrorMessageKey.Should().Be(ReferenceKeys.QUANTITY_RANGE_VALIDATION);
    }

    /// <summary>
    /// Verifies that place order accepts boundary quantities.
    /// </summary>
    /// <param name="quantity">The quantity.</param>
    [TestMethod]
    [DataRow(OrderLimits.MIN_QUANTITY)]
    [DataRow(OrderLimits.MAX_QUANTITY)]
    public void PlaceOrder_AcceptsBoundaryQuantities(int quantity) {
        var result = OrderService.PlaceOrder(new CreateOrderRequest { BookId = "book-003", Quantity = quantity });

        result.Succeeded.Should().BeTrue();
        result.Order!.Items[0].Quantity.Should().Be(quantity);
    }

    /// <summary>
    /// Verifies that create order request applies localized validation attributes.
    /// </summary>
    [TestMethod]
    public void CreateOrderRequest_AppliesLocalizedValidationAttributes() {
        var bookIdProperty = typeof(CreateOrderRequest).GetProperty(nameof(CreateOrderRequest.BookId))!;
        bookIdProperty.GetCustomAttribute<LocalizedRequiredAttribute>().Should().NotBeNull();

        var quantityProperty = typeof(CreateOrderRequest).GetProperty(nameof(CreateOrderRequest.Quantity))!;
        var range = quantityProperty.GetCustomAttribute<LocalizedRangeAttribute>();
        range.Should().NotBeNull();
        range!.LocalizationKey.Should().Be(ReferenceKeys.QUANTITY_RANGE_VALIDATION);
        ((int)range.Minimum).Should().Be(OrderLimits.MIN_QUANTITY);
        range.Maximum.Should().Be(OrderLimits.MAX_QUANTITY);
    }
}
