using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GetWay.Share.Model.Personel.Core.Model
{
    public class CreateRoleBaseInfoVM
    {
        public int? ParrentId { get; set; }

        public string KeyName { get; set; } = null!;

        public string PersianName { get; set; } = null!;
    }
    
    public class UpdateRoleBaseInfoVM
    {
        public int Id { get; set; }

        public int? ParrentId { get; set; }

        public string KeyName { get; set; } = null!;

        public string PersianName { get; set; } = null!;
    }
    
    public class RoleBaseInfoDto
    {
        public int Id { get; set; }

        public int? ParrentId { get; set; }

        public string KeyName { get; set; } = null!;

        public string PersianName { get; set; } = null!;
    }
    public class RoleBaseInfoListVM
    {
        public int? Page_Index { get; set; }
        
        public int? Page_Size { get; set; }

        public string? KeyName { get; set; }
    }

}
