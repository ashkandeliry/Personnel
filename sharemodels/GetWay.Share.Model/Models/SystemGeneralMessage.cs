using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GetWay.Share.Model
{
    public static class SystemGeneralMessage
    {
        public static string Success { get; set; } = "عملیات با موفقیت انجام شد";
        public static string Error { get; set; } = "خطا در انجام عملیات";
        public static string NotFound { get; set; } = "موردی یافت نشد";
    }
}
