using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Messaging.Core.Model
{
    public class CreateUserEnvTypeVM
    {
        public Guid Id { get; set; }
        public Guid EnvId { get; set; }
        public string Name { get; set; }
        public string LastName { get; set; }
        public bool IsSuperUser { get; set; } = false;
        public string Bio { get; set; }
        public string Phone { get; set; }
        public string Password { get; set; }
        public int? OrganId { get; set; } = null;
    }

    public class EditUserEnvTypeVM
    {
        public string Name { get; set; }
        public string LastName { get; set; }
        public string Bio { get; set; }
        public string Password { get; set; }
        public string Phone { get; set; }
        public int? OrganId { get; set; } = null;
    }
}
