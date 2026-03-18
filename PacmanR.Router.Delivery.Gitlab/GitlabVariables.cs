using System;
using YamlDotNet.Core;
using YamlDotNet.Serialization;

namespace PacmanR.Router.Delivery.Gitlab;

[Serializable]
public class GitLabVariables
{
    [YamlMember(Alias = "variables")]
    public required GitLabVariablesList Variables { get; set; }

    public class GitLabVariablesList
    {
        [YamlMember(Alias = "PACMAN_COMPONENT", ApplyNamingConventions = false, ScalarStyle = ScalarStyle.DoubleQuoted)]
        public string? PacmanComponent { get; set; }

        [YamlMember(Alias = "PACMAN_ROUTER", ApplyNamingConventions = false, ScalarStyle = ScalarStyle.DoubleQuoted)]
        public string? PacmanRouter { get; set; }
        [YamlMember(Alias = "PACMAN_DEPLOYID", ApplyNamingConventions = false, ScalarStyle = ScalarStyle.DoubleQuoted)]
        public string? PacmanDeployId { get; set; }

        [YamlMember(Alias = "PACMAN_STAGENUMBER", ApplyNamingConventions = false, ScalarStyle = ScalarStyle.DoubleQuoted)]
        public string? PacmanStageNumber { get; set; }
        [YamlMember(Alias = "PACMAN_STAGENAME", ApplyNamingConventions = false, ScalarStyle = ScalarStyle.DoubleQuoted)]
        public string? PacmanStageName { get; set; }

        [YamlMember(Alias = "PACMAN_PRODUCT", ApplyNamingConventions = false, ScalarStyle = ScalarStyle.DoubleQuoted)]
        public string? PacmanProduct { get; set; }

        [YamlMember(Alias = "PACMAN_PUBLISHER", ApplyNamingConventions = false, ScalarStyle = ScalarStyle.DoubleQuoted)]
        public string? PacmanPublisher { get; set; }

        [YamlMember(Alias = "PACMAN_PUBLISHEREMAIL", ApplyNamingConventions = false, ScalarStyle = ScalarStyle.DoubleQuoted)]
        public string? PacmanPublisherEmail { get; set; }
        [YamlMember(Alias = "PACMAN_ROUTER_DOMAINS", ApplyNamingConventions = false, ScalarStyle = ScalarStyle.DoubleQuoted)]
        public string? PacmanRouterDomains { get; set; }

    }

}