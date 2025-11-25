using FacturacionDatos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FacturacionNegocio
{
    public class ClienteBL
    {
        private readonly RepositorioCliente _repo;

        public ClienteBL()
        {
            _repo = new RepositorioCliente();
        }

        public List<Cliente> Listar()
        {
            return _repo.Listar();
        }

        public Cliente Obtener(int id)
        {
            return _repo.ObtenerPorId(id);
        }

        public void Guardar(Cliente cliente)
        {
            // Regla simple de negocio: RUC debe tener 11 dígitos
            if (string.IsNullOrWhiteSpace(cliente.Ruc) || cliente.Ruc.Length != 11)
                throw new System.Exception("El RUC debe tener 11 dígitos.");

            if (cliente.IdCliente == 0)
                _repo.Insertar(cliente);
            else
                _repo.Actualizar(cliente);
        }

        public void Eliminar(int id)
        {
            _repo.Eliminar(id);
        }
    }
}
