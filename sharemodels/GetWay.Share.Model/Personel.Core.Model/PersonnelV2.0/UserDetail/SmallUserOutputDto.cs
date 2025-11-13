using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GetWay.Share.Model.Personel.Core.Model.PersonnelV2._0.UserDetail
{
    public class SmallUserOutputDto
    {
        public long UserID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public long? DefaultOrganizationId { get; set; }
        public string DisplayName
        {
            get { return this.FirstName + " " + this.LastName; }
        }
        public string CurentOrgRoleName { get; set; }
        public int? PersonnelCode { get; set; }
        private string nationalCode;
        private string mobile;
        public string NationalCode{ get; set; }
        public string? CurentOrgRoleNames { get; set; }
        public int PanelStatus { get; set; }
        public DateTime CreatedOnDate { get; set; }
        public DateTime? LastModifiedOnDate { get; set; }
        public string ProfileVersion { get; set; }
        public bool EsignState { get; set; }
        public string EsignExpiresAt { get; set; }
        public int State { get; set; }
        public string Mobile{ get; set; }
    }
}
