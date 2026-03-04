namespace WebViewInterop.TodoApp.Commands;

public record GetTodosCommand;

public record AddTodoCommand(string Title);

public record UpdateTodoCommand(Guid Id, string Title, bool Completed);

public record DeleteTodoCommand(Guid Id);
