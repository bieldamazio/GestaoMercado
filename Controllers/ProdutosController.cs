using GestaoMercado.Data;
using GestaoMercado.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GestaoMercado.Controllers
{
    public class ProdutosController : Controller
    {
        private AppDbContext _context;
        public ProdutosController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var produtos = _context.Produtos.ToList();
            return View(produtos);
        }

        public IActionResult Create()
        {
            ViewBag.CategoriaId = new SelectList(_context.Categorias, "Id", "Nome");
            ViewBag.FornecedorId = new SelectList(_context.Fornecedores, "Id", "Nome");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Produto produto)
        {
            if (ModelState.IsValid)
            {
                _context.Produtos.Add(produto);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.CategoriaId = new SelectList(_context.Categorias, "Id", "Nome", produto.CategoriaId);
            ViewBag.FornecedorId = new SelectList(_context.Fornecedores, "Id", "Nome", produto.FornecedorId);
            return View(produto);
        }

        public IActionResult Edit(int id)
        {
            var produto = _context.Produtos.Find(id);
            ViewBag.CategoriaId = new SelectList(_context.Categorias, "Id", "Nome");
            ViewBag.FornecedorId = new SelectList(_context.Fornecedores, "Id", "Nome");
            return View(produto);
        }

        [HttpPost]
        public IActionResult Edit(Produto produto)
        {
            _context.Produtos.Update(produto);
            _context.SaveChanges();

            ViewBag.CategoriaId = new SelectList(_context.Categorias, "Id", "Nome", produto.CategoriaId);
            ViewBag.FornecedorId = new SelectList(_context.Fornecedores, "Id", "Nome", produto.FornecedorId);

            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            return View();
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteA(int id)
        {
            var produto = _context.Produtos.Find(id);
            if (produto == null)
            {
                return NotFound();
            }
            _context.Produtos.Remove(produto);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}