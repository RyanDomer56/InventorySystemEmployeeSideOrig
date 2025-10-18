<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="SessionTest.aspx.cs" Inherits="InventorySystem.SessionTest" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Session Test</title>
    <style>
        body { font-family: Arial, sans-serif; margin: 20px; }
        .info { background: #e3f2fd; padding: 10px; border-left: 4px solid #2196f3; margin: 10px 0; }
        .success { background: #e8f5e8; padding: 10px; border-left: 4px solid #4caf50; margin: 10px 0; }
        .error { background: #ffebee; padding: 10px; border-left: 4px solid #f44336; margin: 10px 0; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <h2>?? Session Debug Information</h2>
        
        <div class="info">
            <h3>Session Information</h3>
            <p><strong>Session ID:</strong> <asp:Literal ID="litSessionId" runat="server" /></p>
            <p><strong>Session Timeout:</strong> <asp:Literal ID="litSessionTimeout" runat="server" /> minutes</p>
            <p><strong>Session Count:</strong> <asp:Literal ID="litSessionCount" runat="server" /></p>
        </div>

        <div class="info">
            <h3>Authentication Status</h3>
            <p><strong>IsAuthenticated:</strong> <asp:Literal ID="litIsAuthenticated" runat="server" /></p>
            <p><strong>Username:</strong> <asp:Literal ID="litUsername" runat="server" /></p>
            <p><strong>Login Time:</strong> <asp:Literal ID="litLoginTime" runat="server" /></p>
            <p><strong>User Role:</strong> <asp:Literal ID="litUserRole" runat="server" /></p>
        </div>

        <div class="info">
            <h3>Session Variables</h3>
            <asp:Literal ID="litSessionVars" runat="server" />
        </div>

        <p>
            <asp:Button ID="btnTestLogin" runat="server" Text="?? Test Login (admin/admin123)" 
                       CssClass="btn btn-primary" OnClick="btnTestLogin_Click" />
            <asp:Button ID="btnClearSession" runat="server" Text="??? Clear Session" 
                       CssClass="btn btn-warning" OnClick="btnClearSession_Click" />
            <asp:Button ID="btnRefresh" runat="server" Text="?? Refresh" 
                       CssClass="btn btn-info" OnClick="btnRefresh_Click" />
        </p>

        <p>
            <a href="Login.aspx">?? Go to Login</a> | 
            <a href="Dashboard.aspx">?? Go to Dashboard</a> | 
            <a href="Default.aspx">?? Go to Home</a>
        </p>
    </form>
</body>
</html>