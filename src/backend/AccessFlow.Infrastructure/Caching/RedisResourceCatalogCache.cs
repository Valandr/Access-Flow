using System.Text.Json;
using AccessFlow.Application.Abstractions;
using AccessFlow.Application.Common;
using AccessFlow.Application.Contracts;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;

namespace AccessFlow.Infrastructure.Caching;

public sealed class RedisResourceCatalogCache(
    IDistributedCache distributedCache,
    ILogger<RedisResourceCatalogCache> logger) : IResourceCatalogCache
{
    private const string VersionCacheKey = "resources:version";
    private static readonly DistributedCacheEntryOptions CacheEntryOptions = new()
    {
        AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
    };

    public async Task<PagedResult<ResourceDto>?> GetAsync(PageQuery pageQuery, CancellationToken cancellationToken)
    {
        var version = await GetVersionAsync(cancellationToken);
        var payload = await ExecuteWithRetryAsync(
            operationName: "get",
            operation: () => distributedCache.GetStringAsync(BuildPageKey(version, pageQuery), cancellationToken));

        if (payload is null)
        {
            return null;
        }

        try
        {
            return JsonSerializer.Deserialize<PagedResult<ResourceDto>>(payload);
        }
        catch (JsonException exception)
        {
            logger.LogWarning(exception, "Resource cache payload could not be deserialized. Falling back to repository.");
            return null;
        }
    }

    public async Task SetAsync(PagedResult<ResourceDto> resources, CancellationToken cancellationToken)
    {
        var version = await GetVersionAsync(cancellationToken);
        var payload = JsonSerializer.Serialize(resources);

        await ExecuteWithRetryAsync(
            operationName: "set",
            operation: () => distributedCache.SetStringAsync(BuildPageKey(version, new PageQuery(resources.Page, resources.PageSize)), payload, CacheEntryOptions, cancellationToken));
    }

    public Task InvalidateAsync(CancellationToken cancellationToken)
    {
        return ExecuteWithRetryAsync(
            operationName: "invalidate",
            operation: () => distributedCache.SetStringAsync(VersionCacheKey, Guid.NewGuid().ToString("N"), CacheEntryOptions, cancellationToken));
    }

    private async Task<string> GetVersionAsync(CancellationToken cancellationToken)
    {
        var version = await ExecuteWithRetryAsync(
            operationName: "get-version",
            operation: () => distributedCache.GetStringAsync(VersionCacheKey, cancellationToken));

        if (!string.IsNullOrWhiteSpace(version))
        {
            return version;
        }

        version = Guid.NewGuid().ToString("N");

        await ExecuteWithRetryAsync(
            operationName: "set-version",
            operation: () => distributedCache.SetStringAsync(VersionCacheKey, version, CacheEntryOptions, cancellationToken));

        return version;
    }

    private static string BuildPageKey(string version, PageQuery pageQuery)
    {
        return $"resources:{version}:page:{pageQuery.Page}:size:{pageQuery.PageSize}";
    }

    private async Task ExecuteWithRetryAsync(string operationName, Func<Task> operation)
    {
        await ExecuteWithRetryAsync(
            operationName,
            async () =>
            {
                await operation();
                return true;
            });
    }

    private async Task<T?> ExecuteWithRetryAsync<T>(string operationName, Func<Task<T>> operation)
    {
        const int maxAttempts = 2;

        for (var attempt = 1; attempt <= maxAttempts; attempt++)
        {
            try
            {
                return await operation();
            }
            catch (Exception exception) when (attempt < maxAttempts)
            {
                logger.LogWarning(exception, "Resource cache {Operation} failed on attempt {Attempt}. Retrying.", operationName, attempt);
                await Task.Delay(TimeSpan.FromMilliseconds(75));
            }
            catch (Exception exception)
            {
                logger.LogWarning(exception, "Resource cache {Operation} failed. Falling back to repository.", operationName);
                return default;
            }
        }

        return default;
    }
}
