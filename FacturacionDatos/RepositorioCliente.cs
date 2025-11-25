using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FacturacionDatos
{
    public class RepositorioCliente
    {
        public List<Cliente> Listar()
        {
            using (var ctx = new BD_FacturacionEntities())
            {
                return ctx.Cliente.OrderBy(c => c.NombreCliente).ToList();
            }
        }

        public Cliente ObtenerPorId(int idCliente)
        {
            using (var ctx = new BD_FacturacionEntities())
            {
                return ctx.Cliente.Find(idCliente);
            }
        }

        public void Insertar(Cliente entidad)
        {
            using (var ctx = new BD_FacturacionEntities())
            {
                ctx.Cliente.Add(entidad);
                ctx.SaveChanges();
            }
        }

        public void Actualizar(Cliente entidad)
        {
            using (var ctx = new BD_FacturacionEntities())
            {
                ctx.Entry(entidad).State = System.Data.Entity.EntityState.Modified;
                ctx.SaveChanges();
            }
        }

        public void Eliminar(int idCliente)
        {
            using (var ctx = new BD_FacturacionEntities())
            {
                var cli = ctx.Cliente.Find(idCliente);
                if (cli != null)
                {
                    ctx.Cliente.Remove(cli);
                    ctx.SaveChanges();
                }
            }
        }
    }
}
