using System.Collections.Generic;
using Npgsql;
using prakt.Models;
using TodoApp.Models;

namespace prakt.Services;

public class PostgresDataService : IDataService
{
    private readonly string _connectionString = "Host=localhost;Port=5432;Database=todo_db;Username=postgres;Password=root";

    public List<TodoItem> GetAllTasks()
    {
        var tasks = new List<TodoItem>();
        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();

        using var cmd = new NpgsqlCommand("SELECT id, title, is_completed, created_at FROM public.tasks ORDER BY id DESC", conn);
        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            tasks.Add(new TodoItem
            {
                Id = reader.GetInt32(0),
                Title = reader.GetString(1),
                IsCompleted = reader.GetBoolean(2),
                CreatedAt = reader.GetDateTime(3)
            });
        }
        return tasks;
    }

    public void AddTask(TodoItem task)
    {
        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();
        var sql = "INSERT INTO public.tasks (title, is_completed) VALUES (@title, @is_completed)";
        using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@title", task.Title);
        cmd.Parameters.AddWithValue("@is_completed", task.IsCompleted);
        cmd.ExecuteNonQuery();
    }

    public void UpdateTask(TodoItem task)
    {
        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();
        var sql = "UPDATE public.tasks SET title = @title, is_completed = @is_completed WHERE id = @id";
        using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@title", task.Title);
        cmd.Parameters.AddWithValue("@is_completed", task.IsCompleted);
        cmd.Parameters.AddWithValue("@id", task.Id);
        cmd.ExecuteNonQuery();
    }

    public void DeleteTask(int id)
    {
        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();
        var sql = "DELETE FROM public.tasks WHERE id = @id";
        using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }
}