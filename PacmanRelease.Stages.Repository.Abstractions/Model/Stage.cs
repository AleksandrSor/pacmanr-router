using System;
using System.Collections.Generic;
using System.Text;

namespace PacmanRelease.Stages.Repository.Abstractions
{
    public class Stage
    {
        public string Number { get; set; }
        public string Name { get; set; }
        public DateTime? LastModified { get; set; }
        public string Product { get; set; }
        public bool Deleted { get; set; }
        /// <summary>
        /// mark stage as a reference which components deployed for live
        /// </summary>
        public bool Reference { get; set; }
        /// <summary>
        /// disable editing
        /// </summary>
        public bool Protected { get; set; }
        /// <summary>
        /// Block patch from editing if it deployed on this stage
        /// </summary>
        public bool Blocking { get; set; }
        /// <summary>
        /// Stage owner
        /// </summary>
        public string Owner { get; set; }
        /// <summary>
        /// Upstream
        /// </summary>
        public string Upstream { get; set; }

        public override string ToString()
        {
            return $"{nameof(Stage)}:{Number}";
        }
    }

}
