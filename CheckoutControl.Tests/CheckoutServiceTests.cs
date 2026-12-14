using CheckoutControl.Core;
using Moq;
using NUnit.Framework;

namespace CheckoutControl.Tests;

[TestFixture]
public class CheckoutServiceTests
{
    // Един примерен тест. НЕ го изтривайте.
    [Test]
    public void IsFreeDelivery_Amount150_ReturnsTrue()
    {
        // Arrange
        var discountMock = new Mock<IDiscountService>();
        var checkout = new CheckoutService(discountMock.Object);

        // Act
        bool actual = checkout.IsFreeDelivery(150m);

        // Assert
        Assert.That(actual, Is.True);
    }

    // ТУК ДОБАВЕТЕ СВОИТЕ ТЕСТОВЕ.

    // 1) [TestCase] за 99, 100 и 101

    [TestCase(99, false)]
    [TestCase(100, true)]
    [TestCase(101, true)]
    public void IsFreeDelivery_BoundaryValues_ReturnsExpected(decimal amount, bool expected)
    {
        var discountMock = new Mock<IDiscountService>();
        var checkout = new CheckoutService(discountMock.Object);

        bool actual = checkout.IsFreeDelivery(amount);

        Assert.That(actual, Is.EqualTo(expected));
    }

    // 2) Assert.Throws при отрицателна сума
    [Test]
    public void IsFreeDelivery_NegativeAmount_ThrowsException()
    {
        var discountMock = new Mock<IDiscountService>();
        var checkout = new CheckoutService(discountMock.Object);

        Assert.Throws<ArgumentOutOfRangeException>(() => checkout.IsFreeDelivery(-1m));

    }

    // 3) Setup / Returns + Assert.That за промокод SAVE10

    [Test]
    public void CalculateFinalPrice_ValidPromoCode_ReturnsDiscountedPrice()
    {
        var discountMock = new Mock<IDiscountService>();

        discountMock.Setup(discountMock => discountMock.GetDiscount("SAVE10")).Returns(10m);

        var checkout = new CheckoutService(discountMock.Object);

        decimal result = checkout.CalculateFinalPrice(80m, "SAVE10");

        Assert.That(result, Is.EqualTo(70m));

        // 4) Verify / Times.Once за SAVE10

        discountMock.Verify(discountMock => discountMock.GetDiscount("SAVE10"), Times.Once());

    }



    // 5) Verify / Times.Never за празен промокод
    [Test]
    public void CalculateFinalPrice_EmptyPromoCode_DoesNotCallGetDiscount()
    {
        var mock = new Mock<IDiscountService>();

        var checkout = new CheckoutService(mock.Object);

        var result = checkout.CalculateFinalPrice(80m, "");

        Assert.That(result, Is.EqualTo(80m));

        mock.Verify(x => x.GetDiscount(It.IsAny<string>()), Times.Never());
    }



}
