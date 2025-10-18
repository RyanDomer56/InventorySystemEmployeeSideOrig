using System;
using System.Web.UI;
using InventorySystem.Core.Services;
using InventorySystem.Data.Repositories;

namespace InventorySystem
{
    public partial class _Default : Page
    {
        private ProductService _productService;

        protected void Page_Load(object sender, EventArgs e)
        {
            // Initialize service
            try
            {
                var productRepository = new ProductRepository();
                _productService = new ProductService(productRepository);
            }
            catch (Exception)
            {
                // If MongoDB connection fails, use default values
                litTotalProducts.Text = "0";
                SetDefaultStatistics();
                return;
            }

            if (!IsPostBack)
            {
                // Register async task but don't await it in Page_Load
                Page.RegisterAsyncTask(new PageAsyncTask(LoadStatisticsAsync));
            }
        }

        private async System.Threading.Tasks.Task LoadStatisticsAsync()
        {
            try
            {
                var products = await _productService.GetAllProductsAsync();
                litTotalProducts.Text = products?.Count.ToString() ?? "0";
                
                // Get application statistics
                var appStats = Global.GetApplicationStats();
                litActiveUsers.Text = appStats.ActiveSessions.ToString();
                litScansToday.Text = appStats.TotalScans.ToString();
                litUptime.Text = ((int)appStats.UptimePercentage).ToString();
            }
            catch (Exception)
            {
                // Use default values if database is not available
                SetDefaultStatistics();
            }
        }

        private void SetDefaultStatistics()
        {
            litTotalProducts.Text = "0";
            
            // Still show application statistics even if DB is down
            var appStats = Global.GetApplicationStats();
            litActiveUsers.Text = appStats.ActiveSessions.ToString();
            litScansToday.Text = appStats.TotalScans.ToString();
            litUptime.Text = "99";
        }

        protected void btnGetStarted_Click(object sender, EventArgs e)
        {
            // Check if user is logged in
            if (Session["IsAuthenticated"] != null && (bool)Session["IsAuthenticated"])
            {
                Response.Redirect("~/Dashboard.aspx");
            }
            else
            {
                Response.Redirect("~/Login.aspx");
            }
        }

        protected void btnLearnMore_Click(object sender, EventArgs e)
        {
            // Redirect to database initialization page to show the system capabilities
            Response.Redirect("~/InitializeData.aspx");
        }
    }
}