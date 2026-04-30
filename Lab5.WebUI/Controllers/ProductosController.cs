using Microsoft.AspNetCore.Mvc;
using Lab5.BL;
using Lab5.Data;

namespace Lab5.WebUI.Controllers
{
    public class ProductosController : Controller
    {
        private readonly IProductoRepository _repository;

        public ProductosController(IProductoRepository repository)
        {
            _repository = repository;
        }

        public IActionResult Index()
        {
            var productos = _repository.ObtenerTodos();
            return View(productos);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Producto producto)
        {
            if (ModelState.IsValid)
            {
                _repository.Agregar(producto);
                return RedirectToAction(nameof(Index));
            }
            return View(producto);
        }

        public IActionResult Edit(int id)
        {
            var producto = _repository.ObtenerPorId(id);
            if (producto == null) return NotFound();
            return View(producto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Producto producto)
        {
            if (ModelState.IsValid)
            {
                _repository.Actualizar(producto);
                return RedirectToAction(nameof(Index));
            }
            return View(producto);
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            _repository.Eliminar(id);
            return RedirectToAction(nameof(Index));
        }
    }
}