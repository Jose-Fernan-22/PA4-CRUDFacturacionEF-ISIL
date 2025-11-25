using FacturacionDatos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FacturacionNegocio
{
    public class FacturaBL
    {
        private readonly RepositorioFactura _repo;

        public FacturaBL()
        {
            _repo = new RepositorioFactura();
        }

        public List<FacturaMensualDTO> ObtenerFacturacionMensual(int anio)
        {
            return _repo.ObtenerFacturacionMensual(anio);
        }

        public List<FacturaPaginadaDTO> ObtenerFacturasPaginadas(int pageIndex, int pageSize)
        {
            return _repo.ObtenerFacturasPaginadas(pageIndex, pageSize);
        }
    }
}
