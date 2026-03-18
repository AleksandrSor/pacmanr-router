using System;
using System.ComponentModel.DataAnnotations;

namespace PacmanR.Router.Client.Model;

[Serializable]
public record RouterClientModel
{
    [Key]
    public required string Name { get; init; }

    public required string Product { get; init; }
    /// <summary>
    /// Root stage for the router.
    /// </summary>
    public required string RootStage { get; init; }
    /// <summary>
    /// Root component for the router.
    /// </summary>
    public required string Component { get; init; }
    public DateTime? LastModified { get; init; } = DateTime.UtcNow;
    /// <summary>
    /// List of stages that this router is deployed to.
    /// </summary>
    public IEnumerable<string> Stages { get; init; } = new List<string>();
    /// <summary>
    /// Mapping of stages to their stage numbers.
    /// </summary>
    public Dictionary<string, string> StagesMapping { get; set; } = new();
    /// <summary>
    /// Values for deployment.
    /// </summary>
    public DeployValuesPostModel Deploy { get; init; } = new();
}

[Serializable]
public record RouterPostModel
{
    [Key]
    public required string Name { get; init; }

    public required string Product { get; init; }
    /// <summary>
    /// Root stage for the router.
    /// </summary>
    public required string RootStage { get; init; }
    /// <summary>
    /// Root component for the router.
    /// </summary>
    public required string Component { get; init; }
    /// <summary>
    /// List of stages that this router is deployed to.
    /// </summary>
    public IEnumerable<string> Stages { get; init; } = new List<string>();
    /// <summary>
    /// Mapping of stages to their stage numbers.
    /// </summary>
    public Dictionary<string, string> StagesMapping { get; set; } = new();
    /// <summary>
    /// Values for deployment.
    /// </summary>
    public DeployValuesPostModel Deploy { get; init; } = new();
}

[Serializable]
public record RouterPutModel
{
    public required string Product { get; init; }
    /// <summary>
    /// Root stage for the router.
    /// </summary>
    public required string RootStage { get; init; }
    /// <summary>
    /// Root component for the router.
    /// </summary>
    public required string Component { get; init; }
    /// <summary>
    /// List of stages that this router is deployed to.
    /// </summary>
    public IEnumerable<string> Stages { get; init; } = new List<string>();
    /// <summary>
    /// Mapping of stages to their stage numbers.
    /// </summary>
    public Dictionary<string, string> StagesMapping { get; set; } = new();
    /// <summary>
    /// Values for deployment.
    /// </summary>
    public DeployValuesPostModel Deploy { get; init; } = new();
}

public record DeployValuesClientModel
{
    /// <summary>
    /// all domains value
    /// </summary>
    public string DefaultStage { get; init; } = string.Empty;
    /// <summary>
    /// values per domain.
    /// This is used to override the default stage for specific domains.
    /// </summary>
    public IEnumerable<DomainValuesClientModel> Domains { get; init; } = new List<DomainValuesClientModel>();
    /// <summary>
    /// List of stages that this router is deployed to.
    /// </summary>
    public IEnumerable<string> Stages { get; init; } = new List<string>();
    /// <summary>
    /// Mapping of stages to their stage numbers.
    /// </summary>
    public Dictionary<string, string> StagesMapping { get; set; } = new();
    /// <summary>
    /// Root component for the router.
    /// </summary>
    public string Component { get; init; } = string.Empty;
    /// <summary>
    /// Publisher
    /// </summary>
    public string Publisher { get; init; } = string.Empty;
    /// <summary>
    /// Publisher email
    /// </summary>
    public string PublisherEmail { get; init; } = string.Empty;
    /// <summary>
    /// Published at date time
    /// </summary>
    public DateTime? PublishedAt { get; init; }

}

public record DeployValuesPostModel
{
    /// <summary>
    /// all domains value
    /// </summary>
    public string DefaultStage { get; init; } = string.Empty;
    /// <summary>
    /// values per domain.
    /// This is used to override the default stage for specific domains.
    /// </summary>
    public IEnumerable<DomainValuesClientModel> Domains { get; init; } = new List<DomainValuesClientModel>();

}

public record DomainValuesClientModel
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