using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NetCoreAngularUdemy.Server.Modelos;
using NetCoreAngularUdemy.Server.Modelos.ViewModels;
using NetCoreAngularUdemy.Server.Servicios;
using System.Text;

namespace NetCoreAngularUdemy.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuarioAPIController : Controller
    {

        private readonly IConfiguration configuration;
        private IUsuarioAPI usuarioAPIService;
        private readonly ILogger<UsuarioAPIController> log;
        public UsuarioAPIController(IConfiguration configuration, IUsuarioAPI usuarioAPIService, ILogger<UsuarioAPIController> l)
        {
            this.configuration = configuration;
            this.usuarioAPIService = usuarioAPIService;
            this.log = l;
        }


        
        [HttpPost("Alta")]
        public IActionResult AltaUsuario(AuthAPI usuarioAPI)
        {
            Resultado res = new Resultado();

            try
            {
                byte[] keyByte = new byte[] { 1, 2, 3, 4, 5, 6, 7, 8 };
                Util util = new Util(keyByte);
                using (AngularNetcoreCursoContext db = new AngularNetcoreCursoContext())
                {
                    UsuariosApi api = new UsuariosApi();
                    api.Email = usuarioAPI.email;
                    api.Password = Encoding.ASCII.GetBytes(util.EncryptText(usuarioAPI.password, configuration["ClaveCifrado"]));
                    api.FechaAlta = DateTime.Now;
                    db.UsuariosApis.Add(api);
                    db.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                res.Error = "wazaaaa";
            }

            return Ok(res);
        }
        
        
        [HttpPost]
        public IActionResult DameUsuarioAPI(AuthAPI auth)
        {
            Resultado res = new Resultado();
            try
            {
                res.ObjetoGenerico = usuarioAPIService.Autenticacion(auth);
            }
            catch (Exception ex)
            {
                res.Error = "se produjo un error al obtener el usuario de api:" + ex.Message;
                log.LogError("Error al obtener nuestro ususario de API" + ex.ToString());
            }
            return Ok(res);
        }
        /*
        [HttpGet("{Email}/{Pass}")]
        public IActionResult DameUsuarioAPI(string Email, string Pass)
        {
            AuthAPI auth = new AuthAPI();
            Resultado res = new Resultado();
            try
            {
                byte[] keyBbyte = new byte[] { 1, 2, 3, 4, 5, 6, 7, 8 };
                Util util = new Util(keyBbyte);
                using (AngularNetcoreCursoContext basedatos = new AngularNetcoreCursoContext())
                {
                    UsuariosApi cliente = basedatos.UsuariosApis.Single(usuario => usuario.Email == Email);
                    auth.password = util.DecryptText(Encoding.ASCII.GetString(cliente.Password), configuration["ClaveCifrado"]);
                    auth.email = cliente.Email;
                    if (Pass == auth.password)
                        res.ObjetoGenerico = auth;
                    else
                        throw new Exception("Usuario desconocido");
                }
            }
            catch (Exception ex)
            {
                res.Error = "Se produjo un error al obtener el usuario de api: " + ex.Message;
            }

            return Ok(res);
        }
        */
        

    }
}