using System;
using System.Collections.Generic;
using System.Text;

namespace PacmanRelease.Stages.Repository.Abstractions
{
    public class StageSettings
    {
        public string Url { get; set; }
        public string AuthenticationMethod { get; set; }
        public string AuthenticationToken { get; set; }
        /// <summary>
        /// user for git authorization
        /// </summary>
        public string AuthenticationUser { get; set; }
        /// <summary>
        /// group id for new project 
        /// </summary>
        public string RecipientGroup { get; set; }
        /// <summary>
        /// default file for newly created project
        /// </summary>
        public string RecipientDefaultContent { get; set; }
        public string DockerRepository { get; set; }
        public int Facility { get; set; }
        /// <summary>
        /// Type of the stage
        /// Used for delivery
        /// </summary>
        public string StageType { get; set; }


        public override string ToString()
        {
            return $"{nameof(StageSettings)}:{Url}";
        }
    }
}
