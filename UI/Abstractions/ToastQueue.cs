using System;
using System.Collections.Concurrent;

namespace TaskHub.UI.Abstractions
{
    /// Потокобезопасная очередь уведомлений.
    public sealed class ToastQueue
    {
        public readonly record struct ToastMessage(string Text, int DurationSeconds);

        private readonly ConcurrentQueue<ToastMessage> _queue = new();

        public void Enqueue(string text, int durationSeconds = 5) =>
            _queue.Enqueue(new ToastMessage(text, durationSeconds));

        public ToastMessage? TryDequeue()
        {
            if (_queue.TryDequeue(out var msg))
                return msg;
            return null;
        }
    }
}
