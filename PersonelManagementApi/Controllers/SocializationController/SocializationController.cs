using GetWay.Share.Model;
using Microsoft.AspNetCore.Mvc;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Service;
using BaseController = Service.Api.Controllers.BaseController;
namespace PersonelManagement.Controllers
{
    [ApiVersion("1.0")]
    [ApiExplorerSettings(GroupName = "v1")]
    [ApiController]
    public class SocializationController : BaseController
    {
        //private readonly IUserContractService _service;
        //public SocializationController(IUserContractService service) //: base(service)
        //{
        //    _service = service;
        //}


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
            //var result = await _service.GetAsync(id, cancellationToken);
            //if (result == null)
            //    return NotFound(SystemGeneralMessage.NotFound);
            return Ok(socializationDetaileDTO);
        }


        [HttpGet]
        [Route("List")]
        public async Task<IActionResult> PagedList([FromQuery] SocializationListFilterVM dto, [FromQuery] int? pageSize, [FromQuery] int? pageIndex, CancellationToken cancellationToken)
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

            //var result = await _service.ListAsync(dto, pageSize, pageIndex, cancellationToken);
            //if (result == null)
            //    return NotFound(SystemGeneralMessage.NotFound);
            return Ok(res);
        }

    }
}

