using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SOMS_BL;
using SOMS_DAL;

namespace SOMS_APIServer.Controllers
{
    [Route("api/Services")]
    [ApiController]
    public class ServiceController : ControllerBase
    {
        [HttpGet("GetAllServices", Name = "GetAllServices")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<IEnumerable<ServiceDTO>> GetAllStudents()
        {
            List<ServiceDTO> ServicesList = clsService.GetAllServices();
            if (ServicesList.Count() == 0)
            {
                return NotFound("No Services Found!");
            }
            return Ok(ServicesList);
        }

        [HttpGet("{id}", Name = "GetServiceByID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<IEnumerable<ServiceDTO>> GetServiceByID(int id)
        {
            if (id < 0)
            {
                return BadRequest($"Not accepted ID {id}");
            }
            var service = clsService.Find((byte)id);
            if (service == null)
            {
                return NotFound($"Service with ID {id} not found.");
            }
            return Ok(service.ServiceInfo);
        }



        [HttpPost(Name = "AddService")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<ServiceDTO> AddService(ServiceDTO service)
        {
            if (service == null || string.IsNullOrEmpty(service.ServiceName) || service.Price < 0)
            {
                return BadRequest("Invalid service data.");
            }
            clsService newService = new clsService();
            newService.ServiceInfo = service;
            if (newService.Save())
            {
                service.ServiceID = newService.ServiceID;
                return CreatedAtRoute("GetServiceByID", new { id = service.ServiceID }, service);
            }
            else
            {
                return BadRequest("Failed to add service.");
            }
        }


        [HttpDelete("{id}", Name = "DeleteService")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult DeleteService(int id)
        {
            if (id < 1)
            {
                return BadRequest($"Not accepted ID {id}");
            }
            if (clsService.delete((byte)id))
            {
                return Ok($"Service with ID {id} deleted successfully.");
            }
            else
            {
                return NotFound($"Service with ID {id} not found.");
            }
        }

        [HttpPut("", Name = "UpdateService")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<ServiceDTO> UpdateService(ServiceDTO service)
        {
            if (service.ServiceID < 1 || service == null || string.IsNullOrEmpty(service.ServiceName) || service.Price < 0)
            {
                return BadRequest("Invalid service data.");
            }
            var existingService = clsService.Find((byte)service.ServiceID);
            if (existingService == null)
            {
                return NotFound($"Service with ID {service.ServiceID} not found.");
            }
            existingService.ServiceInfo = service;
            if (existingService.Save())
            {
                return Ok(existingService.ServiceInfo);
            }
            else
            {
                return BadRequest("Failed to update service.");
            }

        }




    }
}
