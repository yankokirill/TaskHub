using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using TaskHub.Models;

namespace TaskHub.Services
{
    public class FileService : IDisposable
    {
        private readonly string _filePath;
        private bool _disposed = false;
        private static readonly JsonSerializerOptions _options = new()
        {
            WriteIndented = true,
            Converters =
            {
                new System.Text.Json.Serialization.JsonStringEnumConverter()
            }
        };

        public FileService(string filePath = "tasks.json")
        {
            _filePath = filePath;
        }

        // Асинхронное сохранение
        public async Task SaveAsync(IEnumerable<TaskItem> tasks)
        {
            try
            {
                string json = JsonSerializer.Serialize(tasks, _options);
                await File.WriteAllTextAsync(_filePath, json);
                Core.TaskEvents.RaiseNotification($"✅ Задачи сохранены в {_filePath}");
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Ошибка сохранения: {ex.Message}", ex);
            }
        }

        // Асинхронная загрузка
        public async Task<List<TaskItem>> LoadAsync()
        {
            try
            {
                if (!File.Exists(_filePath))
                    return new List<TaskItem>();

                string json = await File.ReadAllTextAsync(_filePath);

                if (string.IsNullOrWhiteSpace(json))
                    return new List<TaskItem>();

                var tasks = JsonSerializer.Deserialize<List<TaskItem>>(json, _options);
                Core.TaskEvents.RaiseNotification($"✅ Загружено {tasks?.Count ?? 0} задач из {_filePath}");
                return tasks ?? new List<TaskItem>();
            }
            catch (JsonException ex)
            {
                throw new InvalidOperationException($"Ошибка формата файла: {ex.Message}", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Ошибка загрузки: {ex.Message}", ex);
            }
        }

        public bool FileExists() => File.Exists(_filePath);

        public void Dispose()
        {
            if (!_disposed)
            {
                _disposed = true;
            }
            GC.SuppressFinalize(this);
        }
    }
}
