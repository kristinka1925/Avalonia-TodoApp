using CommunityToolkit.Mvvm.ComponentModel;
using System;

namespace TodoApp.Models
{
    // Этот класс описывает одну задачу
    public partial class TodoItem : ObservableObject
    {
        [ObservableProperty]
        private int _id;

        [ObservableProperty]
        private string _title = "";

        [ObservableProperty]
        private bool _isCompleted;

        [ObservableProperty]
        private DateTime _createdAt;
    }
}