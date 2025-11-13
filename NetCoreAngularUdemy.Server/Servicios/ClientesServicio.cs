using Microsoft.AspNetCore.Mvc;
using NetCoreAngularUdemy.Server.Modelos.ViewModels;
using NetCoreAngularUdemy.Server.Modelos;
using System.Text;

namespace NetCoreAngularUdemy.Server.Servicios
{
    public class ClientesServicio: IClientes
    {
        private readonly IConfiguration configuration;

        public ClientesServicio(IConfiguration configuration)
        {
            this.configuration = configuration;
        }

        public List<Cliente> DameClientes()
        {
            List<Cliente> lista;
            
            using (AngularNetcoreCursoContext db = new AngularNetcoreCursoContext())
            {
                lista = db.Clientes.ToList();
            }
            return lista;

        }
        public void AgregarCliente(ClienteViewModel clienteVM)
        {
            byte[] keyByte = new byte[] { 1, 2, 3, 4, 5, 6, 7, 8 };
            Util util = new Util(keyByte);

            using (AngularNetcoreCursoContext db = new AngularNetcoreCursoContext())
            {
                // prevent duplicates
                if (db.Clientes.Any(cli => cli.Email == clienteVM.email))
                    throw new InvalidOperationException("A customer with that email already exists.");
                var cliente = new Cliente
                {
                    Nombre = clienteVM.nombre,
                    Email = clienteVM.email,
                    Password = Encoding.ASCII.GetBytes(util.EncryptText(clienteVM.pass, configuration["ClaveCifrado"])),
                    FechaDeAlta = DateTime.Now
                };

                db.Clientes.Add(cliente);
                db.SaveChanges();
            }
            
        }
        public void ModificarCliente(ClienteViewModel clienteVM)
        {
            byte[] keyByte = new byte[] { 1, 2, 3, 4, 5, 6, 7, 8 };
            Util util = new Util(keyByte);
            using (AngularNetcoreCursoContext db = new AngularNetcoreCursoContext())
            {
                Cliente cliente = db.Clientes.Single(cli => cli.Email == clienteVM.email);
                cliente.Nombre = clienteVM.nombre;
                cliente.Password = Encoding.ASCII.GetBytes(util.EncryptText(clienteVM.pass, configuration["ClaveCifrado"]));
                db.Entry(cliente).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
                db.SaveChanges();
            }
        }
        public void EliminarCliente(string Email)
        {
            using (AngularNetcoreCursoContext db = new AngularNetcoreCursoContext())
            {
                Cliente cliente = db.Clientes.Single(cli => cli.Email == Email);
                cliente.FechaDeBaja = DateTime.Now;
                db.Entry(cliente).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
                db.SaveChanges();
            }
        }
        public ClienteViewModel Login(ClienteViewModel c)
        {
            byte[] keyBbyte = new byte[] { 1, 2, 3, 4, 5, 6, 7, 8 };
            Util util = new Util(keyBbyte);
            using (AngularNetcoreCursoContext basedatos = new AngularNetcoreCursoContext())
            {
                Cliente cliente = basedatos.Clientes.Single(cli => cli.Email == c.email);
                if (cliente == null ||
                c.pass != util.DecryptText(Encoding.ASCII.GetString(cliente.Password), configuration["ClaveCifrado"]))
                    throw new Exception("Error al inicar sesión");
            }
            return c;
        }
    }
}
