using System;
using System.ComponentModel.DataAnnotations;

namespace PacmanR.Router.Packager.Abstraction;

public record Package
{
    /// <summary>
    /// Unique identifier for the package.
    /// </summary>
    [Key]
    public required string Id { get; init; } = Guid.NewGuid().ToString();
    /// <summary>
    /// Router state for the package.
    /// </summary>
    public required Domain.Router Router { get; init; }
    /// <summary>
    /// Stage number
    /// </summary>
    public required string StageNumber { get; init; }
    /// <summary>
    /// Stage name
    /// </summary>
    public required string StageName { get; init; }
    /// <summary>
    /// Upstream settings for stage
    /// </summary>
    public required PackageUpstream Upstream { get; set; }

}

public record PackageUpstream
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