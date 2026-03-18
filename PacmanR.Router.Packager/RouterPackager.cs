using System;
using Microsoft.Extensions.Logging;
using PacmanR.Router.Packager.Abstraction;
using PacmanR.Upstreams.Client.Model;
using PacmanRelease.Stages.Repository.Abstractions;

namespace PacmanR.Router.Packager;

public class RouterPackager : IPackager
{
    private readonly IUpstreamClientRepository upstreamRepository;
    private readonly IStageRepository stageRepository;
    private readonly ILogger<RouterPackager> logger;

    public RouterPackager(
        IUpstreamClientRepository upstreamRepository,
        IStageRepository stageRepository,
        ILogger<RouterPackager> logger

    )
    {
        this.upstreamRepository = upstreamRepository;
        this.stageRepository = stageRepository;
        this.logger = logger;
    }
    public async Task<Package> PackAsync(Domain.Router router)
    {
        var stage = await stageRepository.GetAsync(router.RootStage);
        if (stage == null)
        {
            logger.LogError("StageNumber:  {StageNumber} not found for router {RouterName}", router.RootStage, router.Name);
            throw new Exception($"StageNumber: {router.RootStage} not found.");
        }

        if (string.IsNullOrEmpty(stage.Upstream))
        {
            logger.LogError("UpstreamName is not set for stage {StageNumber} in router {RouterName}", router.RootStage, router.Name);
            throw new Exception($"UpstreamName is not set for stage {router.RootStage}.");
        }

        var upstream = await upstreamRepository.GetAsync(stage.Upstream);
        if (upstream == null)
        {
            logger.LogError("UpstreamName: {UpstreamName} not found for stage {StageNumber} in router {RouterName}", stage.Upstream, router.RootStage, router.Name);
            throw new Exception($"UpstreamName: {stage.Upstream} not found.");
        }

        var package = new Package
        {
            Id = Guid.NewGuid().ToString(),
            Router = router,
            StageNumber = stage.Number,
            StageName = stage.Name,
            Upstream = new PackageUpstream
            {
                Name = upstream.Name,
                Type = upstream.Type,
                Path = upstream.Path,
                Authorization = upstream.Authorization,
                Token = upstream.Token,
                User = upstream.User,
                LastModified = upstream.LastModified
            }
        };

        return package;

    }

}
