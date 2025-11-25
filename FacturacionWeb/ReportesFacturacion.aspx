<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ReportesFacturacion.aspx.cs" Inherits="ReportesFacturacion" %>
<%@ Register Assembly="System.Web.DataVisualization"
    Namespace="System.Web.UI.DataVisualization.Charting"
    TagPrefix="asp" %>

<head runat="server">    
    <link href="Content/estilo.css" rel="stylesheet" />
</head>

<div style="margin-bottom:20px;">
    <a href="Clientes.aspx" style="font-weight:bold;">Inicio</a>
</div>

<form id="form1" runat="server">
    <asp:ScriptManager runat="server" ID="sm1" />

    Año: 
    <asp:DropDownList ID="ddlAnio" runat="server">
        <asp:ListItem Text="2023" Value="2023" />
        <asp:ListItem Text="2024" Value="2024" />
    </asp:DropDownList>
    <asp:Button ID="btnConsultar" runat="server" Text="Consultar" OnClick="btnConsultar_Click" />

    <hr />

    <asp:GridView ID="gvFacturacionMensual" runat="server" AutoGenerateColumns="False">
        <Columns>
            <asp:BoundField DataField="Mes" HeaderText="Mes" />
            <asp:BoundField DataField="TotalFacturado" HeaderText="Total" DataFormatString="{0:C}" />
        </Columns>
    </asp:GridView>

    <asp:Chart ID="chartFacturacion" runat="server" Width="600" Height="400">
        <Series>
            <asp:Series Name="Serie1" ChartType="Column" XValueMember="Mes" YValueMembers="TotalFacturado" />
        </Series>
        <ChartAreas>
            <asp:ChartArea Name="ChartArea1"></asp:ChartArea>
        </ChartAreas>
    </asp:Chart>
</form>
