using System;
using System.Linq;
using PacmanR.Router.Client.Model;

namespace PacmanR.Router.Service.Extensions;

public static class RouterClientModelMappers
{
    public static RouterClientModel ToClientModel(this Domain.Router router)
    {

        return new RouterClientModel
        {
            Name = router.Name,
            Product = router.Product,
            RootStage = router.RootStage,
            Component = router.Component,
            LastModified = router.LastModified,
            Stages = router.Stages,
            StagesMapping = router.StagesMapping,
            Deploy = router.Deploy.ToPostModelDeployValues()
        };
    }

    public static Domain.Router ToDomainModel(this RouterPostModel context)
    {
        return new Domain.Router
        {
            Name = context.Name,
            Product = context.Product,
            RootStage = context.RootStage,
            Component = context.Component,
            LastModified = DateTime.UtcNow,
            Stages = context.Stages,
            StagesMapping = context.StagesMapping,
            Deploy = context.Deploy?.ToDomainDeployValues()
        };
    }

    public static Domain.Router ToDomainModel(this RouterPutModel context, string name)
    {
        return new Domain.Router
        {
            Name = name,
            Product = context.Product,
            RootStage = context.RootStage,
            Component = context.Component,
            LastModified = DateTime.UtcNow,
            Stages = context.Stages,
            StagesMapping = context.StagesMapping,
            Deploy = context.Deploy?.ToDomainDeployValues()
        };
    }

    public static DeployValuesClientModel ToClientDeployValues(this Domain.Router context)
    {
        return new DeployValuesClientModel
        {
            DefaultStage = context.Deploy?.DefaultStage,
            Domains = context.Deploy?.Domains?.Select(dv => new DomainValuesClientModel
            {
                Name = dv.Name,
                Stage = dv.Stage
            }),
            Stages = context.Stages,
            StagesMapping = context.StagesMapping,
            Component = context.Component,
            Publisher = context.Deploy?.Publisher,
            PublisherEmail = context.Deploy?.PublisherEmail,
            PublishedAt = context.Deploy?.PublishedAt
        };
    }

    public static DeployValuesPostModel ToPostModelDeployValues(this Domain.Router.DeployValues deployValues)
    {
        return new DeployValuesPostModel
        {
            DefaultStage = deployValues.DefaultStage,
            Domains = deployValues.Domains.Select(dv => new DomainValuesClientModel
            {
                Name = dv.Name,
                Stage = dv.Stage
            })
        };
    }

    public static Domain.Router.DeployValues ToDomainDeployValues(this DeployValuesPostModel clientDeployValues)
    {
        return new Domain.Router.DeployValues
        {
            DefaultStage = clientDeployValues.DefaultStage,
            Domains = clientDeployValues.Domains.Select(dv => new Domain.Router.DomainValues
            {
                Name = dv.Name,
                Stage = dv.Stage
            })
        };
    }
}
