using System;
using System.Collections.Generic;

namespace prakt.Models;

public partial class Task
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public bool? IsCompleted { get; set; }

    public DateTime? CreatedAt { get; set; }
}
