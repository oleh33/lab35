using System.Text.Json;
using Library.Application.Interfaces;

namespace Library.Infrastructure.Persistence;

public class JsonDataStore<T> : IDataStore<T>
{
    private readonly string _filePath;

    public JsonDataStore(string filePath)
    {
        _filePath = filePath;
        var directory = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);
    }

    public async Task<IReadOnlyCollection<T>> LoadAsync(CancellationToken ct = default)
    {
        if (!File.Exists(_filePath))
            return new List<T>().AsReadOnly();

        try
        {
            string json = await File.ReadAllTextAsync(_filePath, ct);
            var items = JsonSerializer.Deserialize<List<T>>(json);
            return items?.AsReadOnly() ?? new List<T>().AsReadOnly();
        }
        catch (JsonException)
        {
            Console.WriteLine($"[ERROR] Пошкоджений JSON у файлі {_filePath}. Повертаємо порожній набір.");
            return new List<T>().AsReadOnly();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[ERROR] Помилка завантаження {_filePath}: {ex.Message}");
            return new List<T>().AsReadOnly();
        }
    }

    public async Task SaveAsync(IReadOnlyCollection<T> items, CancellationToken ct = default)
    {
        var options = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(items, options);

        await File.WriteAllTextAsync(_filePath, json, ct);
        Console.WriteLine($"[INFO] Збережено {items.Count} записів у {_filePath}");
    }
}
