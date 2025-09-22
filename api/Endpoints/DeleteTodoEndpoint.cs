using FastEndpoints;
using Microsoft.EntityFrameworkCore;

namespace api;

public class DeleteTodoEndpoint(ApiDbContext db) : Endpoint<TodoItem>
{
    public override void Configure()
    {
        Delete("/api/todos");
        Description(b => b
            .WithTags("Todos")
            .Produces(204)
            .Produces(404)
            .WithSummary("Deletes a Todo item by ID")
            .WithDescription("Deletes a Todo item by ID")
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

        db.Todos.Remove(existingTodo);
        await db.SaveChangesAsync(ct);
        await Send.NoContentAsync(cancellation: ct);
    }
}