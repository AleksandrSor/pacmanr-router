using System;
using Microsoft.Extensions.Logging;
using PacmanR.Router.Delivery.Git;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace PacmanR.Router.Delivery.Gitlab;

public class DeliveryGitlab : DeliveryGit
{
    private readonly ILogger<DeliveryGitlab> logger;

    public static new string CourierStaticKey { get => "gitlab"; }
    public override string CourierKey() => CourierStaticKey;

    public DeliveryGitlab(
        ILogger<DeliveryGitlab> logger
    )
    : base(logger)
    {
        this.logger = logger;
    }

    protected override Task _ModifyContent()
    {

        var serializer = new SerializerBuilder()
            .WithNamingConvention(CamelCaseNamingConvention.Instance)
            .Build();


        var gitlabVariables = package?.ToGitLabVariables();
        var fileName = $"router.yaml";
        var filePath = Path.Combine(this.repoPath, fileName);

        logger.LogInformation("Write to file {fileName}, router: {RouterName}, ID : {DeployID}", fileName, package?.Router?.Name, package?.Id);

        using (StreamWriter sw = new(filePath, false))
        {
            serializer.Serialize(sw, gitlabVariables);
        }

        var helmValues = package?.ToGitlabHelmValues();
        var helmFileName = $"router.helm-values.domains.yaml";
        var helmFilePath = Path.Combine(this.repoPath, helmFileName);
        logger.LogInformation("Write to file {helmFileName}, router: {RouterName}, ID : {DeployID}", helmFileName, package?.Router?.Name, package?.Id);
        using (StreamWriter sw = new(helmFilePath, false))
        {
            serializer.Serialize(sw, helmValues);
        }


        return Task.CompletedTask;
    }
}
