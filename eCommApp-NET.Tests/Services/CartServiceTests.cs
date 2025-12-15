using Xunit;
using eCommApp_NET.Services;
using eCommApp_NET.Models;

namespace eCommApp_NET.Tests.Services;

public class CartServiceTests
{
    [Fact]
    public void CartItems_ShouldBeEmpty_WhenServiceIsCreated()
    {
        // Arrange & Act
        var cartService = new CartService();

        // Assert
        Assert.Empty(cartService.CartItems);
    }
}
