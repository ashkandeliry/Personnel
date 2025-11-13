using PersonelManagement.Core.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GetWay.Share.Model.Personel.Core.Model.UserSkill.Response
{
    public class GetUserSkillPercentResponseDto
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public double UserPersent { get; set; }
    }
}
