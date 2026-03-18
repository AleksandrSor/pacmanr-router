using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace PacmanRelease.Stages.Repository.Abstractions
{
    public interface IStageSettingsRepository
    {
        Task<StageSettings> GetAsync(string stageNumber);
    }
}
