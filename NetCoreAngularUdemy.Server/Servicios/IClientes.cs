using NetCoreAngularUdemy.Server.Modelos;
using NetCoreAngularUdemy.Server.Modelos.ViewModels;

namespace NetCoreAngularUdemy.Server.Servicios
{
    public interface IClientes
    {
        public List<Cliente> DameClientes();

        public void AgregarCliente(ClienteViewModel c);
        public void ModificarCliente(ClienteViewModel c);
        public void EliminarCliente(string Email);
        public ClienteViewModel Login(ClienteViewModel c);
    }
}
