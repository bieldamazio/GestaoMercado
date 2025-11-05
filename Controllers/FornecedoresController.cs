using GestaoMercado.Data;
using GestaoMercado.Models;
using Microsoft.AspNetCore.Mvc;

namespace GestaoMercado.Controllers
{
    public class FornecedorController : Controller
    {
        private AppDbContext _context;
        public FornecedorController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var fornecedores = _context.Fornecedores.ToList();
            return View(fornecedores);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Fornecedor fornecedor)
        {
            if (ModelState.IsValid)
            {
                _context.Fornecedores.Add(fornecedor);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            else
            {
                return View(fornecedor);
            }
        }

        public IActionResult Edit(int id)
        {
            var fornecedor = _context.Fornecedores.Find(id);
            return View(fornecedor);
        }

        [HttpPost]
        public IActionResult Edit(Fornecedor fornecedor)
        {
            _context.Fornecedores.Update(fornecedor);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            return View();
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteA(int id)
        {
            var fornecedor = _context.Fornecedores.Find(id);
            if (fornecedor == null)
            {
                return NotFound();
            }
            _context.Fornecedores.Remove(fornecedor);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}