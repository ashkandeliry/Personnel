using HRBoxLibrary.Helper.Attributes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Service.Api.Controllers
{
    /// <summary>
    /// Base Controller 
    /// </summary>
    //[Authorization]must be
    [AllowAnonymous]
    [Route("api/v{version:apiversion}/[controller]")]
    public class BaseController : CoreApiResponse.BaseController
    {
        #region Protected Members
        private string GetInnerException(Exception ex)
        {
            if (ex.InnerException != null)
            {
                return
                    $"{ex.InnerException.Message + "( \n " + ex.Message + " \n )"} > {GetInnerException(ex.InnerException)} ";
            }
            return string.Empty;
        }
        #endregion
    }
}