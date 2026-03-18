using System;

namespace PacmanR.Upstreams.Client.Model;

public record UpstreamClientModel
{
    public required string Name { get; init; }
    /// <summary>
    /// Upstream type:
    /// - ansible
    /// - gitlab
    /// - github
    /// </summary>
    public required string Type { get; init; }
    public string Path { get; init; } = string.Empty;
    public string Authorization { get; init; } = string.Empty;
    public string Token { get; init; } = string.Empty;
    public string User { get; init; } = string.Empty;
    public DateTime? LastModified { get; init; } = DateTime.UtcNow;
}

public record UpstreamPostModel
{
    public required string Name { get; init; }
    /// <summary>
    /// Upstream type:
    /// - ansible
    /// - gitlab
    /// - github
    /// </summary>
    public required string Type { get; init; }
    public string Path { get; init; } = string.Empty;
    public string Authorization { get; init; } = string.Empty;
    public string Token { get; init; } = string.Empty;
    public string User { get; init; } = string.Empty;
}

public record UpstreamUpdateModel
{
    /// <summary>
    /// Upstream type:
    /// - ansible
    /// - gitlab
    /// - github
    /// </summary>
    public required string Type { get; init; }
    public string Path { get; init; } = string.Empty;
    public string Authorization { get; init; } = string.Empty;
    public string Token { get; init; } = string.Empty;
    public string User { get; init; } = string.Empty;
}