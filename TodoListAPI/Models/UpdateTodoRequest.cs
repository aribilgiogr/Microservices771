namespace TodoListAPI.Models;

public sealed record UpdateTodoRequest(int Id, string Title, bool IsCompleted);
