using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using renjibackend.Data;
using renjibackend.DTO;



namespace renjibackend.APIControllers
{
    [ApiController]
    [Route("api/sop-maintenance")]
    public class SOPController : ControllerBase
    {
        private readonly IrsdbContext _db;


        public SOPController(IrsdbContext db)
        {
            this._db = db;
        }

        //[HttpGet("get")]
        //[Authorize]
        //public async Task<IActionResult> GetSOPMaintenance(CancellationToken cancellationToken)
        //{
        //    Response response = new Response();

        //    try
        //    {



        //    }
        //    catch(Exception err)
        //    {

        //    }

        //}



    }
}
