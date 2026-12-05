using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Domain.Secrets.Options.Kubernetes
{
    // ---- Kubernetes ----
    public class KubernetesOptions
    {
        public string MountPath { get; set; } = "/etc/secrets";
    }

}
