using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TechMoveSolution.Data;
using TechMoveSolution.Models;
using TechMoveSolution.Services;

namespace TechMoveSolution.Controllers
{
    public class ServiceRequestsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly CurrencyService _currencyService;

        public ServiceRequestsController(
            ApplicationDbContext context,
            CurrencyService currencyService)
        {
            _context = context;
            _currencyService = currencyService;
        }

        // GET: Create
        public IActionResult Create()
        {
            ViewBag.Contracts = _context.Contracts.ToList();
            return View();
        }

        // POST: Create
        [HttpPost]
        public async Task<IActionResult> Create(ServiceRequest request)
        {
            var contract = await _context.Contracts.FindAsync(request.ContractId);

            if (contract == null ||
                contract.Status == "Expired" ||
                contract.Status == "OnHold")
            {
                ModelState.AddModelError("", "Contract is not active.");
                return View(request);
            }

            var rate = await _currencyService.GetUsdToZarRate();

            request.CostZAR = request.CostUSD * rate;
            request.Status = "Pending";

            _context.ServiceRequests.Add(request);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: List
        public async Task<IActionResult> Index()
        {
            var data = await _context.ServiceRequests
                .Include(s => s.Contract)
                .ToListAsync();

            return View(data);
        }
    }
}
