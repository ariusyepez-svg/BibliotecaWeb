<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="AutorListar.aspx.cs" Inherits="UI.AutorListar1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
 
     <div style= "text-align:center; margin:20px 0px">
        <h3>¡Autores - Listar!</h3>
        </div>
 
            <div style= "text-align:center; margin:20px 0px">
        <asp:HyperLink ID="HyperLink1" NavigateURL="~/Autoregistrar" runat="server"> Registrar </asp:HyperLink>
        </div>
 
            <asp:GridView ID="gvAutores" runat="server" BackColor="White" BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" CellPadding="3" AutoGenerateColumns="False">
            <AlternatingRowStyle BackColor="White" />
 
            <Columns>
                <asp:BoundField DataField="ID" HeaderText="ID" SortExpression="ID" />
                <asp:BoundField DataField="Apellido" HeaderText="Apellido" SortExpression="Apellido" />
                <asp:BoundField DataField="FechaNacimiento" HeaderText="Fecha de Nacimiento" SortExpression="FechaNacimiento" />
                <asp:BoundField DataField="Nacionalidad" HeaderText="Nacionalidad" SortExpression="Nacionalidad" />
 
                <asp:TemplateField HeaderText="Accion">
                    <ItemTemplate>
                        <asp:LinkButton ID="LinkEditar" runat="server" PostBackUrl='<%# Eval("ID", "/AutorEditar.aspx?param={0}") %>'>Editar</asp:LinkButton>
                        <asp:LinkButton ID="LinkBorrar" runat="server" PostBackUrl='<%# Eval("ID", "/AutorBorrar.aspx?param={0}") %>'>Borrar</asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
 
            </Columns>
 
        <FooterStyle BackColor="White" ForeColor="#000066" />
        <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White" />
        <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />
        <RowStyle ForeColor="#000066" />
        <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
        <SortedAscendingCellStyle BackColor="#F1F1F1" />
        <SortedAscendingHeaderStyle BackColor="#007DBB" />
        <SortedDescendingCellStyle BackColor="#CAC9C9" />
        <SortedDescendingHeaderStyle BackColor="#00547E" />
        </asp:GridView>
 
</asp:Content>
