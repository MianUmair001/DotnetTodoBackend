using TodoApi.Interfaces;
using TodoApi.Models;

namespace TodoApi.Services
{
    public class TodoService : ITodoService
    {
        private readonly List<TodoItem> _todos;
        private int _nextId = 1;

        public TodoService()
        {
            _todos = new List<TodoItem>();
            InitializeSampleData();
        }

        private void InitializeSampleData()
        {
            _todos.AddRange(new[]
            {
                new TodoItem { 
                    Id = _nextId++, 
                    Title = "Potatoes", 
                    Description = "Buy 1 KG ", 
                    IsCompleted = true,
                    CreatedDate = DateTime.UtcNow.AddDays(-2)
                },
                new TodoItem { 
                    Id = _nextId++, 
                    Title = "tomatoes", 
                    Description = "Onbly buy 0.5 Kg",
                    IsCompleted = true,
                    CreatedDate = DateTime.UtcNow.AddDays(-1)
                },
                new TodoItem { 
                    Id = _nextId++, 
                    Title = "Toblerone", 
                    Description = "Chocolate for Boys",
                    IsCompleted = false,
                    CreatedDate = DateTime.UtcNow
                },
                new TodoItem { 
                    Id = _nextId++, 
                    Title = "Orange Juice", 
                    Description = "Juice for morning",
                    IsCompleted = false,
                    CreatedDate = DateTime.UtcNow.AddHours(-2)
                }
            });
        }

        public Task<IEnumerable<TodoItem>> GetAllTodosAsync()
        {
            return Task.FromResult(_todos.AsEnumerable());
        }

        public Task<TodoItem?> GetTodoByIdAsync(int id)
        {
            var todo = _todos.FirstOrDefault(t => t.Id == id);
            return Task.FromResult(todo);
        }

        public Task<TodoItem> CreateTodoAsync(TodoItem todo)
        {
            todo.Id = _nextId++;
            todo.CreatedDate = DateTime.UtcNow;
            _todos.Add(todo);
            return Task.FromResult(todo);
        }

        public Task<TodoItem?> UpdateTodoAsync(int id, TodoItem updatedTodo)
        {
            var existingTodo = _todos.FirstOrDefault(t => t.Id == id);
            if (existingTodo == null)
                return Task.FromResult<TodoItem?>(null);

            existingTodo.Title = updatedTodo.Title;
            existingTodo.Description = updatedTodo.Description;
            existingTodo.IsCompleted = updatedTodo.IsCompleted;
            existingTodo.DueDate = updatedTodo.DueDate;

            return Task.FromResult<TodoItem?>(existingTodo);
        }

        public Task<bool> DeleteTodoAsync(int id)
        {
            var todo = _todos.FirstOrDefault(t => t.Id == id);
            if (todo == null)
                return Task.FromResult(false);

            _todos.Remove(todo);
            return Task.FromResult(true);
        }
    }
}