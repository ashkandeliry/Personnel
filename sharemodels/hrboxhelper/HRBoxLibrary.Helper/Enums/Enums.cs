using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRBoxLibrary.Helper.Enum
{
    public enum Language : byte
    {
        Unknown,
        Persian,
        English,
        Arabic,
        Turkish
    }
    public enum ModifiersActions
    {
        Unknown,
        Add,
        Update,
        Remove
    }
    public enum ApiResultStatusCode
    {
        [Display(Name = "عملیات با موفقیت انجام شد")]
        Success = 0,

        [Display(Name = "خطایی در سرور رخ داده است")]
        ServerError = 1,

        [Display(Name = "پارامتر های ارسالی معتبر نیستند")]
        BadRequest = 2,

        [Display(Name = "یافت نشد")]
        NotFound = 3,

        [Display(Name = "لیست خالی است")]
        ListEmpty = 4,

        [Display(Name = "خطایی در پردازش رخ داد")]
        LogicError = 5,

        [Display(Name = "خطای احراز هویت")]
        UnAuthorized = 6,

        [Display(Name = "خطای ناشناخته")]
        Forbidden = 7,

        [Display(Name = "خطای احراز هویت")]
        DotNetUnAuthorized = 401,

        [Display(Name = "با این شناسه یافت نشد")]
        EntityNotFound = 404
    }
    public enum ApiAction : byte
    {
        Unknown = 0,
        POST = 1,
        GET = 2
    }
    public enum ClaimToken : byte
    {
        UserId,
        OrganizationId,
        PositionId
    }
}
