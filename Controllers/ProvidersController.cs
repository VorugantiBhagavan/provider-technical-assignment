using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProviderAssignmentStarter.Data;
using ProviderAssignmentStarter.Models;

namespace ProviderAssignmentStarter.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProvidersController : ControllerBase
    {
        private readonly ProviderContext _context;
        private readonly ILogger<ProvidersController> _logger;

        public ProvidersController(ProviderContext context, ILogger<ProvidersController> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// Get all active providers (excludes soft-deleted)
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Provider>>> GetProviders()
        {
            try
            {
                var providers = await _context.Providers
                    .Include(p => p.Licenses)
                    .ToListAsync();
                return Ok(providers);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving providers");
                return StatusCode(500, new { message = "Error retrieving providers", error = ex.Message });
            }
        }

        /// <summary>
        /// Get a specific provider by ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<Provider>> GetProvider(int id)
        {
            try
            {
                var provider = await _context.Providers
                    .Include(p => p.Licenses)
                    .FirstOrDefaultAsync(p => p.Id == id);

                if (provider == null)
                {
                    return NotFound(new { message = "Provider not found" });
                }

                return Ok(provider);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error retrieving provider {id}");
                return StatusCode(500, new { message = "Error retrieving provider", error = ex.Message });
            }
        }

        /// <summary>
        /// Create a new provider
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<Provider>> CreateProvider(Provider provider)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(provider.Name))
                {
                    return BadRequest(new { message = "Provider name is required" });
                }

                provider.CreatedDate = DateTime.UtcNow;
                provider.IsDeleted = false;

                _context.Providers.Add(provider);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetProvider), new { id = provider.Id }, provider);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating provider");
                return StatusCode(500, new { message = "Error creating provider", error = ex.Message });
            }
        }

        /// <summary>
        /// Update an existing provider
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProvider(int id, Provider provider)
        {
            try
            {
                if (id != provider.Id)
                {
                    return BadRequest(new { message = "ID mismatch" });
                }

                var existingProvider = await _context.Providers.FindAsync(id);
                if (existingProvider == null)
                {
                    return NotFound(new { message = "Provider not found" });
                }

                existingProvider.Name = provider.Name;
                existingProvider.ProviderType = provider.ProviderType;
                existingProvider.Status = provider.Status;
                existingProvider.ContactEmail = provider.ContactEmail;
                existingProvider.ContactPhone = provider.ContactPhone;
                existingProvider.Address = provider.Address;
                existingProvider.County = provider.County;
                existingProvider.UpdatedDate = DateTime.UtcNow;

                _context.Providers.Update(existingProvider);
                await _context.SaveChangesAsync();

                return Ok(existingProvider);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error updating provider {id}");
                return StatusCode(500, new { message = "Error updating provider", error = ex.Message });
            }
        }

        /// <summary>
        /// Soft delete a provider (marks as deleted without removing from database)
        /// Also soft-deletes all associated licenses
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProvider(int id)
        {
            try
            {
                var provider = await _context.Providers
                    .Include(p => p.Licenses)
                    .FirstOrDefaultAsync(p => p.Id == id);
                if (provider == null)
                {
                    return NotFound(new { message = "Provider not found" });
                }

                provider.IsDeleted = true;
                provider.DeletedDate = DateTime.UtcNow;

                // Soft-delete all associated licenses
                foreach (var license in provider.Licenses)
                {
                    license.IsDeleted = true;
                    license.DeletedDate = DateTime.UtcNow;
                    _context.Licenses.Update(license);
                }

                _context.Providers.Update(provider);
                await _context.SaveChangesAsync();

                return Ok(new { message = "Provider soft-deleted successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error deleting provider {id}");
                return StatusCode(500, new { message = "Error deleting provider", error = ex.Message });
            }
        }

        /// <summary>
        /// Get all soft-deleted providers (for audit purposes)
        /// </summary>
        [HttpGet("deleted/all")]
        public async Task<ActionResult<IEnumerable<Provider>>> GetDeletedProviders()
        {
            try
            {
                var providers = await _context.Providers
                    .IgnoreQueryFilters()
                    .Where(p => p.IsDeleted)
                    .Include(p => p.Licenses)
                    .ToListAsync();
                return Ok(providers);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving deleted providers");
                return StatusCode(500, new { message = "Error retrieving deleted providers", error = ex.Message });
            }
        }
    }
}
