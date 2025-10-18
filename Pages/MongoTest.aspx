<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="MongoTest.aspx.cs" Inherits="InventorySystem.Pages.MongoTest" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>MongoDB Connection Test</title>
    <style>
        body { font-family: Arial, sans-serif; margin: 20px; }
        .success { color: green; }
        .error { color: red; }
        .info { color: blue; }
        pre { background: #f5f5f5; padding: 10px; border-radius: 5px; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h1>MongoDB Connection Test</h1>
            <asp:Button ID="btnTest" runat="server" Text="Test Connection" OnClick="btnTest_Click" />
            <hr />
            <asp:Literal ID="ltResults" runat="server"></asp:Literal>
        </div>
    </form>
</body>
</html>