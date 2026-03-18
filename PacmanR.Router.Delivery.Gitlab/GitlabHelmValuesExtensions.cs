using System;
using System.Linq;
using PacmanR.Router.Packager.Abstraction;

namespace PacmanR.Router.Delivery.Gitlab;

public static class GitlabHelmValuesExtensions
{
    public static GitlabHelmValues ToGitlabHelmValues(this Package package)
    {
        return new GitlabHelmValues
        {
            Domains = package.Router.Deploy.Domains.Select(d => new GitlabHelmValuesDomains()
            {
                Name = d.Name ?? string.Empty,
                Stage = d.Stage ?? string.Empty
            })
        };

    }
}
