using FastEndpoints;

namespace api;

public class CreateTodoEndpoint(ApiDbContext db) : Endpoint<TodoItem>
{
    public override void Configure()
    {
        Post("/api/todos");
        Description(b => b
            .WithTags("Todos")
            .Produces<TodoItem>(201)
            .Produces(400)
            .WithSummary("Creates a new Todo item")
            .WithDescription("Creates a new Todo item")
        );
        AllowAnonymous();
    }

    public override async Task HandleAsync(TodoItem request, CancellationToken ct)
    {
        db.Todos.Add(request);
        await db.SaveChangesAsync(ct);
        await Send.CreatedAtAsync($"/api/todos/{request.Id}", request, cancellation: ct);
    }
}
