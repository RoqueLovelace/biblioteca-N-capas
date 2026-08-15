using DESAFIO_1.BL.Interfaces;
using DESAFIO_1.Entities.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace DESAFIO_1.Web.Controllers
{
    public class LibroController(
        ILibroService libroService, 
        IAutorService autorService, 
        ICategoriaService categoriaService) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var libros = await libroService.GetAllLibrosAsync();
            return View(libros);
        }

        public async Task<IActionResult> Create()
        {
            await PopulateViewBags();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(LibroDto dto)
        {
            ModelState.Remove(nameof(dto.LibroID));
            ModelState.Remove("Autor");
            ModelState.Remove("Categoria");

            if (ModelState.IsValid)
            {
                var result = await libroService.InsertLibroAsync(dto);
                if (result > 0)
                {
                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError(string.Empty, "Ocurrió un error al guardar el libro en la base de datos.");
            }
            await PopulateViewBags(dto.AutorID, dto.CategoriaID);
            return View(dto);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var libro = await libroService.GetLibroByIdAsync(id);
            if (libro == null) return NotFound();

            await PopulateViewBags(libro.AutorID, libro.CategoriaID);
            return View(libro);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, LibroDto dto)
        {
            if (id != dto.LibroID) return BadRequest();

            ModelState.Remove("Autor");
            ModelState.Remove("Categoria");

            if (ModelState.IsValid)
            {
                var result = await libroService.UpdateLibroAsync(dto);
                if (result != null)
                {
                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError(string.Empty, "Ocurrió un error al actualizar el libro.");
            }

            await PopulateViewBags(dto.AutorID, dto.CategoriaID);
            return View(dto);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var libro = await libroService.GetLibroByIdAsync(id);
            if (libro == null) return NotFound();
            return View(libro);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await libroService.DeleteLibroAsync(id);
            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateViewBags(int? autorId = null, int? categoriaId = null)
        {
            var autores = await autorService.GetAllAutoresAsync();
            var categorias = await categoriaService.GetAllCategoriasAsync();

            ViewBag.AutorID = new SelectList(autores, "AutorID", "NombreCompleto", autorId);
            ViewBag.CategoriaID = new SelectList(categorias, "CategoriaID", "Nombre", categoriaId);
        }
    }
}