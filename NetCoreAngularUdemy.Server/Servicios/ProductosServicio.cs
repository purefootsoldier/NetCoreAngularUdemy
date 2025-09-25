using Microsoft.EntityFrameworkCore.Storage;
using NetCoreAngularUdemy.Server.Modelos;
using NetCoreAngularUdemy.Server.Modelos.ViewModels;

namespace NetCoreAngularUdemy.Server.Servicios
{
    public class ProductosServicio : IProductos
    {
        public List<Producto> DameProductos()
        {
            List<Producto> lista;
            using (AngularNetcoreCursoContext db = new AngularNetcoreCursoContext())
            {
                lista = db.Productos.ToList();
            }
            return lista;
        }

        public void AgregarPedido(PedidoViewModel p)
        {
            IDbContextTransaction transaction = null;
            try
            {
                using (AngularNetcoreCursoContext db = new AngularNetcoreCursoContext())
                {
                    transaction = db.Database.BeginTransaction();
                    {
                        var pedido = new Pedido();
                        pedido.Total = p.DetallesPedido.Sum(p => p.Cantidad * p.Importe);
                        var cliente = db.Clientes.Single(cli => cli.Email == p.email);
                        pedido.IdCliente = cliente.Id;
                        pedido.FechaPedido = DateTime.Now;
                        db.Pedidos.Add(pedido);
                        db.SaveChanges();

                        foreach (var d in p.DetallesPedido)
                        {
                            var detalle = new LineasPedido();
                            detalle.Cantidad = d.Cantidad;
                            detalle.Importe = d.Importe;
                            detalle.IdProducto = d.IdProducto;
                            detalle.IdPedido = pedido.Id;
                            db.LineasPedidos.Add(detalle);
                            db.SaveChanges();

                        }
                    }
                    transaction.Commit();
                }
            }
            catch (Exception error)
            {
                if (transaction != null)
                    transaction.Rollback();

                throw new Exception(error.ToString());
            }
        }

        
    }
}
