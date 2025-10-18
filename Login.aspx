<%@ Page Title="Login" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="InventorySystem.Login" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="row justify-content-center">
        <div class="col-md-6 col-lg-4">
            <div class="card fade-in" style="margin-top: 5rem;">
                <div class="card-body p-5">
                    <div class="text-center mb-4">
                        <i class="fas fa-heart fa-3x" style="color: var(--primary-pink);"></i>
                        <h2 class="card-title mt-3" style="color: var(--primary-pink); font-weight: 600;">SheEssentials</h2>
                        <p class="text-muted">Employee Login Portal</p>
                    </div>
                    
                    <asp:Panel ID="pnlError" runat="server" CssClass="alert alert-danger" Visible="false">
                        <asp:Literal ID="litError" runat="server"></asp:Literal>
                    </asp:Panel>
                    
                    <div class="form-group mb-3">
                        <label for="txtUsername" class="form-label fw-semibold">Username</label>
                        <div class="input-group">
                            <span class="input-group-text" style="background: var(--light-pink); border-color: #E1BEE7;">
                                <i class="fas fa-user" style="color: var(--primary-pink);"></i>
                            </span>
                            <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control" placeholder="Enter your username" />
                        </div>
                    </div>
                    
                    <div class="form-group mb-4">
                        <label for="txtPassword" class="form-label fw-semibold">Password</label>
                        <div class="input-group">
                            <span class="input-group-text" style="background: var(--light-pink); border-color: #E1BEE7;">
                                <i class="fas fa-lock" style="color: var(--primary-pink);"></i>
                            </span>
                            <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" CssClass="form-control" placeholder="Enter your password" />
                        </div>
                    </div>
                    
                    <asp:Button ID="btnLogin" runat="server" Text="Login" CssClass="btn btn-primary w-100 mb-3 no-loading" OnClick="btnLogin_Click" />
                    
                    <div class="text-center">
                        <small class="text-muted">Forgot your password? Contact your administrator.</small>
                    </div>
                </div>
            </div>
        </div>
    </div>
    
    <style>
        .input-group-text {
            border-right: none;
        }
        
        .input-group .form-control {
            border-left: none;
        }
        
        .input-group .form-control:focus {
            border-left: none;
            box-shadow: none;
        }
        
        .input-group:focus-within .input-group-text {
            border-color: var(--primary-pink);
        }
    </style>
    
    <script type="text/javascript">
        document.addEventListener('DOMContentLoaded', function() {
            console.log('Login page loaded');
            
            const loginBtn = document.getElementById('<%= btnLogin.ClientID %>');
            const usernameField = document.getElementById('<%= txtUsername.ClientID %>');
            const passwordField = document.getElementById('<%= txtPassword.ClientID %>');
            
            if (loginBtn) {
                console.log('Login button found:', loginBtn);
                
                // Add additional click handler for testing
                loginBtn.addEventListener('click', function(e) {
                    console.log('Login button clicked!');
                    console.log('Username:', usernameField ? usernameField.value : 'Not found');
                    console.log('Password:', passwordField ? passwordField.value : 'Not found');
                    
                    // Don't prevent default - let the postback happen
                });
            } else {
                console.error('Login button not found!');
            }
            
            // Allow Enter key to submit
            if (passwordField) {
                passwordField.addEventListener('keypress', function(e) {
                    if (e.key === 'Enter') {
                        console.log('Enter key pressed, triggering login');
                        loginBtn.click();
                    }
                });
            }
        });
    </script>
</asp:Content>