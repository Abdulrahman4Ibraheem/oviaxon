using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Domain.Secrets.Options.HashiCorpVault
{
    public class HashiCorpVaultOptions
    {
        public string Address { get; set; } = "http://localhost:8200";
        public string? Token { get; set; }
        public string? RoleId { get; set; }
        public string? SecretId { get; set; }
        public string MountPoint { get; set; } = "secret";
    }

}
