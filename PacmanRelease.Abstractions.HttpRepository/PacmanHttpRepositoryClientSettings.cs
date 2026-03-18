using System;
using System.Collections.Generic;
using System.Text;

namespace PacmanRelease.Abstractions.HttpRepository
{
    public abstract class PacmanHttpRepositoryClientSettings
    {
        public string ConnectionString { get; set; }
        public string AuthenticationMethod { get; set; }
        public string AuthenticationToken { get; set; }
    }
}
