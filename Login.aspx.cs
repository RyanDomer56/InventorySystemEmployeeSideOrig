using System;
using System.Web.UI;

namespace InventorySystem
{
    public partial class Login : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Clear any existing session
                Session.Clear();
                
                // Focus on username field
                txtUsername.Focus();
                
                // Debug session state
                System.Diagnostics.Debug.WriteLine($"Login Page Load - SessionID: {Session.SessionID}");
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            System.Diagnostics.Debug.WriteLine($"Login attempt - Username: {username}");

            // Simple authentication for demo purposes
            // In production, you would validate against a database
            if (ValidateUser(username, password))
            {
                // Set session variables
                Session["Username"] = username;
                Session["IsAuthenticated"] = true;
                Session["LoginTime"] = DateTime.Now;
                Session["UserRole"] = GetUserRole(username);

                // Increment active sessions
                Global.IncrementScanCounter(); // Reuse the existing counter for demo

                System.Diagnostics.Debug.WriteLine($"? Login successful for {username}");
                System.Diagnostics.Debug.WriteLine($"?? Session vars set - Auth: {Session["IsAuthenticated"]}, User: {Session["Username"]}");

                // Check if there's a return URL
                string returnUrl = Request.QueryString["ReturnUrl"];
                if (!string.IsNullOrEmpty(returnUrl) && returnUrl.StartsWith("~/"))
                {
                    Response.Redirect(returnUrl);
                }
                else
                {
                    // Redirect to dashboard
                    Response.Redirect("~/Dashboard.aspx", false);
                }
            }
            else
            {
                System.Diagnostics.Debug.WriteLine($"? Login failed for {username}");
                ShowError("Invalid username or password. Please try again.");
                txtPassword.Text = "";
                txtUsername.Focus();
            }
        }

        private bool ValidateUser(string username, string password)
        {
            // Demo authentication - in production, validate against database
            // You can add multiple users here
            return (username.ToLower() == "admin" && password == "admin123") ||
                   (username.ToLower() == "employee" && password == "emp123") ||
                   (username.ToLower() == "manager" && password == "mgr123");
        }

        private string GetUserRole(string username)
        {
            switch (username.ToLower())
            {
                case "admin": return "Administrator";
                case "manager": return "Manager";
                case "employee": return "Employee";
                default: return "User";
            }
        }

        private void ShowError(string message)
        {
            litError.Text = message;
            pnlError.Visible = true;
        }
    }
}