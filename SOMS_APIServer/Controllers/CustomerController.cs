using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SOMS_BL;
using SOMS_DAL;

namespace SOMS_APIServer.Controllers
{
    [Route("api/Customers")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        [HttpGet("GetAllCustomers",Name ="GetAllCustomers")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<IEnumerable<CustomerDTO>> GetAllCustomers()
        {
            List<CustomerDTO> CustomersList = clsCustomer.GetAllCustomers();
            if (CustomersList.Count() == 0)
            {
                return NotFound("No Customers Found!");
            }
            return Ok(CustomersList);
        }

        [HttpGet("{id}", Name = "GetCustomerByID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<IEnumerable<CustomerDTO>> GetCustomerByID(int id)
        {
            if (id < 0)
            {
                return BadRequest($"Not accepted ID {id}");
            }
            var customer = clsCustomer.Find(id);
            if (customer == null)
            {
                return NotFound($"Customer with ID {id} not found.");
            }
            return Ok(customer.CustomerInfo);
        }

        [HttpGet("{Email}", Name = "GetCustomerByEmail")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<IEnumerable<CustomerDTO>> GetCustomerByEmail(string Email)
        {
            if (string.IsNullOrEmpty(Email))
            {
                return BadRequest($"Not accepted Email {Email}");
            }
            var customer = clsCustomer.Find(Email);
            if (customer == null)
            {
                return NotFound($"Customer with Email {Email} not found.");
            }
            return Ok(customer.CustomerInfo);
        }

        [HttpPost(Name = "AddCustomer")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<CustomerDTO> AddCustomer(CustomerDTO customer)
        {
            if (customer == null || string.IsNullOrEmpty(customer.Name) || string.IsNullOrEmpty(customer.Email))
            {
                return BadRequest("Invalid customer data.");
            }
            clsCustomer newCustomer = new clsCustomer(customer);
            
            if (newCustomer.Save())
            {
                customer.CustomerID = newCustomer.CustomerID;
                return CreatedAtRoute("GetCustomerByID", new { id = customer.CustomerID }, customer);
            }
            return BadRequest("Failed to add customer.");
        }

        [HttpPut("", Name = "UpdateCustomer")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<CustomerDTO> UpdateCustomer(int id, CustomerDTO customer)
        {
            if (customer == null || id != customer.CustomerID || string.IsNullOrEmpty(customer.Name) || string.IsNullOrEmpty(customer.Email))
            {
                return BadRequest("Invalid customer data.");
            }
            var existingCustomer = clsCustomer.Find(id);
            if (existingCustomer == null)
            {
                return NotFound($"Service with ID {customer.CustomerID} not found.");
            }
            existingCustomer.Name = customer.Name;
            existingCustomer.Email = customer.Email;
            existingCustomer.ProjectTypeID = customer.ProjectTypeID;

            if (existingCustomer.Save())
            {
                return Ok(customer);
            }
            return BadRequest("Failed to update customer.");
        }

        [HttpDelete("{id}", Name = "DeleteCustomer")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult DeleteCustomer(int id)
        {
            if (id < 1)
            {
                return BadRequest($"Not accepted ID {id}");
            }
            var existingCustomer = clsCustomer.Find(id);
            if (existingCustomer == null)
            {
                return NotFound($"Customer with ID {id} not found.");
            }
            if (clsCustomerData.DeleteCustomer(id))
            {
                return Ok($"Customer with ID {id} deleted successfully.");
            }
            return BadRequest("Failed to delete customer.");
        }

    }
}
