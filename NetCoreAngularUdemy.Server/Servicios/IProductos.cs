using NetCoreAngularUdemy.Server.Modelos;
using NetCoreAngularUdemy.Server.Modelos.ViewModels;

namespace NetCoreAngularUdemy.Server.Servicios
{
    public interface IProductos
    {
        public List<Producto> DameProductos();
        public void AgregarPedido(PedidoViewModel p);
    }
}
