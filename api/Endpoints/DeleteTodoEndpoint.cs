using FastEndpoints;
using Microsoft.EntityFrameworkCore;

namespace api;

public class DeleteTodoEndpoint(ApiDbContext db) : EndpointWithoutRequest
    {
        public override void Configure()
        {
            Delete("/api/todos/{id:int}");
            AllowAnonymous();
        }

        public override async Task HandleAsync(CancellationToken ct)
        {
            var id = Route<int>("id");
            var existingTodo = await db.Todos.FirstOrDefaultAsync(t => t.Id == id, ct);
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