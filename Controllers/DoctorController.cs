using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using SmartQueue.Data;
using SmartQueue.DTOs;
using SmartQueue.Models;
using System.Security.AccessControl;

namespace SmartQueue.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class DoctorController : ControllerBase
    {
        private readonly AppDbContext _context;

        public DoctorController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public ActionResult GetDoctor([FromQuery] string? search, [FromQuery] string? status)
        {
           var query = _context.Doctors.AsQueryable();
           if (!string.IsNullOrWhiteSpace(search))
           {
               query = query.Where(x => x.Name.Contains(search)); 
           }   
           if (!string.IsNullOrWhiteSpace(status))
           {
                query = query.Where(x => x.Status == status);    
           }               
            var data = query.ToList();    

             return Ok(new ApiResponse<List<Doctor>>   
              {  
                  Success = true,  
                  Message = "Doctor retrieved successfully",  
                  Data = data  
             });   
        } 
    }
}
