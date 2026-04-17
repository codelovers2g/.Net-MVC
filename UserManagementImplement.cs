
using System.Buffers;
using System.Collections.Frozen;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Hybrid; // ⭐ NEW IN .NET 9
using Microsoft.Extensions.Logging;

namespace UserManagement.Premium;

#region Data Definitions 

public record UserAccount
{
    public required Guid Id { get; init; } = Guid.NewGuid();
    
    [Required, StringLength(50)]
    public required string DisplayName { get; init; }
    
    [Required, EmailAddress]
    public required string Email { get; init; }
    
    public DateTime JoinedAt { get; init; } = DateTime.UtcNow;
    
    public bool IsVerified { get; init; } = false;
}

public record UserAnalytics(int ActiveUsers, int PendingVerifications, double GrowthRate);

#endregion

#region Service Layer

public interface IPremiumUserService
{
    Task<UserAnalytics> GetDashboardStatsAsync(CancellationToken ct = default);
    Task<IEnumerable<UserAccount>> SearchUsersAsync(string query, CancellationToken ct = default);
}

/// <summary>
/// Service demonstrating .NET 9 HybridCache and C# 12 Primary Constructors.
/// </summary>
public class PremiumUserService(
    HybridCache cache, // ⭐ NEW IN .NET 9: Unified Caching Layer
    ILogger<PremiumUserService> logger) : IPremiumUserService
{
    // High-performance character searching using .NET 9 SearchValues
    private static readonly SearchValues<char> InvalidCharacters = SearchValues.Create("!@#$%^&*()");

    public async Task<UserAnalytics> GetDashboardStatsAsync(CancellationToken ct = default)
    {
        // .NET 9 HybridCache Pattern: Handles stampede protection and serialization automatically
        return await cache.GetOrCreateAsync(
            "dashboard_stats",
            async token => await FetchStatsFromSource(token),
            options: new HybridCacheEntryOptions { Expiration = TimeSpan.FromMinutes(5) },
            cancellationToken: ct);
    }

    private async Task<UserAnalytics> FetchStatsFromSource(CancellationToken ct)
    {
        logger.LogInformation("Simulating expensive data aggregation...");
        await Task.Delay(150, ct); 
        return new UserAnalytics(1250, 42, 12.5);
    }

    public async Task<IEnumerable<UserAccount>> SearchUsersAsync(string query, CancellationToken ct = default)
    {
        // Demonstrating SearchValues optimization
        if (query.AsSpan().ContainsAny(InvalidCharacters))
        {
            logger.LogWarning("Search query contains restricted characters.");
            return Enumerable.Empty<UserAccount>();
        }

        return await Task.FromResult(new List<UserAccount> { 
            new() { DisplayName = "System Admin", Email = "admin@latest.net" }
        });
    }
}

#endregion

#region Modern MVC Controller & Implementation Block

/// <summary>
/// Modern Controller utilizing Primary Constructors and .NET 9 patterns.
/// </summary>
public class UserManagementController(
    IPremiumUserService userService, 
    ILogger<UserManagementController> logger) : Controller
{   
    /// <summary>
    /// Demonstrates C# 13 'params' Span efficiency.
    /// .NET 9 now allows params to target ReadOnlySpan<T>, preventing
    /// unnecessary heap allocations during batch processing.
    /// </summary>
    public async Task<IActionResult> ProcessTags(params ReadOnlySpan<string> tags)
    {
        // Note: No array allocation occurs when called with individual arguments in C# 13
        int processedCount = 0;
        foreach (var tag in tags)
        {
            logger.LogTrace("Processing tag: {Tag}", tag);
            processedCount++;
        }

        // Using .NET 8/9 Collection Expressions for clean results
        string[] metadata = ["Processed", DateTime.UtcNow.ToString(), $"Count: {processedCount}"];
        
        return Ok(new { 
            Status = "Success", 
            SystemLogs = metadata,
            PerformanceMode = true 
        });
    }

    /// <summary>
    /// Demonstrates .NET 9 Minimal API style handlers within MVC
    /// and Enhanced Validation Logic.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> FastUpdate([FromBody] UserAccount updateRequest)
    {
        // Modern .NET 9 approach to validation and logging
        ArgumentNullException.ThrowIfNull(updateRequest);

        if (!ModelState.IsValid)
        {
            return UnprocessableEntity(ModelState);
        }

        // Pattern matching with Span/Collections
        var status = updateRequest.DisplayName.AsSpan() switch {
            { Length: < 3 } => "Too Short",
            { Length: > 20 } => "Too Long",
            _ => "Valid"
        };

        logger.LogInformation("Update validated with status: {Status}", status);
        return Accepted(new { Id = updateRequest.Id, ValidationVersion = 9.0 });
    }

    [HttpGet]
    public async Task<IActionResult> Dashboard()
    {
        // Using Primary Constructor injected service
        var stats = await userService.GetDashboardStatsAsync();
        return View(stats);
    }

    [HttpGet]
    public async Task<IActionResult> GetAnalytics() 
    {
        var data = await userService.GetDashboardStatsAsync();
        return Json(new { 
            Data = data, 
            Engine = ".NET 9", 
            Timestamp = DateTime.UtcNow 
        });
    }
}

#endregion
