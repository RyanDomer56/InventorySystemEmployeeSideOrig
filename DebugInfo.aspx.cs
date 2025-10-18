using System;
using System.Linq;
using System.Web.UI;
using InventorySystem.Core.Services;
using InventorySystem.Data.Repositories;

namespace InventorySystem
{
    public partial class DebugInfo : Page
    {
        private ProductVariantService _variantService;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Page.RegisterAsyncTask(new PageAsyncTask(LoadDebugInfoAsync));
            }
        }

        private async System.Threading.Tasks.Task LoadDebugInfoAsync()
        {
            // Session Info
            litSessionId.Text = Session.SessionID;
            litIsAuth.Text = (Session["IsAuthenticated"] as bool?)?.ToString() ?? "<span class='badge bg-danger'>Not Authenticated</span>";
            litUsername.Text = Session["Username"]?.ToString() ?? "<span class='text-muted'>null</span>";
            litUserRole.Text = Session["UserRole"]?.ToString() ?? "<span class='text-muted'>null</span>";
            litLoginTime.Text = Session["LoginTime"]?.ToString() ?? "<span class='text-muted'>null</span>";

            // ProductVariant Repository Status
            try
            {
                // Try MongoDB first
                var variantRepo = new ProductVariantRepository();
                litVariantRepo.Text = "<span class='badge bg-success'><i class='fas fa-database'></i> MongoDB ProductVariantRepository</span>";
                litRepoStatus.Text = "<span class='badge bg-success'>? Connected to MongoDB</span>";
                
                _variantService = new ProductVariantService(variantRepo);
                await LoadVariantData();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"MongoDB failed: {ex.Message}");
                litVariantRepo.Text = "<span class='badge bg-warning'><i class='fas fa-exclamation-triangle'></i> MongoDB Failed - Using InMemory</span>";
                
                try
                {
                    // Fall back to InMemory
                    var inMemoryVariantRepo = new InMemoryProductVariantRepository();
                    litVariantRepo.Text = "<span class='badge bg-info'><i class='fas fa-memory'></i> InMemoryProductVariantRepository</span>";
                    litRepoStatus.Text = "<span class='badge bg-info'>Using InMemory Test Data</span>";
                    
                    _variantService = new ProductVariantService(inMemoryVariantRepo);
                    await LoadVariantData();
                }
                catch (Exception ex2)
                {
                    litVariantRepo.Text = $"<span class='badge bg-danger'><i class='fas fa-times'></i> Error: {ex2.Message}</span>";
                    litRepoStatus.Text = "<span class='badge bg-danger'>? Repository Failed</span>";
                    litVariantCount.Text = "<span class='badge bg-danger'>Error</span>";
                }
            }
        }

        private async System.Threading.Tasks.Task LoadVariantData()
        {
            try
            {
                var variants = await _variantService.GetAllProductVariantsAsync();
                
                if (variants != null && variants.Any())
                {
                    litVariantCount.Text = $"<span class='badge bg-success'>{variants.Count}</span>";
                    
                    // Bind to grid
                    gvVariants.DataSource = variants;
                    gvVariants.DataBind();
                    
                    // Calculate statistics
                    litTotalVariants.Text = variants.Count.ToString();
                    litInStock.Text = variants.Count(v => v.StockQuantity > 10).ToString();
                    litLowStock.Text = variants.Count(v => v.StockQuantity > 0 && v.StockQuantity <= 10).ToString();
                    litOutOfStock.Text = variants.Count(v => v.StockQuantity == 0).ToString();
                    
                    System.Diagnostics.Debug.WriteLine($"? Loaded {variants.Count} ProductVariants successfully");
                }
                else
                {
                    litVariantCount.Text = "<span class='badge bg-warning'>0</span>";
                    litRepoStatus.Text = "<span class='badge bg-warning'>? No data found</span>";
                    
                    litTotalVariants.Text = "0";
                    litInStock.Text = "0";
                    litLowStock.Text = "0";
                    litOutOfStock.Text = "0";
                    
                    System.Diagnostics.Debug.WriteLine("? No ProductVariants found in repository");
                }
            }
            catch (Exception ex)
            {
                litVariantCount.Text = $"<span class='badge bg-danger'>Error loading data</span>";
                litRepoStatus.Text = $"<span class='badge bg-danger'>Error: {ex.Message}</span>";
                System.Diagnostics.Debug.WriteLine($"? Error loading variants: {ex.Message}");
            }
        }

        protected void btnSearchSKU_Click(object sender, EventArgs e)
        {
            Page.RegisterAsyncTask(new PageAsyncTask(SearchBySKUAsync));
        }

        private async System.Threading.Tasks.Task SearchBySKUAsync()
        {
            try
            {
                string sku = txtSearchSKU.Text.Trim();
                
                if (string.IsNullOrEmpty(sku))
                {
                    litSearchResult.Text = "<span class='text-danger'>Please enter a SKU to search</span>";
                    pnlSearchResult.Visible = true;
                    return;
                }

                System.Diagnostics.Debug.WriteLine($"?? Searching for SKU: {sku}");

                if (_variantService == null)
                {
                    await LoadDebugInfoAsync(); // Initialize service if not already done
                }

                var variant = await _variantService.GetProductVariantBySKUAsync(sku);
                
                if (variant != null)
                {
                    litSearchResult.Text = $@"
                        <div class='card mt-2'>
                            <div class='card-body'>
                                <h5 class='card-title text-success'><i class='fas fa-check-circle'></i> Product Found!</h5>
                                <table class='table table-sm'>
                                    <tr><th>SKU:</th><td>{variant.SKU}</td></tr>
                                    <tr><th>Name:</th><td>{variant.VariantName}</td></tr>
                                    <tr><th>Size:</th><td>{variant.Size ?? "N/A"}</td></tr>
                                    <tr><th>Color:</th><td>{variant.Color ?? "N/A"}</td></tr>
                                    <tr><th>Stock:</th><td><span class='badge bg-{(variant.StockQuantity > 10 ? "success" : variant.StockQuantity > 0 ? "warning" : "danger")}'>{variant.StockQuantity}</span></td></tr>
                                    <tr><th>Price:</th><td>{variant.Price:C}</td></tr>
                                    <tr><th>Location:</th><td>{variant.Location ?? "N/A"}</td></tr>
                                    <tr><th>Batch #:</th><td>{variant.BatchNumber ?? "N/A"}</td></tr>
                                    <tr><th>Supplier:</th><td>{variant.SupplierName ?? "N/A"}</td></tr>
                                </table>
                            </div>
                        </div>";
                    System.Diagnostics.Debug.WriteLine($"? Found variant: {variant.VariantName}");
                }
                else
                {
                    litSearchResult.Text = $"<span class='text-warning'><i class='fas fa-exclamation-circle'></i> No product found with SKU: <strong>{sku}</strong></span>";
                    System.Diagnostics.Debug.WriteLine($"? No variant found for SKU: {sku}");
                }
                
                pnlSearchResult.Visible = true;
                pnlSearchResult.CssClass = variant != null ? "alert alert-success" : "alert alert-warning";
            }
            catch (Exception ex)
            {
                litSearchResult.Text = $"<span class='text-danger'><i class='fas fa-times-circle'></i> Error: {ex.Message}</span>";
                pnlSearchResult.Visible = true;
                pnlSearchResult.CssClass = "alert alert-danger";
                System.Diagnostics.Debug.WriteLine($"? Search error: {ex.Message}");
            }
        }

        protected void btnSearchBarcode_Click(object sender, EventArgs e)
        {
            Page.RegisterAsyncTask(new PageAsyncTask(SearchByBatchNumberAsync));
        }

        private async System.Threading.Tasks.Task SearchByBatchNumberAsync()
        {
            try
            {
                string batchNumber = txtSearchBarcode.Text.Trim();
                
                if (string.IsNullOrEmpty(batchNumber))
                {
                    litSearchResult.Text = "<span class='text-danger'>Please enter a batch number to search</span>";
                    pnlSearchResult.Visible = true;
                    return;
                }

                System.Diagnostics.Debug.WriteLine($"?? Searching for Batch Number: {batchNumber}");

                if (_variantService == null)
                {
                    await LoadDebugInfoAsync();
                }

                // Search all variants for matching batch number
                var allVariants = await _variantService.GetAllProductVariantsAsync();
                var variant = allVariants?.FirstOrDefault(v => v.BatchNumber == batchNumber);
                
                if (variant != null)
                {
                    litSearchResult.Text = $@"
                        <div class='card mt-2'>
                            <div class='card-body'>
                                <h5 class='card-title text-success'><i class='fas fa-check-circle'></i> Product Found!</h5>
                                <table class='table table-sm'>
                                    <tr><th>SKU:</th><td>{variant.SKU}</td></tr>
                                    <tr><th>Name:</th><td>{variant.VariantName}</td></tr>
                                    <tr><th>Size:</th><td>{variant.Size ?? "N/A"}</td></tr>
                                    <tr><th>Color:</th><td>{variant.Color ?? "N/A"}</td></tr>
                                    <tr><th>Stock:</th><td><span class='badge bg-{(variant.StockQuantity > 10 ? "success" : variant.StockQuantity > 0 ? "warning" : "danger")}'>{variant.StockQuantity}</span></td></tr>
                                    <tr><th>Price:</th><td>{variant.Price:C}</td></tr>
                                    <tr><th>Location:</th><td>{variant.Location ?? "N/A"}</td></tr>
                                    <tr><th>Batch #:</th><td>{variant.BatchNumber ?? "N/A"}</td></tr>
                                    <tr><th>Supplier:</th><td>{variant.SupplierName ?? "N/A"}</td></tr>
                                </table>
                            </div>
                        </div>";
                    System.Diagnostics.Debug.WriteLine($"? Found variant: {variant.VariantName}");
                }
                else
                {
                    litSearchResult.Text = $"<span class='text-warning'><i class='fas fa-exclamation-circle'></i> No product found with Batch Number: <strong>{batchNumber}</strong></span>";
                    System.Diagnostics.Debug.WriteLine($"? No variant found for batch: {batchNumber}");
                }
                
                pnlSearchResult.Visible = true;
                pnlSearchResult.CssClass = variant != null ? "alert alert-success" : "alert alert-warning";
            }
            catch (Exception ex)
            {
                litSearchResult.Text = $"<span class='text-danger'><i class='fas fa-times-circle'></i> Error: {ex.Message}</span>";
                pnlSearchResult.Visible = true;
                pnlSearchResult.CssClass = "alert alert-danger";
                System.Diagnostics.Debug.WriteLine($"? Search error: {ex.Message}");
            }
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            Page.RegisterAsyncTask(new PageAsyncTask(LoadDebugInfoAsync));
        }

        protected void btnClearSession_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Response.Redirect("DebugInfo.aspx");
        }
    }
}