using FacturacionDatos;
using FacturacionNegocio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Clientes : System.Web.UI.Page
{
    private readonly ClienteBL _clienteBL = new ClienteBL();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
            CargarClientes();
    }

    private void CargarClientes()
    {
        gvClientes.DataSource = _clienteBL.Listar();
        gvClientes.DataBind();
    }

    protected void gvClientes_PageIndexChanging(object sender, System.Web.UI.WebControls.GridViewPageEventArgs e)
    {
        gvClientes.PageIndex = e.NewPageIndex;
        CargarClientes();
    }

    protected void gvClientes_RowCommand(object sender, System.Web.UI.WebControls.GridViewCommandEventArgs e)
    {
        int index = Convert.ToInt32(e.CommandArgument);
        int idCliente = Convert.ToInt32(gvClientes.DataKeys[index].Value);

        if (e.CommandName == "Editar")
        {
            var cli = _clienteBL.Obtener(idCliente);
            hfIdCliente.Value = cli.IdCliente.ToString();
            txtNombre.Text = cli.NombreCliente;
            txtRuc.Text = cli.Ruc;
            txtDireccion.Text = cli.Direccion;
            mpeCliente.Show();
        }
        else if (e.CommandName == "Eliminar")
        {
            _clienteBL.Eliminar(idCliente);
            CargarClientes();
        }
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        txtNombre.Text = "";
        txtRuc.Text = "";
        txtDireccion.Text = "";

        hfIdCliente.Value = "0";

        mpeCliente.Show();
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        var cli = new Cliente
        {
            IdCliente = int.Parse(hfIdCliente.Value),
            NombreCliente = txtNombre.Text.Trim(),
            Ruc = txtRuc.Text.Trim(),
            Direccion = txtDireccion.Text.Trim()
        };

        try
        {
            _clienteBL.Guardar(cli);
            ClientScript.RegisterStartupScript(this.GetType(), "ok",
    "$(function(){ alert('Cliente guardado correctamente'); });", true);
            CargarClientes();
        }
        catch (Exception ex)
        {
            // Aqui podría mostrar un mensaje amigable
            // lblMensaje.Text = ex.Message;
        }

        mpeCliente.Hide();
    }

    protected void btnCancelar_Click(object sender, EventArgs e)
    {
        mpeCliente.Hide();
    }

    private void LimpiarModal()
    {
        txtNombre.Text = "";
        txtRuc.Text = "";
        txtDireccion.Text = "";
    }
}