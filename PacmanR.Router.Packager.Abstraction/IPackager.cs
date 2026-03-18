using System;

namespace PacmanR.Router.Packager.Abstraction;

public interface IPackager
{
    public Task<Package> PackAsync(Domain.Router router);
}
