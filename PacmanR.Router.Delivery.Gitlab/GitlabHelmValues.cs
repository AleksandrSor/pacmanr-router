using System;

using YamlDotNet.Core;
using YamlDotNet.Serialization;

namespace PacmanR.Router.Delivery.Gitlab;

[Serializable]
public record GitlabHelmValues
{
    public required IEnumerable<GitlabHelmValuesDomains> Domains { get; init; }
}

public record GitlabHelmValuesDomains
{
    /// <summary>
    /// Domain
    /// </summary>
    public string Name { get; init; } = string.Empty;
    /// <summary>
    /// Stage
    /// </summary>
    public string Stage { get; init; } = string.Empty;
}