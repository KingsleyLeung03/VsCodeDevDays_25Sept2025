using FastEndpoints;
using Microsoft.EntityFrameworkCore;

namespace api;

public class ListTodosEndpoint(ApiDbContext db)
    : EndpointWithoutRequest<List<TodoItem>>
{
    public override void Configure()
    {
        Get("/api/todos");
        Description(b => b
            .WithTags("Todos")
            .Produces<List<TodoItem>>(200)
            .WithSummary("Lists all Todo items")
            .WithDescription("Lists all Todo items")
        );
        AllowAnonymous();
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        var todos = await db.Todos.ToListAsync(ct);
        await Send.OkAsync(todos, cancellation: ct);
    }
}
