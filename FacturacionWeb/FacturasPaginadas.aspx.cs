using FacturacionNegocio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class FacturasPaginadas : System.Web.UI.Page
{
    private readonly FacturaBL _facturaBL = new FacturaBL();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
            CargarPagina(1);
    }

    private void CargarPagina(int pageIndex)
    {
        int pageSize = gvFacturas.PageSize;
        gvFacturas.DataSource = _facturaBL.ObtenerFacturasPaginadas(pageIndex, pageSize);
        gvFacturas.DataBind();

        gvFacturas.PageIndex = pageIndex - 1; // GridView usa índice 0-based, SP 1-based
    }

    protected void gvFacturas_PageIndexChanging(object sender, System.Web.UI.WebControls.GridViewPageEventArgs e)
    {
        int pageIndex = e.NewPageIndex + 1;
        CargarPagina(pageIndex);
    }
}