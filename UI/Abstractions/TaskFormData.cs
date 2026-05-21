using System;
using TaskHub.Models;

namespace TaskHub.UI.Abstractions
{
    /// Данные, которые пользователь ввёл в форме задачи.
    public record TaskFormData(
        string    Title,
        string    Description,
        Priority  Priority,
        TaskStatus Status,
        DateTime  Deadline
    );
}
