using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProviderAssignmentStarter.Data;
using ProviderAssignmentStarter.Models;

namespace ProviderAssignmentStarter.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LicensesController : ControllerBase
    {
        private readonly ProviderContext _context;
        private readonly ILogger<LicensesController> _logger;

        public LicensesController(ProviderContext context, ILogger<LicensesController> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// Get all active licenses (excludes soft-deleted)
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<License>>> GetLicenses()
        {
            try
            {
                var licenses = await _context.Licenses
                    .Include(l => l.Provider)
                    .ToListAsync();
                return Ok(licenses);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving licenses");
                return StatusCode(500, new { message = "Error retrieving licenses", error = ex.Message });
            }
        }

        /// <summary>
        /// Get licenses for a specific provider
        /// </summary>
        [HttpGet("provider/{providerId}")]
        public async Task<ActionResult<IEnumerable<License>>> GetLicensesByProvider(int providerId)
        {
            try
            {
                var provider = await _context.Providers.FindAsync(providerId);
                if (provider == null)
                {
                    return NotFound(new { message = "Provider not found" });
                }

                var licenses = await _context.Licenses
                    .Where(l => l.ProviderId == providerId)
                    .Include(l => l.Provider)
                    .ToListAsync();

                return Ok(licenses);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error retrieving licenses for provider {providerId}");
                return StatusCode(500, new { message = "Error retrieving licenses", error = ex.Message });
            }
        }

        /// <summary>
        /// Get a specific license by ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<License>> GetLicense(int id)
        {
            try
            {
                var license = await _context.Licenses
                    .Include(l => l.Provider)
                    .FirstOrDefaultAsync(l => l.Id == id);

                if (license == null)
                {
                    return NotFound(new { message = "License not found" });
                }

                return Ok(license);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error retrieving license {id}");
                return StatusCode(500, new { message = "Error retrieving license", error = ex.Message });
            }
        }

        /// <summary>
        /// Create a new license for a provider
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<License>> CreateLicense(License license)
        {
            try
            {
                var provider = await _context.Providers.FindAsync(license.ProviderId);
                if (provider == null)
                {
                    return BadRequest(new { message = "Provider not found" });
                }

                if (string.IsNullOrWhiteSpace(license.LicenseNumber))
                {
                    return BadRequest(new { message = "License number is required" });
                }

                license.CreatedDate = DateTime.UtcNow;
                license.IsDeleted = false;

                // Set status based on expiration date
                if (license.ExpirationDate < DateTime.UtcNow)
                {
                    license.Status = "Expired";
                }

                _context.Licenses.Add(license);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetLicense), new { id = license.Id }, license);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating license");
                return StatusCode(500, new { message = "Error creating license", error = ex.Message });
            }
        }

        /// <summary>
        /// Update an existing license
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateLicense(int id, License license)
        {
            try
            {
                if (id != license.Id)
                {
                    return BadRequest(new { message = "ID mismatch" });
                }

                var existingLicense = await _context.Licenses.FindAsync(id);
                if (existingLicense == null)
                {
                    return NotFound(new { message = "License not found" });
                }

                existingLicense.LicenseType = license.LicenseType;
                existingLicense.LicenseNumber = license.LicenseNumber;
                existingLicense.Status = license.Status;
                existingLicense.IssuedDate = license.IssuedDate;
                existingLicense.ExpirationDate = license.ExpirationDate;
                existingLicense.UpdatedDate = DateTime.UtcNow;

                _context.Licenses.Update(existingLicense);
                await _context.SaveChangesAsync();

                return Ok(existingLicense);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error updating license {id}");
                return StatusCode(500, new { message = "Error updating license", error = ex.Message });
            }
        }

        /// <summary>
        /// Soft delete a license
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteLicense(int id)
        {
            try
            {
                var license = await _context.Licenses.FindAsync(id);
                if (license == null)
                {
                    return NotFound(new { message = "License not found" });
                }

                license.IsDeleted = true;
                license.DeletedDate = DateTime.UtcNow;

                _context.Licenses.Update(license);
                await _context.SaveChangesAsync();

                return Ok(new { message = "License soft-deleted successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error deleting license {id}");
                return StatusCode(500, new { message = "Error deleting license", error = ex.Message });
            }
        }

        /// <summary>
        /// Get all soft-deleted licenses (for audit purposes)
        /// </summary>
        [HttpGet("deleted/all")]
        public async Task<ActionResult<IEnumerable<License>>> GetDeletedLicenses()
        {
            try
            {
                var licenses = await _context.Licenses
                    .IgnoreQueryFilters()
                    .Where(l => l.IsDeleted)
                    .Include(l => l.Provider)
                    .ToListAsync();
                return Ok(licenses);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving deleted licenses");
                return StatusCode(500, new { message = "Error retrieving deleted licenses", error = ex.Message });
            }
        }

        /// <summary>
        /// Get all expired licenses
        /// </summary>
        [HttpGet("expired")]
        public async Task<ActionResult<IEnumerable<License>>> GetExpiredLicenses()
        {
            try
            {
                var expiredLicenses = await _context.Licenses
                    .Where(l => l.ExpirationDate < DateTime.UtcNow)
                    .Include(l => l.Provider)
                    .ToListAsync();
                return Ok(expiredLicenses);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving expired licenses");
                return StatusCode(500, new { message = "Error retrieving expired licenses", error = ex.Message });
            }
        }
    }
}
