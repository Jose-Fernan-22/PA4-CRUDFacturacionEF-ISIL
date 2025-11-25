using FacturacionNegocio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ReportesFacturacion : System.Web.UI.Page
{
    private readonly FacturaBL _facturaBL = new FacturaBL();

    protected void btnConsultar_Click(object sender, EventArgs e)
    {
        int anio = int.Parse(ddlAnio.SelectedValue);

        var lista = _facturaBL.ObtenerFacturacionMensual(anio);

        // Grid con valor de negocio (facturación mensual)
        gvFacturacionMensual.DataSource = lista;
        gvFacturacionMensual.DataBind();

        // Gráfico estadístico
        chartFacturacion.Series["Serie1"].Points.DataBind(
            lista, "Mes", "TotalFacturado", string.Empty);
    }
}