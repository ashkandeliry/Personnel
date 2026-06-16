using GetWay.Share.Model.Personel.Core.Model;
using HRBoxLibrary.Helper.Models;
using PersonelManagement.Core.Model.Context;
using Service.Core.DataSource;
using Personel.Core.Model;

namespace PersonelManagement.Core.DataSource
{
	public interface ITokenRepository : IRepository<Token>
	{
        Task<SPResult<Token_List_Model>> GetByParams(Token_List_Input_Model model);
    }
}

