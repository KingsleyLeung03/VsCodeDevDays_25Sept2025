using FastEndpoints;
using Microsoft.EntityFrameworkCore;

namespace api;

public class UpdateTodoEndpoint(ApiDbContext db) : Endpoint<TodoItem>
{
    public override void Configure()
    {
        Put("/api/todos");
        Description(b => b
            .WithTags("Todos")
            .Produces(204)
            .Produces(400)
            .Produces(404)
            .WithSummary("Updates a Todo item by ID")
            .WithDescription("Updates a Todo item by ID")
        );
        AllowAnonymous();
    }

    public override async Task HandleAsync(TodoItem request, CancellationToken ct)
    {
        var existingTodo = await db.Todos.FirstOrDefaultAsync(t => t.Id == request.Id, ct);
        if (existingTodo == null)
        {
            await Send.NotFoundAsync(cancellation: ct);
            return;
        }

        existingTodo.Name = request.Name;
        existingTodo.CompletedAt = request.CompletedAt;

        await db.SaveChangesAsync(ct);
        await Send.NoContentAsync(cancellation: ct);
    }
}
