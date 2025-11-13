using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NetCoreAngularUdemy.Server.Modelos;
using NetCoreAngularUdemy.Server.Modelos.ViewModels;
using NetCoreAngularUdemy.Server.Servicios;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace NetCoreAngularUdemy.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ClientesController : ControllerBase
    {
        private readonly ILogger<ClientesController> log;
        private IClientes clientesServicio; 
        public ClientesController(ILogger<ClientesController> l, IClientes clitentesServicio) {
            this.log = l;
            this.clientesServicio = clitentesServicio;
        }

        [HttpGet]
        public IActionResult DameClientes()
        {
            Resultado res = new Resultado();
            try{
                
                 var lista = clientesServicio.DameClientes();
                 res.ObjetoGenerico = lista;
            } catch( Exception error)
            {
                res.Error = "se produjo un error al obtener los clientes" + error.Message;
                res.Texto = "se produjo un error al obtener los clientes";
                log.LogError("se produjo un error al obtener los clientes" + error.ToString());
            }
            return Ok(res);
        }

        [HttpPost]
        public IActionResult AgregarCliente(ClienteViewModel clienteVM)
        {
            Resultado res = new Resultado();
            try
            {

                clientesServicio.AgregarCliente(clienteVM);
            }
            catch (Exception error)
            {
                res.Error = "se produjo un error al obtener al dar de alta" + error.ToString();
                res.Texto = "se produjo un error al dar de alta";
                log.LogError("se produjo un error al odar de alta" + error.ToString());
            }
            return Ok(res);
        }
        [HttpPut]
        public IActionResult ModificarCliente(ClienteViewModel clienteVM)
        {
            Resultado res = new Resultado();
            try
            {

                clientesServicio.ModificarCliente(clienteVM);
            }
            catch (Exception error)
            {
                res.Error = "se produjo un error al modificar el cliente" + error.Message;
                res.Texto = "se produjo un error al modificar el cliente";
                log.LogError("se produjo un error al modificar el cliente" + error.ToString());
            }
            return Ok(res);
        }
        [HttpDelete("{Email}")]
        public IActionResult EliminarCliente(string Email)
        {
            Resultado res = new Resultado();
            try
            {

                clientesServicio.EliminarCliente(Email);
            }
            catch (Exception error)
            {
                res.Error = "se produjo un error al eliminar el cliente" + error.Message;
                res.Texto = "se produjo un error al eliminar el cliente";
                log.LogError("se produjo un error al eliminar el cliente" + error.ToString());
            }
            return Ok(res);
        }

        [HttpPost("Login")]
        public IActionResult Login(ClienteViewModel c)
        {
            Resultado res = new Resultado();
            try
            {
                byte[] keyBbyte = new byte[] { 1, 2, 3, 4, 5, 6, 7, 8 };
                Util util = new Util(keyBbyte);
                ClienteViewModel cliente = clientesServicio.Login(c);
                res.ObjetoGenerico = cliente;
            }
            catch (Exception ex)
            {
                res.Error = "se produjo un error al iniciar sesion" + ex.Message;
                res.Texto = "se produjo un error al iniciar sesion";
                log.LogError("se produjo un error al iniciar sesion" + ex.ToString());
            }

            return Ok(res);
        }
    }
}
