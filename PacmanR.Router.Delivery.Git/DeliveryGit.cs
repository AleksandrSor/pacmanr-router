using System;
using LibGit2Sharp;
using Microsoft.Extensions.Logging;
using PacmanR.Router.Delivery.Abstraction;
using PacmanR.Router.Packager.Abstraction;

namespace PacmanR.Router.Delivery.Git;

public abstract class DeliveryGit : IDelivery
{
    private readonly ILogger<DeliveryGit> logger;
    protected readonly string repoPath;

    protected Package? package { get; private set; }

    public static string CourierStaticKey { get => "abstract"; }
    public virtual string CourierKey() => CourierStaticKey;
    protected virtual string _GetBranchName() => $"route/{package?.Router.Name}";
    protected virtual string _GetBranchTemplate() => $"template/route/{package?.Router.Name}";

    public DeliveryGit(ILogger<DeliveryGit> logger)
    {
        this.logger = logger;
        this.repoPath = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
    }

    public virtual async Task DeliverAsync(Package package)
    {
        this.package = package ?? throw new ArgumentNullException(nameof(package));

        logger.LogInformation("Start a delivery a new route {Route}, stage: {StageNumber}, ID : {DeployID}", package.Router.Name, package.Router.Deploy.DefaultStage, package.Id);

        using (var repo = await _CloneRepo())
        {
            await _PrepareRepoState(repo);
            await _ModifyContent();
            await _Commit(repo);
            await _Push(repo);
        }
        ;
        await _PostProcessing();


        logger.LogInformation("Finished deliver a new route {Route}, stage: {StageNumber}, ID : {DeployID}", package.Router.Name, package.Router.Deploy.DefaultStage, package.Id);
        return;
    }

    protected virtual Task<Repository> _CloneRepo()
    {
        var localPath = Repository.Clone(
            package?.Upstream.Path,
            repoPath,
            _GetCloneOptions()
        );

        logger.LogInformation("Repo cloned {Repository}, ID : {DeployID}", localPath, package?.Id);

        var repo = new Repository(localPath);

        return Task.FromResult(repo);
    }

    protected virtual CloneOptions _GetCloneOptions()
    {
        return new CloneOptions(
                new FetchOptions()
                {
                    CredentialsProvider = _GetCredentials()
                }
            )
        { };
    }

    protected virtual LibGit2Sharp.Handlers.CredentialsHandler _GetCredentials()
    {
        return (url, user, cred) =>
        {
            return new UsernamePasswordCredentials()
            {
                Username = package?.Upstream?.Authorization,
                Password = package?.Upstream?.Token
            };
        };
    }

    protected virtual Task _PrepareRepoState(Repository repo)
    {
        var branchName = _GetBranchName();
        var branchTamplateName = _GetBranchTemplate();
        var branchRemoteName = $"refs/remotes/{repo.Head.RemoteName}/{branchName}";
        var branchRemoteTemplateName = $"refs/remotes/{repo.Head.RemoteName}/{branchTamplateName}";

        LibGit2Sharp.Branch stageBranch = repo.Branches[branchName];
        var remoteBranch = repo.Branches[branchRemoteName];
        if (stageBranch is null && remoteBranch is null)
        {
            var targetBranch = repo.Branches[branchRemoteTemplateName];
            // create branch from master
            if (targetBranch is null)
            {
                logger.LogInformation("Creating branch {branch} from HEAD , router: {Router}, ID : {DeployID}", branchName, package?.Router?.Name, package?.Id);
                stageBranch = repo.Branches.Add(branchName, "HEAD");
            }
            // create branch from template branch
            else
            {
                logger.LogInformation("Creating branch {branch} from template {branchTemplate} , router: {Router}, ID : {DeployID}", branchName, branchTamplateName, package?.Router?.Name, package?.Id);
                stageBranch = repo.Branches.Add(branchName, targetBranch.Tip);
            }
            repo.Branches.Update(
                stageBranch,
                b => b.Remote = repo.Head.RemoteName,
                b => b.UpstreamBranch = branchRemoteName);
        }
        else if (stageBranch is null && remoteBranch is not null)
        {
            stageBranch = repo.CreateBranch(branchName, remoteBranch.Tip);
            repo.Branches.Update(
                stageBranch,
                b => b.Remote = repo.Head.RemoteName,
                b => b.UpstreamBranch = remoteBranch.CanonicalName);
            logger.LogInformation("Remote branch exists {branch} so creating local, router: {Router}, ID : {DeployID}", branchRemoteName, package?.Router?.Name, package?.Id);
        }
        else
        {
            logger.LogInformation("Branch exists {branch}, router: {Router}, ID : {DeployID}", branchName, package?.Router?.Name, package?.Id);
        }
        Commands.Checkout(repo, stageBranch);
        return Task.CompletedTask;
    }

    protected virtual Task _Commit(Repository repo)
    {
        Commands.Stage(repo, "*");

        var repostatus = repo.RetrieveStatus();

        if (!repostatus.IsDirty)
        {
            logger.LogInformation("Nothing to commit, router: {Router}, ID : {package.Id}", package?.Router?.Name, package?.Id);

            return Task.CompletedTask;
        }

        /// var author = new Signature(package.Patch.Author, package.Patch.AuthorEmail, DateTime.Now);
        var committer = new Signature("PacmanRelease", "admin.dating.com@sdventures.com", DateTime.Now);
        var pacman = new Signature("PacmanRelease", "admin.dating.com@sdventures.com", DateTime.Now);

        var commit = repo.Commit(
            $"{package?.Router?.Name ?? "Unknown"}: {package?.Router?.Deploy?.DefaultStage}",
            committer,
            pacman
        );

        return Task.CompletedTask;
    }

    protected virtual Task _ModifyContent()
    {
        return Task.CompletedTask;
    }

    protected virtual Task _Push(Repository repo)
    {
        repo.Network.Push(repo.Network.Remotes[repo.Head.RemoteName], repo.Head.CanonicalName, _GetPushOptions());
        return Task.CompletedTask;
    }

    protected virtual PushOptions _GetPushOptions()
    {
        return new PushOptions()
        {
            CredentialsProvider = _GetCredentials()
        };
    }

    protected virtual Task _PostProcessing()
    {
        return Task.CompletedTask;
    }
}
