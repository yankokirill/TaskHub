using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TaskHub.Models;

namespace TaskHub.Services
{
    /// Проверяет дедлайны в фоновом потоке
    public class DeadlineChecker : IDisposable
    {
        private readonly Func<IEnumerable<TaskItem>> _tasksProvider;
        private readonly HashSet<int> _notifiedIds = new();
        private readonly CancellationTokenSource _cts = new();
        private Task? _backgroundTask;
        private readonly int _intervalSeconds;
        private bool _disposed = false;

        public DeadlineChecker(Func<IEnumerable<TaskItem>> tasksProvider, int intervalSeconds = 3)
        {
            _tasksProvider = tasksProvider ?? throw new ArgumentNullException(nameof(tasksProvider));
            _intervalSeconds = intervalSeconds;
        }

        public void Start()
        {
            foreach (var t in _tasksProvider().Where(x => x.IsOverdue))
            {
                _notifiedIds.Add(t.Id);
            }

            _backgroundTask = Task.Run(async () =>
            {
                while (!_cts.Token.IsCancellationRequested)
                {
                    try
                    {
                        await Task.Delay(_intervalSeconds * 1000, _cts.Token);
                        Check();
                    }
                    catch (TaskCanceledException) { break; }
                    catch (Exception ex)
                    {
                        Core.TaskEvents.RaiseNotification($"⚠️ Ошибка проверки дедлайнов: {ex.Message}");
                    }
                }
            }, _cts.Token);
        }

        private void Check()
        {
            var overdue = _tasksProvider().Where(t => t.IsOverdue).ToList();

            foreach (var t in overdue)
            {
                // Метод Add возвращает true, если элемент был добавлен (ранее не было)
                if (_notifiedIds.Add(t.Id))
                {
                    Core.TaskEvents.RaiseDeadlineMissed(t);
                }
            }
        }

        public void Stop() => _cts.Cancel();

        public void Dispose()
        {
            if (!_disposed)
            {
                Stop();
                _cts.Dispose();
                _disposed = true;
            }
            GC.SuppressFinalize(this);
        }
    }
}
