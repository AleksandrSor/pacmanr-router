using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace PacmanRelease.Stages.Repository.Abstractions
{

    public interface IStageRepository
    {
        public enum SwitchSearchOptions
        {
            Reference,
            Protected,
            Blocking
        }

        public Task<Stage> GetAsync(string stageNumber);
        public Task<IEnumerable<Stage>> GetByProductAsync(
            string productName);
        public Task<IEnumerable<Stage>> GetByProductAsync(
            string productName, SwitchSearchOptions options);
    }
}
