using PersonelManagement.Core.Model.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonelManagement.Core.Model.Models
{
    public class PendingUserDto
    {
        public PendingUserDto()
        {
            
        }
        public PendingUserDto(PersonelManagement.Core.Model.Context.User user, UserDetail userDetail, PersonelManagement.Core.Model.Context.UserOrganization userOrganization, Organization organization)
        {
            User = user;
            UserDetail = userDetail;
            Organization = organization;
            UserOrganization = userOrganization;
        }
        public PersonelManagement.Core.Model.Context.User User { get; set; }
        public UserDetail UserDetail { get; set; }
        public PersonelManagement.Core.Model.Context.UserOrganization UserOrganization { get; set; }
        public Organization Organization { get; set; }
    }
}
