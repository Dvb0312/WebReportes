<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="VistaReportes.aspx.cs" Inherits="WebReportes.Paginas.VistaReportes" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
           <asp:GridView ID="gvData" runat="server" AutoGenerateColumns="false">
                <Columns>

               <asp:BoundField DataField ="Id" HeaderText="ID"/>
               <asp:BoundField DataField ="Name" HeaderText="ID"/>
               <asp:BoundField DataField ="Age" HeaderText="ID"/>
        </Columns>
        </asp:GridView>

        <br />
<asp:Button ID="btnGenerarPDF" runat="server" Text="Generar PDF" OnClick="btnGenerarPDF_Click" />

    </form>
</body>
</html>
