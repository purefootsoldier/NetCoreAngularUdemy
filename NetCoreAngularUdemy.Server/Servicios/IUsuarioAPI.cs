using NetCoreAngularUdemy.Server.Modelos.ViewModels;
using System.ComponentModel.DataAnnotations;

namespace NetCoreAngularUdemy.Server.Servicios
{
    public interface IUsuarioAPI
    {
        public UsuarioAPIViewModel Autenticacion(AuthAPI AuthAPI);
    }
}
