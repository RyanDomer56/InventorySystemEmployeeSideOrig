using System;
using System.Text;
using System.Web.UI;

namespace InventorySystem
{
    public partial class SessionTest : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                RefreshSessionInfo();
            }
        }

        private void RefreshSessionInfo()
        {
            // Session basic info
            litSessionId.Text = Session.SessionID;
            litSessionTimeout.Text = Session.Timeout.ToString();
            litSessionCount.Text = Session.Count.ToString();

            // Authentication status
            var isAuth = Session["IsAuthenticated"] as bool?;
            litIsAuthenticated.Text = isAuth?.ToString() ?? "null";
            litUsername.Text = Session["Username"]?.ToString() ?? "null";
            litLoginTime.Text = Session["LoginTime"]?.ToString() ?? "null";
            litUserRole.Text = Session["UserRole"]?.ToString() ?? "null";

            // All session variables
            var sb = new StringBuilder();
            sb.Append("<ul>");
            foreach (string key in Session.Keys)
            {
                sb.AppendFormat("<li><strong>{0}:</strong> {1} ({2})</li>", 
                    key, 
                    Session[key]?.ToString() ?? "null",
                    Session[key]?.GetType().Name ?? "null");
            }
            sb.Append("</ul>");
            
            if (Session.Count == 0)
            {
                sb.Append("<p><em>No session variables found</em></p>");
            }
            
            litSessionVars.Text = sb.ToString();
        }

        protected void btnTestLogin_Click(object sender, EventArgs e)
        {
            // Simulate login
            Session["Username"] = "admin";
            Session["IsAuthenticated"] = true;
            Session["LoginTime"] = DateTime.Now;
            Session["UserRole"] = "Administrator";
            
            RefreshSessionInfo();
        }

        protected void btnClearSession_Click(object sender, EventArgs e)
        {
            Session.Clear();
            RefreshSessionInfo();
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshSessionInfo();
        }
    }
}