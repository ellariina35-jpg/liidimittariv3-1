using Bunit;
using Bunit.TestDoubles;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Extensions.DependencyInjection;

namespace MiniCRMTests;

public class BlazorComponentTests : BunitContext
{
    [Fact]
    public void AuthorizeView_HidesProtectedContent_WhenUserIsNotAuthenticated()
    {
        // Arrange: Simulate an unauthenticated visitor
        var auth = this.AddAuthorization();
        auth.SetNotAuthorized();

        // Act: Render an AuthorizeView (or replace with one of your app's .razor components)
        var cut = Render<AuthorizeView>(parameters => parameters
            .Add(p => p.Authorized, context => builder => builder.AddContent(0, "Protected CRM Data"))
            .Add(p => p.NotAuthorized, context => builder => builder.AddContent(0, "Access Denied"))
        );

        // Assert
        Assert.Contains("Access Denied", cut.Markup);
        Assert.DoesNotContain("Protected CRM Data", cut.Markup);
    }

    [Fact]
    public void AuthorizeView_ShowsProtectedContent_WhenEntraUserIsAuthenticated()
    {
        // Arrange: Simulate a signed-in Microsoft Entra ID user
        var auth = this.AddAuthorization();
        auth.SetAuthorized("testuser@example.com");

        // Act
        var cut = Render<AuthorizeView>(parameters => parameters
            .Add(p => p.Authorized, context => builder => builder.AddContent(0, $"Welcome {context.User.Identity?.Name}"))
            .Add(p => p.NotAuthorized, context => builder => builder.AddContent(0, "Access Denied"))
        );

        // Assert
        Assert.Contains("Welcome testuser@example.com", cut.Markup);
    }
}