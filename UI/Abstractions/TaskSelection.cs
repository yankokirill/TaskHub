using TaskHub.Models;

namespace TaskHub.UI.Abstractions
{
    public enum UiAction { Edit, Delete }

    public record TaskSelection(UiAction Action, TaskItem Task);
}
