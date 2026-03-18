using System;
using System.Text.Json;
using PacmanR.Router.Packager.Abstraction;

namespace PacmanR.Router.Delivery.Gitlab;

public static class GitlabVariablesExtensions
{
    public static GitLabVariables ToGitLabVariables(this Package package)
    {
        return new GitLabVariables
        {
            Variables = new GitLabVariables.GitLabVariablesList
            {
                PacmanComponent = package?.Router?.Component,
                PacmanRouter = package?.Router?.Name,
                PacmanDeployId = package?.Id,
                PacmanStageNumber = package?.StageNumber,
                PacmanStageName = package?.StageName,
                PacmanProduct = package?.Router?.Product,
                PacmanPublisher = package?.Router?.Deploy?.Publisher,
                PacmanPublisherEmail = package?.Router?.Deploy?.PublisherEmail,
                PacmanRouterDomains = JsonSerializer.Serialize(package?.Router?.Deploy?.Domains),
            }
        };
    }

}
