using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Avalonia;
using Avalonia.Styling;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using prakt.Models;
using prakt.Services;
using TodoApp.Models;

namespace prakt.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly IDataService _dataService;

    [ObservableProperty]
    private string _newTaskText = "";

    [ObservableProperty]
    private int _selectedFilterIndex = 0;

    // Отслеживает текущую тему (true = темная)
    [ObservableProperty]
    private bool _isDarkTheme;

    public ObservableCollection<TodoItem> AllTasks { get; } = new();
    public ObservableCollection<TodoItem> DisplayedTasks { get; } = new();

    public MainWindowViewModel(IDataService dataService)
    {
        _dataService = dataService;
        
        // Проверяем текущую тему при запуске
        var app = (App)Application.Current!;
        IsDarkTheme = app.ActualThemeVariant == ThemeVariant.Dark;

        LoadTasks();
    }

    // Команда переключения темы
    [RelayCommand]
    private void ToggleTheme()
    {
        IsDarkTheme = !IsDarkTheme;
        
        var app = (App)Application.Current!;
        app.RequestedThemeVariant = IsDarkTheme ? ThemeVariant.Dark : ThemeVariant.Light;
    }

    partial void OnNewTaskTextChanged(string value) => AddTaskCommand.NotifyCanExecuteChanged();
    partial void OnSelectedFilterIndexChanged(int value) => ApplyFilter();

    [RelayCommand(CanExecute = nameof(CanAddTask))]
    private void AddTask()
    {
        if (string.IsNullOrWhiteSpace(NewTaskText)) return;

        var newTask = new TodoItem
        {
            Title = NewTaskText.Trim(),
            IsCompleted = false,
            CreatedAt = DateTime.Now
        };

        _dataService.AddTask(newTask);
        NewTaskText = string.Empty;
        LoadTasks();
    }

    private bool CanAddTask() => !string.IsNullOrWhiteSpace(NewTaskText);

    [RelayCommand]
    private void DeleteTask(TodoItem? item)
    {
        if (item == null) return;
        _dataService.DeleteTask(item.Id);
        AllTasks.Remove(item);
        ApplyFilter();
    }

    [RelayCommand]
    private void ToggleComplete(TodoItem? item)
    {
        if (item == null) return;
        item.IsCompleted = !item.IsCompleted;
        _dataService.UpdateTask(item);
        ApplyFilter();
    }

    private void LoadTasks()
    {
        AllTasks.Clear();
        var dbTasks = _dataService.GetAllTasks();
        foreach (var task in dbTasks) AllTasks.Add(task);
        ApplyFilter();
    }

    private void ApplyFilter()
    {
        DisplayedTasks.Clear();
        IEnumerable<TodoItem> filtered = AllTasks;

        switch (SelectedFilterIndex)
        {
            case 1: filtered = AllTasks.Where(t => !t.IsCompleted); break;
            case 2: filtered = AllTasks.Where(t => t.IsCompleted); break;
        }

        foreach (var task in filtered) DisplayedTasks.Add(task);
    }
}