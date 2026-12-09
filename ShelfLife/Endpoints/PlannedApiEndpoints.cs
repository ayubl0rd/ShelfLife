using ShelfLife.Data;

namespace ShelfLife.Endpoints;

// Skeleton of the custom REST APIs in report section 1.5 (Gantt chart: Weeks 10 to 12).
// The routes and their access rules exist now, but every one answers
// "501 Not Implemented" until it is built.
public static class PlannedApiEndpoints
{
    public static void MapPlannedApiEndpoints(this IEndpointRouteBuilder app)
    {
        var api = app.MapGroup("/api");

        // Search, filter, sort and page books (anyone).
        api.MapGet("/books/search", NotBuiltYet);

        // Add stock to a book copy (Admin only).
        api.MapPost("/listings/{id:int}/restock", NotBuiltYet)
           .RequireAuthorization(policy => policy.RequireRole(AppRoles.Admin));

        // Turn the logged-in customer's bag into an order.
        api.MapPost("/orders/checkout", NotBuiltYet)
           .RequireAuthorization();

        // Change an order's status using the status rules (Admin only).
        api.MapPatch("/orders/{id:int}/status", NotBuiltYet)
           .RequireAuthorization(policy => policy.RequireRole(AppRoles.Admin));

        // Add a review from a customer who received the book.
        api.MapPost("/books/{id:int}/reviews", NotBuiltYet)
           .RequireAuthorization();
    }

    private static IResult NotBuiltYet() =>
        Results.Problem(
            title: "Not built yet",
            detail: "This REST API is planned for Weeks 10 to 12 of the ShelfLife project.",
            statusCode: StatusCodes.Status501NotImplemented);
}
