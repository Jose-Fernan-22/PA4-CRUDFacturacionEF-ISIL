<%@ Page Language="C#" AutoEventWireup="true" CodeFile="FacturasPaginadas.aspx.cs" Inherits="FacturasPaginadas" %>

<head runat="server">    
    <link href="Content/estilo.css" rel="stylesheet" />
</head>

<div style="margin-bottom:20px;">
    <a href="Clientes.aspx" style="font-weight:bold;">Inicio</a>
</div>

<form id="form1" runat="server">
    <asp:ScriptManager runat="server" ID="sm1" />
    <asp:GridView ID="gvFacturas" runat="server" AutoGenerateColumns="False"
        AllowPaging="True" PageSize="5"
        OnPageIndexChanging="gvFacturas_PageIndexChanging">
        <Columns>
            <asp:BoundField DataField="IdFactura" HeaderText="ID" />
            <asp:BoundField DataField="NombreCliente" HeaderText="Cliente" />
            <asp:BoundField DataField="FechaFactura" HeaderText="Fecha" DataFormatString="{0:dd/MM/yyyy}" />
            <asp:BoundField DataField="MontoTotal" HeaderText="Monto" DataFormatString="{0:C}" />
        </Columns>
    </asp:GridView>
</form>