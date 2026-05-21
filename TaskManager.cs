using System;
using System.Linq;
using System.Threading.Tasks;
using TaskHub.Core;
using TaskHub.Models;
using TaskHub.Services;
using TaskHub.UI.Abstractions;

namespace TaskHub
{
    public class TaskManager : IDisposable
    {
        private readonly Repository<TaskItem> _repository = new();
        private readonly FileService _fileService = new("tasks.json");
        private readonly DeadlineChecker _deadlineChecker;
        private readonly IUiService _ui;
        private bool _disposed = false;

        private int OverdueCount => _repository.Items.Count(t => t.IsOverdue);

        public TaskManager(IUiService ui)
        {
            _ui = ui ?? throw new ArgumentNullException(nameof(ui));

            _deadlineChecker = new DeadlineChecker(() => _repository.Items, intervalSeconds: 3);

            TaskEvents.OnNotification  += m      => Console.WriteLine($"  · {m}");
            TaskEvents.OnTaskChanged   += (t, a) => Console.WriteLine($"  ▸ {a}: {t.Title}");

            TaskEvents.OnDeadlineMissed += t =>
                _ui.ShowToast($"Дедлайн пропущен: {t.Title}");
        }

        // ── Запуск ───────────────────────────────────────────────────────

        public void Start()
        {
            _deadlineChecker.Start();

            while (true)
            {
                try
                {
                    var choice = _ui.ShowMainMenu(_repository.Count, OverdueCount);

                    switch (choice)
                    {
                        case MenuChoice.CreateTask:  CreateTask();  break;
                        case MenuChoice.ViewTasks:   ViewTasks();   break;
                        case MenuChoice.Statistics:  ShowStatistics(); break;
                        case MenuChoice.Quit:        return;
                    }
                }
                catch (Exception ex)
                {
                    _ui.ShowError(ex.Message);
                }
            }
        }

        public async Task InitializeAsync()
        {
            if (!_fileService.FileExists()) return;

            try
            {
                var tasks = await _fileService.LoadAsync();
                _repository.Clear();
                foreach (var t in tasks) _repository.Add(t);
                _repository.SetNextId(tasks.Count > 0 ? tasks.Max(t => t.Id) + 1 : 1);
            }
            catch (Exception ex)
            {
                TaskEvents.RaiseNotification($"⚠️ не удалось загрузить задачи: {ex.Message}");
            }
        }

        // ── Автосохранение ────────────────────────────────────────────────

        private void AutoSave()
        {
            try
            {
                _fileService.SaveAsync(_repository.Items).GetAwaiter().GetResult();
            }
            catch (Exception ex)
            {
                TaskEvents.RaiseNotification($"⚠️ Ошибка автосохранения: {ex.Message}");
            }
        }

        // ── Создание ─────────────────────────────────────────────────────

        private void CreateTask()
        {
            var data = _ui.ShowCreateTaskForm();
            if (data == null) return;

            var task = new TaskItem
            {
                Id          = _repository.GenerateId(),
                Title       = data.Title,
                Description = data.Description,
                Priority    = data.Priority,
                Status      = data.Status,
                Deadline    = data.Deadline,
            };

            _repository.Add(task);
            TaskEvents.RaiseTaskChanged(task, "создана");
            AutoSave();
            _ui.ShowTaskCreated(task);
        }

        // ── Просмотр / выбор ─────────────────────────────────────────────

        private void ViewTasks()
        {
            while (true)
            {
                if (_repository.Count == 0)
                {
                    _ui.ShowEmptyList();
                    return;
                }

                var selection = _ui.ShowTaskSelector(_repository.Items);
                if (selection == null) return;

                switch (selection.Action)
                {
                    case UiAction.Edit:   EditTaskProcess(selection.Task);   break;
                    case UiAction.Delete: DeleteTaskProcess(selection.Task); break;
                }
            }
        }

        // ── Редактирование ────────────────────────────────────────────────

        private void EditTaskProcess(TaskItem task)
        {
            var data = _ui.ShowEditTaskForm(task);
            if (data == null) return;

            task.Title       = data.Title;
            task.Description = data.Description;
            task.Priority    = data.Priority;
            task.Status      = data.Status;
            task.Deadline    = data.Deadline;

            TaskEvents.RaiseTaskChanged(task, "обновлена");
            AutoSave();
            _ui.ShowTaskUpdated(task);
        }

        // ── Удаление ─────────────────────────────────────────────────────

        private void DeleteTaskProcess(TaskItem task)
        {
            if (!_ui.ConfirmDelete(task)) return;

            _repository.Remove(task);
            TaskEvents.RaiseTaskChanged(task, "удалена");
            AutoSave();
            _ui.ShowTaskDeleted(task);
        }

        // ── Статистика ───────────────────────────────────────────────────

        private void ShowStatistics()
        {
            var stats = StatisticsService.GetStatistics(_repository.Items);
            _ui.ShowStatistics(stats);
        }

        // ── IDisposable ───────────────────────────────────────────────────

        public void Dispose()
        {
            if (!_disposed)
            {
                _deadlineChecker.Dispose();
                _fileService.Dispose();
                _disposed = true;
            }
            GC.SuppressFinalize(this);
        }
    }
}
