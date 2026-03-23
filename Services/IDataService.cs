using System.Collections.Generic;
using prakt.Models;
using TodoApp.Models;

namespace prakt.Services;

public interface IDataService
{
    List<TodoItem> GetAllTasks();
    void AddTask(TodoItem task);
    void UpdateTask(TodoItem task);
    void DeleteTask(int id);
}