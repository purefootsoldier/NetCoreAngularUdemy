using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Storage;
using NetCoreAngularUdemy.Server.Modelos;
using NetCoreAngularUdemy.Server.Modelos.ViewModels;
using NetCoreAngularUdemy.Server.Servicios;

namespace NetCoreAngularUdemy.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProductosController : ControllerBase
    {
        private IProductos productoServicio;
        private readonly ILogger<ProductosController> log;

        public ProductosController(IProductos productoServicio, ILogger<ProductosController> l)
        {
            this.productoServicio = productoServicio;
            this.log = l;
        }

        [HttpGet]
        public IActionResult DameProductos()
        {
            Resultado res = new Resultado();
            try
            {

                var lista = productoServicio.DameProductos();
                    res.ObjetoGenerico = lista;
            }
            catch (Exception error)
            {
                
                res.Error = "se produjo un error" + error.Message;
                log.LogError("se ha producido un error al obtener los libros" + error.ToString());
            }
            return Ok(res);

        }

        [HttpPost]
        public IActionResult AgregarPedido(PedidoViewModel p)
        {
            Resultado res = new Resultado();
            try
            {
                productoServicio.AgregarPedido(p);
            }
            catch (Exception error)
            {
                res.Error = "Se produjo un error al realizar el pedido" + error.Message;
                res.Texto = "Se produjo un error al realizar el pedido";
                log.LogError("Se produjo un error al realizar el pedido" + error.ToString());
            }
            return Ok(res);
        }
    }
}
