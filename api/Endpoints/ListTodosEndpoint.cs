using FastEndpoints;
using Microsoft.EntityFrameworkCore;

namespace api;

public class ListTodosEndpoint(ApiDbContext db) 
    : EndpointWithoutRequest<List<TodoItem>>
    {
        public override void Configure()
        {
            Get("/api/todos");
            AllowAnonymous();
        }

        public override async Task HandleAsync(CancellationToken ct)
        {
            var todos = await db.Todos.ToListAsync(ct);
            await Send.OkAsync(todos, cancellation: ct);
        }
    }
