using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProviderAssignmentStarter.Data;
using ProviderAssignmentStarter.Models;

namespace ProviderAssignmentStarter.Controllers
{
    public class ProviderMvcController : Controller
    {
        private readonly ProviderContext _context;
        private readonly ILogger<ProviderMvcController> _logger;

        public ProviderMvcController(ProviderContext context, ILogger<ProviderMvcController> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// GET: ProviderMvc
        /// List all active (non-soft-deleted) providers with their license count
        /// </summary>
        public async Task<IActionResult> Index()
        {
            try
            {
                var providers = await _context.Providers
                    .Include(p => p.Licenses)
                    .ToListAsync();
                return View(providers);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving providers for Index");
                TempData["ErrorMessage"] = "Error retrieving providers";
                return RedirectToAction("Index", "Home");
            }
        }

        /// <summary>
        /// GET: ProviderMvc/Details/5
        /// Show provider details with their associated licenses
        /// </summary>
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            try
            {
                var provider = await _context.Providers
                    .Include(p => p.Licenses)
                    .FirstOrDefaultAsync(m => m.Id == id);

                if (provider == null)
                {
                    return NotFound();
                }

                return View(provider);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error retrieving provider {id} for Details");
                TempData["ErrorMessage"] = "Error retrieving provider";
                return RedirectToAction("Index");
            }
        }

        /// <summary>
        /// GET: ProviderMvc/Create
        /// Form to add a new provider
        /// </summary>
        public IActionResult Create()
        {
            return View();
        }

        /// <summary>
        /// POST: ProviderMvc/Create
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,County,ProviderType,Status,ContactEmail,ContactPhone,Address")] Provider provider)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    provider.CreatedDate = DateTime.UtcNow;
                    provider.IsDeleted = false;
                    
                    _context.Add(provider);
                    await _context.SaveChangesAsync();
                    
                    TempData["SuccessMessage"] = "Provider created successfully";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error creating provider");
                    ModelState.AddModelError("", "Error creating provider: " + ex.Message);
                }
            }
            return View(provider);
        }

        /// <summary>
        /// GET: ProviderMvc/Edit/5
        /// Form to edit an existing provider
        /// </summary>
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            try
            {
                var provider = await _context.Providers.FindAsync(id);
                if (provider == null)
                {
                    return NotFound();
                }
                return View(provider);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error retrieving provider {id} for Edit");
                TempData["ErrorMessage"] = "Error retrieving provider";
                return RedirectToAction("Index");
            }
        }

        /// <summary>
        /// POST: ProviderMvc/Edit/5
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,County,ProviderType,Status,ContactEmail,ContactPhone,Address")] Provider provider)
        {
            if (id != provider.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var existingProvider = await _context.Providers.FindAsync(id);
                    if (existingProvider == null)
                    {
                        return NotFound();
                    }

                    existingProvider.Name = provider.Name;
                    existingProvider.County = provider.County;
                    existingProvider.ProviderType = provider.ProviderType;
                    existingProvider.Status = provider.Status;
                    existingProvider.ContactEmail = provider.ContactEmail;
                    existingProvider.ContactPhone = provider.ContactPhone;
                    existingProvider.Address = provider.Address;
                    existingProvider.UpdatedDate = DateTime.UtcNow;

                    _context.Update(existingProvider);
                    await _context.SaveChangesAsync();
                    
                    TempData["SuccessMessage"] = "Provider updated successfully";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException ex)
                {
                    _logger.LogError(ex, $"Error updating provider {id}");
                    if (!ProviderExists(provider.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"Error updating provider {id}");
                    ModelState.AddModelError("", "Error updating provider: " + ex.Message);
                }
            }
            return View(provider);
        }

        /// <summary>
        /// GET: ProviderMvc/Delete/5
        /// Confirmation page for soft delete
        /// </summary>
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            try
            {
                var provider = await _context.Providers
                    .Include(p => p.Licenses)
                    .FirstOrDefaultAsync(m => m.Id == id);
                if (provider == null)
                {
                    return NotFound();
                }

                return View(provider);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error retrieving provider {id} for Delete confirmation");
                TempData["ErrorMessage"] = "Error retrieving provider";
                return RedirectToAction("Index");
            }
        }

        /// <summary>
        /// POST: ProviderMvc/Delete/5
        /// Soft delete a provider
        /// </summary>
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var provider = await _context.Providers
                    .Include(p => p.Licenses)
                    .FirstOrDefaultAsync(p => p.Id == id);
                    
                if (provider == null)
                {
                    return NotFound();
                }

                // Soft-delete the provider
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

                TempData["SuccessMessage"] = "Provider and associated licenses deleted successfully";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error deleting provider {id}");
                TempData["ErrorMessage"] = "Error deleting provider";
                return RedirectToAction("Delete", new { id = id });
            }
        }

        /// <summary>
        /// GET: ProviderMvc/ActiveWithActiveLicenses
        /// Show providers that are Active and have at least one Active license
        /// </summary>
        public async Task<IActionResult> ActiveWithActiveLicenses()
        {
            try
            {
                var providers = await _context.Providers
                    .Where(p => p.Status == "Active")
                    .Include(p => p.Licenses)
                    .Where(p => p.Licenses.Any(l => l.Status == "Active"))
                    .ToListAsync();

                return View("ActiveWithActiveLicenses", providers);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving active providers with active licenses");
                TempData["ErrorMessage"] = "Error retrieving data";
                return RedirectToAction("Index");
            }
        }

        /// <summary>
        /// GET: ProviderMvc/ActiveWithExpiredLicenses
        /// Show providers that are Active but have expired licenses
        /// </summary>
        public async Task<IActionResult> ActiveWithExpiredLicenses()
        {
            try
            {
                var providers = await _context.Providers
                    .Where(p => p.Status == "Active")
                    .Include(p => p.Licenses)
                    .Where(p => p.Licenses.Any(l => l.Status == "Expired" || l.ExpirationDate < DateTime.UtcNow))
                    .ToListAsync();

                return View("ActiveWithExpiredLicenses", providers);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving active providers with expired licenses");
                TempData["ErrorMessage"] = "Error retrieving data";
                return RedirectToAction("Index");
            }
        }

        private bool ProviderExists(int id)
        {
            return _context.Providers.Any(e => e.Id == id);
        }
    }
}
