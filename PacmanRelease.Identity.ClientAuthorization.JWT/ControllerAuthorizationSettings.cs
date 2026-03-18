using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;

namespace PacmanRelease.Identity.ClientAuthorization.JWT
{
    public class ControllerAuthorizationSettings
    {
        public Dictionary<string,SpecificControllerAuthorizationSettings> AuthorizationShemes { get; set; }

        public string DefaultSchemeName
        {
            get 
            {
                var scheme = AuthorizationShemes.FirstOrDefault(s => s.Value != null && s.Value.Default );
                if (scheme.Value == null)
                {
                    return null;
                }
                return scheme.Key;
            }
        }

        public class SpecificControllerAuthorizationSettings
        {
            public string Audience { get; set; }
            public string SharedKey { get; set; }
            public bool Default { get; set; }
        }
    }
}
