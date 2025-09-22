using FastEndpoints;

namespace api;

public class CreateTodoEndpoint(ApiDbContext db) : Endpoint<TodoItem>
    {
        public override void Configure()
        {
            Post("/api/todos");
            AllowAnonymous();
        }

        public override async Task HandleAsync(TodoItem request, CancellationToken ct)
        {
            db.Todos.Add(request);
            await db.SaveChangesAsync(ct);
            await Send.CreatedAtAsync($"/api/todos/{request.Id}", request, cancellation: ct);
        }
    }
