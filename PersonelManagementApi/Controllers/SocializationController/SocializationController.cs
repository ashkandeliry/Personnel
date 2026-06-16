using GetWay.Share.Model.GeneralModels;
using Microsoft.AspNetCore.Mvc;
using Personel.Core.Model;

namespace PersonelManagement.Controllers
{
    [ApiVersion("1.0")]
    [ApiExplorerSettings(GroupName = "v1")]
    [ApiController]
    public class SocializationController : BaseController
    {

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> Get([FromRoute] long id, CancellationToken cancellationToken)
        {
            List<SocializationDetaileList> det = new List<SocializationDetaileList>();
            det.Add(new SocializationDetaileList
            {
                Description = "description",
                DueDate = DateTime.Now,
                Id = 1,
                SendDate = DateTime.Now,
                Time = "12:30",
                Title = "Item1"
            });
            det.Add(new SocializationDetaileList
            {
                Description = "description",
                DueDate = DateTime.Now,
                Id = 1,
                SendDate = DateTime.Now,
                Time = "12:30",
                Title = "Item2"
            });
            SocializationDetaileDTO socializationDetaileDTO = new SocializationDetaileDTO
            {
                SocializationName = "Test",
                Detail = new List<SocializationDetaileList>()
            };
            socializationDetaileDTO.Detail.AddRange(det);

            return Ok(socializationDetaileDTO);
        }


        [HttpGet]
        [Route("List")]
        public async Task<IActionResult> PagedList([FromQuery] SocializationListFilterVM dto, CancellationToken cancellationToken)
        {
            List<SocializationListDTO> res = new List<SocializationListDTO>();
            res.Add(new SocializationListDTO
            {
               Date = DateTime.Now,
               Id = 1,
               Name = "Test1"
            });
            
            res.Add(new SocializationListDTO
            {
               Date = DateTime.Now,
               Id = 2,
               Name = "Test2"
            });
            
            res.Add(new SocializationListDTO
            {
               Date = DateTime.Now,
               Id = 3,
               Name = "Test3"
            });

            return Ok(res);
        }

    }
}

