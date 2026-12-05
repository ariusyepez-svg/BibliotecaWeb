<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="AutorEditar.aspx.cs" Inherits="UI.AutorEditar" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div style="text-align:center; margin:20px 0px">
        <h3>¡Autor - Editar!</h3>
    </div>

    <table style="width: 100%;">
        <tr>
            <td class="text-end" style="width: 224px; font-weight: bold">Autor ID:</td>
            <td style="width: 258px">
                <asp:TextBox ID="txtID" runat="server" Width="232px" ReadOnly="true"></asp:TextBox>
            </td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td class="text-end" style="width: 224px; font-weight: bold">Apellido:</td>
            <td style="width: 258px">
                <asp:TextBox ID="txtApellido" runat="server" Width="232px"></asp:TextBox>
            </td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td class="text-end" style="width: 224px; font-weight: bold">Nombre:</td>
            <td style="width: 258px">
                <asp:TextBox ID="txtNombre" runat="server" Width="232px"></asp:TextBox>
            </td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td class="text-end" style="width: 224px; height: 26px; font-weight: bold">Fecha de nacimiento:</td>
            <td style="width: 258px; height: 26px">
                <asp:TextBox ID="txtFechaNacimiento" runat="server"></asp:TextBox>
            </td>
            <td style="height: 26px"></td>
        </tr>
        <tr>
            <td class="text-end" style="width: 224px; height: 26px; font-weight: bold">Nacionalidad:</td>
            <td style="width: 258px; height: 26px">
                <asp:TextBox ID="txtNaciolalidad" runat="server"></asp:TextBox>
            </td>
            <td style="height: 26px">&nbsp;</td>
        </tr>
        <tr>
            <td style="width: 224px; height: 26px">&nbsp;</td>
            <td style="width: 258px; height: 26px">
                <asp:Button ID="btnGuardar" runat="server" Text="Guardar" />
                <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" />
            </td>
            <td style="height: 26px">&nbsp;</td>
        </tr>
    </table>

</asp:Content>
