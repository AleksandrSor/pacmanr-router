using System;
using System.Threading.Tasks;

namespace PacmanR.Upstreams.Client.Model;

public interface IUpstreamClientRepository
{
    public Task<UpstreamClientModel> GetAsync(string name);
}