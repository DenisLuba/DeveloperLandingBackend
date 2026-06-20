using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Logging;

namespace DeveloperLandingBackend.Infrastructure.Serialization;

public sealed class JsonFileStore<T>
    where T : new()
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly ILogger _logger;

    public JsonFileStore(ILogger logger)
    {
        _logger = logger;
    }

    public async Task<T> LoadAsync(string path, CancellationToken cancellationToken = default)
    {
        EnsureDirectory(path);

        if (!File.Exists(path))
        {
            return new T();
        }

        try
        {
            await using var stream = File.Open(path, FileMode.Open, FileAccess.Read, FileShare.Read);

            if (stream.Length == 0)
            {
                return new T();
            }

            return await JsonSerializer.DeserializeAsync<T>(stream, JsonOptions, cancellationToken) ?? new T();
        }
        catch (JsonException exception)
        {
            _logger.LogWarning(exception, "JSON file store at {Path} is corrupt or invalid; using empty state", path);
            return new T();
        }
        catch (IOException exception)
        {
            _logger.LogWarning(exception, "JSON file store at {Path} could not be read; using empty state", path);
            return new T();
        }
    }

    public async Task SaveAsync(string path, T value, CancellationToken cancellationToken = default)
    {
        EnsureDirectory(path);

        await using var stream = File.Open(path, FileMode.Create, FileAccess.Write, FileShare.None);
        await JsonSerializer.SerializeAsync(stream, value, JsonOptions, cancellationToken);
    }

    private static void EnsureDirectory(string path)
    {
        var directory = Path.GetDirectoryName(path);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }
    }
}
