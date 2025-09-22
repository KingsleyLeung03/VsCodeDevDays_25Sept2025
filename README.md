# VsCodeDevDays_25Sept2025

## Steps
- `ls -alrt`
- `dotnet --version`
- `ng version`

### Creating Todo API
- `dotnet new webapi -n api`
- `cd api`
- `dotnet new gitignore`
- comment out `app.UseHttpsRedirection();` `from Program.cs`

- run `dotnet new class -o Models -n TodoItem` to create model, then update `TodoItem` to the following
    ```csharp
    public class TodoItem
    {
        public long Id { get; set; }
        public string? Name { get; set; }
        public DateTimeOffset? CompletedAt { get; set; }
    }
    ```
- run `dotnet add package Microsoft.EntityFrameworkCore` to add EF Core to project
- run `dotnet add package Microsoft.EntityFrameworkCore.InMemory` to use EF with In Memory DB

- run `dotnet new class -n ApiDbContext` to create db context and update it to be
    ```csharp
    public class ApiDbContext: DbContext
    {
        public ApiDbContext(DbContextOptions<ApiDbContext> options) : base(options) { }

        public DbSet<TodoItem> Todos { get; set; }
    }
    ```
- run `dotnet add package FastEndpoints` to add fast endpoints
- update `Program.cs` to be the following
    ```csharp
    using api;
    using FastEndpoints;
    using Microsoft.EntityFrameworkCore;

    var builder = WebApplication.CreateBuilder(args);
    builder.Services.AddOpenApi();
    builder.Services.AddFastEndpoints();
    builder.Services.AddDbContext<ApiDbContext>(options =>
        options.UseInMemoryDatabase("TodoApiDB"));

    var app = builder.Build();
    if (app.Environment.IsDevelopment())
    {
        app.MapOpenApi();
    }
    app.MapFastEndpoints();
    app.Run();
    ```

- run `dotnet new class -o Endpoints -n ListTodosEndpoint` for List endpoint
    ```csharp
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
    ```

- run `dotnet new class -o Endpoints -n CreateTodoEndpoint` for Create endpoint
    ```csharp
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
    ```

- run `dotnet new class -o Endpoints -n UpdateTodoEndpoint` for Update endpoint
    ```csharp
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
    ```

- run `dotnet new class -o Endpoints -n DeleteTodoEndpoint` for Delete endpoints
    ```csharp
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
    ```
- run `dotnet run --urls "http://localhost:5000"` and navigate to [http://localhost:5000/openapi/v1.json](http://localhost:5000/openapi/v1.json) on your computer, you should see open api spec

- open `api.http` file, update with the following code and test APIs
    ```http
    @baseUrl = http://localhost:5000

    ### List all todos
    GET {{baseUrl}}/api/todos
    Accept: application/json

    ### Create a new todo
    POST {{baseUrl}}/api/todos
    Content-Type: application/json
    Accept: application/json

    {
    "name": "Learn FastEndpoints",
    "completedAt": null
    }

    ### Update an existing todo
    PUT {{baseUrl}}/api/todos/1
    Content-Type: application/json
    Accept: application/json

    {
    "name": "Learn FastEndpoints (updated)",
    "completedAt": null
    }

    ### Delete a todo
    DELETE {{baseUrl}}/api/todos/1
    Accept: application/json
    ```


### Creating Angular SPA
- `ng new web` with choosing `NO` to everything and `CSS`
- 

# Dev Container Tips
- devcontainer up --workspace-folder .
- code --folder-uri "vscode-remote://dev-container+<container_id_or_name>/workspace"
- code --folder-uri "vscode-remote://dev-container+vscodedevdays/workspace"
- devcontainer build --workspace-folder . --image-name vscodedevdays
- docker run -d -p 5000:5000 -p 4200:4200 -v $(pwd):/workspaces  --name vscodedevdays vscodedevdays:latest
