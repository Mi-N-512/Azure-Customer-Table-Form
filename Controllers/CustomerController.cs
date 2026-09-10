using Microsoft.AspNetCore.Mvc;
using Azure.Data.Tables;
using WebToTable.Models;

namespace WebToTable.Controllers
{
    public class CustomerController : Controller
    {
        private readonly IConfiguration configuration;
        public CustomerController(IConfiguration configuration) { this.configuration = configuration; }

        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Customer customer)
        {
            if (ModelState.IsValid)
            {
                var table = new TableClient(StorageSettings.Require(configuration, "ConnectionString"), StorageSettings.Require(configuration, "TableName"));
                await table.CreateIfNotExistsAsync();
                await table.AddEntityAsync(customer);
                return RedirectToAction(nameof(Success));
            }
            return View(customer);
        }

        public IActionResult Success() {    
            return View();
        }

    }
}
