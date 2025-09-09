using InvoiceMVC.Models;
using InvoiceMVC.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InvoiceMVC.Controllers
{
    public class InvoiceController : Controller
    {
        private readonly ApplicationDBContext context;

        public InvoiceController(ApplicationDBContext context)
        {
            this.context = context;
        }

        // List all invoices
        public async Task<IActionResult> Index()
        {
            var invoices = await this.context.Invoices.OrderByDescending(inv => inv.Id).ToListAsync();
            return View(invoices);
        }

        // GET: Create
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Create
        [HttpPost]
        public async Task<IActionResult> Create(InvoiceDto invoiceDto)
        {
            if (!ModelState.IsValid)
            {
                return View(invoiceDto);
            }

            var invoice = new Invoice
            {
                Number = invoiceDto.Number,
                Status = invoiceDto.Status,
                IssueDate = invoiceDto.IssueDate,
                DueDate = invoiceDto.DueDate,
                Service = invoiceDto.Service,
                UnitPrice = invoiceDto.UnitPrice,
                Quantity = invoiceDto.Quantity,
                ClientName = invoiceDto.ClientName,
                Email = invoiceDto.Email,
                Phone = invoiceDto.Phone,
                Address = invoiceDto.Address,
            };

            await context.Invoices.AddAsync(invoice);   // ✅ use Invoices
            await context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: Edit
        public IActionResult Edit(int id)
        {
            var invoice = context.Invoices.Find(id);   // ✅ use Invoices
            if (invoice == null)
            {
                return RedirectToAction("Index");
            }

            var invoiceDto = new InvoiceDto
            {
                Number = invoice.Number,
                Status = invoice.Status,
                IssueDate = invoice.IssueDate,
                DueDate = invoice.DueDate,
                Service = invoice.Service,
                UnitPrice = invoice.UnitPrice,
                Quantity = invoice.Quantity,
                ClientName = invoice.ClientName,
                Email = invoice.Email,
                Phone = invoice.Phone,
                Address = invoice.Address,
            };

            ViewBag.InvoiceId = invoice.Id;

            return View(invoiceDto);
        }

        // POST: Edit
        [HttpPost]
        public IActionResult Edit(int id, InvoiceDto invoiceDto)
        {
            var invoice = context.Invoices.Find(id);   // ✅ use Invoices
            if (invoice == null)
            {
                return RedirectToAction("Index");
            }

            if (!ModelState.IsValid)
            {
                return View(invoiceDto);
            }

            invoice.Number = invoiceDto.Number;
            invoice.Status = invoiceDto.Status;
            invoice.IssueDate = invoiceDto.IssueDate;
            invoice.DueDate = invoiceDto.DueDate;
            invoice.Service = invoiceDto.Service;
            invoice.UnitPrice = invoiceDto.UnitPrice;
            invoice.Quantity = invoiceDto.Quantity;
            invoice.ClientName = invoiceDto.ClientName;
            invoice.Email = invoiceDto.Email;
            invoice.Phone = invoiceDto.Phone;
            invoice.Address = invoiceDto.Address;

            context.SaveChanges();

            return RedirectToAction("Index");
        }

        // Delete
        public IActionResult Delete(int id)
        {
            var invoice = context.Invoices.Find(id);   // ✅ use Invoices
            if (invoice == null)
            {
                return RedirectToAction("Index");
            }

            context.Invoices.Remove(invoice);   // ✅ use Invoices
            context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}
