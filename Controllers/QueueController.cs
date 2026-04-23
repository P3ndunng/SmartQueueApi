using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using SmartQueue.Data;
using SmartQueue.DTOs;
using SmartQueue.Models;
using Microsoft.AspNetCore.Authorization;

namespace SmartQueue.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    public class QueueController : ControllerBase
    {

        private readonly AppDbContext _context;
        public QueueController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]

        public IActionResult CreateQueue([FromBody] CreateQueueRequest request)
        {
            var doctor = _context.Doctors.FirstOrDefault(d => d.DoctorID == request.DoctorID);

            if (doctor == null)
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Doctor not found",
                    Data = null
                });
            }

            if (doctor.Status != "Available")
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Doctor is unavailable",
                    Data = null
                });
            }

            var patient = _context.Patients.FirstOrDefault(p => p.PatientID == request.PatientID);

            if (patient == null)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Patient not found",
                    Data = null
                });
            }
            var today = DateTime.Today;

            var activeQueue = _context.Queues.FirstOrDefault(q =>
                q.PatientID == request.PatientID &&
                q.QueueDate == today &&
                (q.Status == "Waiting" || q.Status == "Called"));

            if (activeQueue != null)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Patient already has an active queue",
                    Data = null
                });
            }

            int nextQueueNumber = _context.Queues
                .Where(q => q.DoctorID == request.DoctorID && q.QueueDate == today)
                .Select(q => (int?)q.QueueNumber)
                .Max() ?? 0;
            nextQueueNumber++;

            if (nextQueueNumber > doctor.QueueLimit)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Queue limit has been reached",
                    Data = null
                });
            }

            var queue = new Queue
            {
                DoctorID = request.DoctorID,
                PatientID = request.PatientID,
                QueueNumber = nextQueueNumber,
                QueueDate = today,
                Status = "Waiting",
                CreatedAt = DateTime.Now
            };

            _context.Queues.Add(queue);
            _context.SaveChanges();

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Queue created successfully",
                Data = new
                {
                    queue.QueueID,
                    queue.DoctorID,
                    queue.PatientID,
                    queue.QueueNumber,
                    queue.QueueDate,
                    queue.Status
                }
            });

        }
        [HttpGet("by-doctor/{doctorID}")]

        public IActionResult GetQueueByDoctor(int doctorID)
        {
            var queue = _context.Queues
                .Include(x => x.Doctor)
                .Include(x => x.Patient)
                .Where(x => x.DoctorID == doctorID && 
                    (x.Status == "Waiting" || x.Status == "Called"))
                .ToList();
            if (!queue.Any())
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = "No queue for this doctor",
                    Data = null
                });
            }

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Queue found",
                Data = queue.Select( q=> new
                {
                    q.QueueID,
                    q.DoctorID,
                    q.PatientID,
                    q.QueueNumber,
                    q.Status,
                    q.CreatedAt,
                    DoctorName = q.Doctor!.Name,
                    PatientName = q.Patient!.FullName,
                })
            });
        }
        [HttpPut("{id}/finish")]

        public IActionResult FinishQueue(int id)
        {
            var queue = _context.Queues.FirstOrDefault(x => x.QueueID == id);
            if (queue == null)
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Queue not found",
                    Data= null
                });
            }

            var doctor = _context.Doctors.FirstOrDefault( x => x.DoctorID == queue.DoctorID);
            if (doctor == null)
            {
                return Ok(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Doctor not found",
                    Data = null
                });
            }
            queue.Status = "Completed";
            _context.SaveChanges();

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Queue finished successfully",
                Data = null
            });
        }
        [HttpGet]
        
        public IActionResult GetQueue([FromQuery] string? search, [FromQuery] string? status)
        {
            var query = _context.Queues
                .Include(x => x.Doctor)
                .Include(x => x.Patient)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(x => 
                    x.Doctor!.Name.Contains(search) ||
                    x.Patient!.FullName.Contains(search));
            }
            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(x => x.Status == status);
            }
            var data = query.Select(r => new
            {
                r.QueueID,
                DoctorName = r.Doctor!.Name,
                PatientName = r.Patient!.FullName,
                r.QueueNumber,
                r.QueueDate,
                r.Status,
                CreatedAt = r.CreatedAt,
            }).ToList();

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Queue retrieved successfully",
                Data = data
            });
        }

        [HttpGet("active/{patientID}")]
        public IActionResult GetActiveQueue(int patientID)
        {
            var queue = _context.Queues
                .Include(x => x.DoctorID)
                .Include (x => x.PatientID)
                .FirstOrDefault(x => 
                x.PatientID == patientID &&
                (x.Status == "Waiting" || x.Status == "Called"));

            if (queue == null)
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = "No active queue found.",
                    Data = null
                });
            }

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Active queue retrieved successfully.",
                Data = new
                {
                    queue.QueueID,
                    queue.QueueNumber, 
                    queue.QueueDate,
                    queue.Status,
                    DoctorName =  queue.Doctor!.Name,
                    PatientName = queue.Patient!.FullName,
                }
            });
        }
        [HttpGet("history/{patientID}")]
        public IActionResult GetQueueHistory(int patientID)
        {
            var queue = _context.Queues
                .Include(x => x.DoctorID)
                .Where(x => x.PatientID == patientID &&
                        (x.Status == "Completed" || x.Status == "Skipped"))
                .OrderByDescending(x => x.QueueDate)
                .ToList();
            if (!queue.Any())
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = "No queue history found.",
                    Data = null
                });
            }

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Queue history retrieved successfully",
                Data = queue.Select(q => new
                {
                    q.QueueID,
                    q.QueueNumber, 
                    q.QueueDate,
                    q.Status,
                    DoctorName = q.Doctor!.Name,
                })
            });
        }

        [Authorize(Roles ="Admin")]
        [HttpPut]
        public IActionResult CallQueue(int id)
        {
            var queue = _context.Queues.FirstOrDefault(x => x.QueueID == id);
            if (queue == null)
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Queue not found.",
                    Data = null
                });
            }
            queue.Status = "Called";
            _context.SaveChanges();

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Queue called successfully",
                Data = null
            });
        }

        [Authorize(Roles ="Admin")]
        [HttpPut("skip/{id}")]
        public IActionResult SkipQueu(int id)
        {
            var queue = _context.Queues.FirstOrDefault(x => x.QueueID == id);
            if (queue == null)
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Queue not found.",
                    Data = null

                });
            }
            queue.Status = "Skipped";
            _context.SaveChanges();

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Queue skipped succesfully.",
                Data = null
            });
        }
    }
}
