using FastEndpoints;

namespace api;

public class UpdateTodoEndpoint(ApiDbContext db) : Endpoint<TodoItem>
    {
        public override void Configure()
        {
            Put("/api/todos/{id:int}");
            AllowAnonymous();
        }

        public override async Task HandleAsync(TodoItem request, CancellationToken ct)
        {
            var existingTodo = await db.Todos.FindAsync(new object[] { request.Id }, ct);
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
