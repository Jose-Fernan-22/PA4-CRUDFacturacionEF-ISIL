<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Clientes.aspx.cs" Inherits="Clientes" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Clientes</title>
    <link href="Content/estilo.css" rel="stylesheet" />
    <script src="https://code.jquery.com/jquery-3.7.1.min.js"></script>
    <style>
        .modalPanel {
            background-color: #fff;
            border: 1px solid #333;
            padding: 15px;
            width: 400px;
        }
        .modalBackground {
            background-color: #000;
            opacity: 0.6;
        }
    </style>
    <script>
    function validarRUC() {
        var ruc = document.getElementById("<%= txtRuc.ClientID %>").value;

        // Validación: solo dígitos y 11 caracteres
        var regex = /^\d{11}$/;

        if (!regex.test(ruc)) {
            alert("El RUC debe tener exactamente 11 dígitos numéricos.");
            
            // Mantener el modal abierto
            $find("<%= mpeCliente.ClientID %>").show();

            return false; // Cancela postback
        }

        return true; // Permite el guardado
    }
    </script>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>

        <asp:UpdatePanel ID="upMain" runat="server">            

            <ContentTemplate>

                <div style="margin-bottom:20px;">
                    <a href="FacturasPaginadas.aspx" style="margin-right:15px; font-weight:bold;">Facturas Paginadas</a>
                    <a href="ReportesFacturacion.aspx" style="font-weight:bold;">Reportes de Facturación</a>
                </div>

                <asp:Button ID="btnNuevo" runat="server" Text="Nuevo Cliente" OnClick="btnNuevo_Click" />

                <asp:GridView ID="gvClientes" runat="server" AutoGenerateColumns="False"
                    AllowPaging="True" PageSize="5"
                    OnPageIndexChanging="gvClientes_PageIndexChanging"
                    OnRowCommand="gvClientes_RowCommand"
                    DataKeyNames="IdCliente">
                    <Columns>
                        <asp:BoundField DataField="IdCliente" HeaderText="ID" ReadOnly="true" />
                        <asp:BoundField DataField="NombreCliente" HeaderText="Nombre" />
                        <asp:BoundField DataField="Ruc" HeaderText="RUC" />
                        <asp:BoundField DataField="Direccion" HeaderText="Dirección" />
                        <asp:ButtonField Text="Editar" CommandName="Editar" ButtonType="Button" />
                        <asp:ButtonField Text="Eliminar" CommandName="Eliminar" ButtonType="Button" />
                    </Columns>
                </asp:GridView>

                <!-- Botón "dummy" para disparar el ModalPopup -->
                <asp:Button ID="btnMostrarPopup" runat="server" Style="display:none;" />

                <asp:Panel ID="pnlCliente" runat="server" CssClass="modalPanel" Style="display:none;">
                    <asp:HiddenField ID="hfIdCliente" runat="server" />

                    <h3>Registro de Cliente</h3>

                    <asp:Label Text="Nombre:" runat="server" />
                    <asp:TextBox ID="txtNombre" runat="server" />
                    <br />
                    <asp:Label Text="RUC:" runat="server" />
                    <asp:TextBox ID="txtRuc" runat="server" />

                    <br />
                    <asp:Label Text="Dirección:" runat="server" />
                    <asp:TextBox ID="txtDireccion" runat="server" />
                    <br /><br />
                    <asp:Button ID="btnGuardar" runat="server" Text="Guardar" OnClick="btnGuardar_Click" />
                    <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" OnClick="btnCancelar_Click" />
                </asp:Panel>

                <ajaxToolkit:ModalPopupExtender ID="mpeCliente" runat="server"
                    TargetControlID="btnMostrarPopup"
                    PopupControlID="pnlCliente"
                    BackgroundCssClass="modalBackground"
                    CancelControlID="btnCancelar" />
            </ContentTemplate>
        </asp:UpdatePanel>
    </form>
</body>
</html>