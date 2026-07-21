using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Web.Http;
using VentaPlus.WebApi.Data;
using VentaPlus.WebApi.Models;

namespace VentaPlus.WebApi.Controllers
{
    public class ProductosController : ApiController
    {
        private VentaPlusDbContext db = new VentaPlusDbContext();

        // GET api/productos
        public IHttpActionResult Get()
        {
            var productos = db.Productos.OrderBy(p => p.IdProducto).ToList();
            return Ok(productos);
        }

        // GET api/productos/1
        public IHttpActionResult Get(int id)
        {
            var producto = db.Productos.FirstOrDefault(p => p.IdProducto == id);
            if (producto == null)
            {
                return NotFound();
            }
            return Ok(producto);
        }

        // POST api/productos
        public IHttpActionResult Post(Producto nuevoProducto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            db.Productos.Add(nuevoProducto);
            db.SaveChanges();

            return Ok(nuevoProducto);
        }

        // PUT api/productos/1
        public IHttpActionResult Put(int id, Producto productoActualizado)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var producto = db.Productos.FirstOrDefault(p => p.IdProducto == id);
            if (producto == null)
            {
                return NotFound();
            }

            producto.Nombre = productoActualizado.Nombre;
            producto.Descripcion = productoActualizado.Descripcion;
            producto.Precio = productoActualizado.Precio;
            producto.Stock = productoActualizado.Stock;
            producto.Categoria = productoActualizado.Categoria;
            producto.Activo = productoActualizado.Activo;

            try
            {
                db.SaveChanges();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!db.Productos.Any(p => p.IdProducto == id))
                {
                    return NotFound();
                }
                throw;
            }

            return Ok(producto);
        }

        // DELETE api/productos/1
        public IHttpActionResult Delete(int id)
        {
            var producto = db.Productos.FirstOrDefault(p => p.IdProducto == id);
            if (producto == null)
            {
                return NotFound();
            }

            db.Productos.Remove(producto);
            db.SaveChanges();

            return Ok("Producto eliminado correctamente");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
