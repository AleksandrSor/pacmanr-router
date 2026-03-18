using System;
using System.ComponentModel.DataAnnotations;

namespace PacmanR.Router.Domain;

[Serializable]
public class Router
{
    [Key]
    public required string Name { get; set; }

    public required string Product { get; set; }
    /// <summary>
    /// Root stage for the router.
    /// </summary>
    public required string RootStage { get; set; }
    /// <summary>
    /// Root component for the router.
    /// </summary>
    public required string Component { get; set; }
    public DateTime? LastModified { get; set; } = DateTime.UtcNow;
    /// <summary>
    /// List of stages that this router is deployed to.
    /// </summary>
    public IEnumerable<string> Stages { get; set; } = new List<string>();
    /// <summary>
    /// Mapping of stages to their stage numbers.
    /// </summary>
    public Dictionary<string, string> StagesMapping { get; set; } = new();
    /// <summary>
    /// Values for deployment.
    /// </summary>
    public DeployValues Deploy { get; set; } = new DeployValues();

    public class DeployValues
    {
        /// <summary>
        /// all domains value
        /// </summary>
        public string DefaultStage { get; set; } = string.Empty;
        /// <summary>
        /// values per domain.
        /// This is used to override the default stage for specific domains.
        /// </summary>
        public IEnumerable<DomainValues> Domains { get; set; } = new List<DomainValues>();
        /// <summary>
        /// Publisher
        /// </summary>
        public string Publisher { get; set; } = string.Empty;
        /// <summary>
        /// Publisher email
        /// </summary>
        public string PublisherEmail { get; set; } = string.Empty;
        /// <summary>
        /// Published at date time
        /// </summary>
        public DateTime? PublishedAt { get; set; } = DateTime.UtcNow;

    }

    public class DomainValues
    {
        /// <summary>
        /// Domain
        /// </summary>
        public string Name { get; set; } = string.Empty;
        /// <summary>
        /// Stage
        /// </summary>
        public string Stage { get; set; } = string.Empty;
    }

}
