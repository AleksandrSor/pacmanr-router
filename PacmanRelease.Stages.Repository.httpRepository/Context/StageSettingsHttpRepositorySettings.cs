using PacmanRelease.Abstractions.HttpRepository;


namespace PacmanRelease.Stages.Repository.httpRepository
{
    public class StageSettingsHttpRepositorySettings : PacmanHttpRepositoryClientSettings
    {
        public string StageSettingsLocationString { get; set; }
    }
}
