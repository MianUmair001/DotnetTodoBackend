using TodoApi.Models;

namespace TodoApi.Interfaces
{
    public interface ITodoService
    {
        Task<IEnumerable<TodoItem>> GetAllTodosAsync();
        Task<TodoItem?> GetTodoByIdAsync(int id);
        Task<TodoItem> CreateTodoAsync(TodoItem todo);
        Task<TodoItem?> UpdateTodoAsync(int id, TodoItem todo);
        Task<bool> DeleteTodoAsync(int id);
    }
}