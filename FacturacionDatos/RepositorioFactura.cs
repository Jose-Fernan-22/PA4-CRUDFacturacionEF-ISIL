using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FacturacionDatos
{
    public class FacturaMensualDTO
    {
        public int Mes { get; set; }
        public decimal TotalFacturado { get; set; }
    }

    public class FacturaPaginadaDTO
    {
        public int IdFactura { get; set; }
        public string NombreCliente { get; set; }
        public System.DateTime FechaFactura { get; set; }
        public decimal MontoTotal { get; set; }
    }

    public class RepositorioFactura
    {
        public List<FacturaMensualDTO> ObtenerFacturacionMensual(int anio)
        {
            using (var ctx = new BD_FacturacionEntities())
            {
                var result = ctx.sp_FacturacionMensualPorAnio(anio).ToList();

                return result.Select(r => new FacturaMensualDTO
                {
                    Mes = r.Mes,
                    TotalFacturado = r.TotalFacturado.Value
                }).ToList();
            }
        }

        public List<FacturaPaginadaDTO> ObtenerFacturasPaginadas(int pageIndex, int pageSize)
        {
            using (var ctx = new BD_FacturacionEntities())
            {
                var result = ctx.sp_Facturas_Paginadas(pageIndex, pageSize).ToList();

                return result.Select(r => new FacturaPaginadaDTO
                {
                    IdFactura = r.IdFactura,
                    NombreCliente = r.NombreCliente,
                    FechaFactura = r.FechaFactura,
                    MontoTotal = r.MontoTotal
                }).ToList();
            }
        }
    }
}
