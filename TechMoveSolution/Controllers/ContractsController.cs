using Microsoft.AspNetCore.Mvc;
using TechMoveSolution.Data;
using Microsoft.EntityFrameworkCore;
using TechMoveSolution.Models;

namespace TechMoveSolution.Controllers
{
    public class ContractsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public ContractsController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // GET: Contracts
        public async Task<IActionResult> Index()
        {
            var contracts = await _context.Contracts
                .Include(c => c.Client)
                .ToListAsync();

            return View(contracts);
        }

        // GET: Create
        public IActionResult Create()
        {
            ViewBag.Clients = _context.Clients.ToList();
            return View();
        }

        // POST: Create + PDF upload
        [HttpPost]
        public async Task<IActionResult> Create(Contract contract, IFormFile file)
        {
            if (file != null)
            {
                var folder = Path.Combine(_env.WebRootPath, "uploads");

                if (!Directory.Exists(folder))
                    Directory.CreateDirectory(folder);

                var fileName = Guid.NewGuid() + ".pdf";
                var path = Path.Combine(folder, fileName);

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                contract.AgreementFilePath = "/uploads/" + fileName;
            }

            _context.Contracts.Add(contract);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // Download PDF
        public IActionResult Download(int id)
        {
            var contract = _context.Contracts.Find(id);

            if (contract == null || contract.AgreementFilePath == null)
                return NotFound();

            var path = Path.Combine(_env.WebRootPath,
                contract.AgreementFilePath.TrimStart('/'));

            var fileBytes = System.IO.File.ReadAllBytes(path);

            return File(fileBytes, "application/pdf", "Contract.pdf");
        }
    }
}
    