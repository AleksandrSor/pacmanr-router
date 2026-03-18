using PacmanRelease.Abstractions.HttpRepository;


namespace PacmanRelease.Stages.Repository.httpRepository
{
    public class StageHttpRepositorySettings : PacmanHttpRepositoryClientSettings
    {
        public string SearchByProdString { get; set; }
        public string SearchOptionsParamString { get; set; }
    }
}
