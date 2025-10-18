using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using InventorySystem.Core.Models;
using InventorySystem.Core.Services;
using InventorySystem.Data.Repositories;

namespace InventorySystem
{
    public partial class Dashboard : Page
    {
        private ProductVariantService _variantService;
        private string SelectedProductId
        {
            get { return hdnSelectedProductId.Value; }
            set { hdnSelectedProductId.Value = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            // Check authentication
            if (Session["IsAuthenticated"] == null || !(bool)Session["IsAuthenticated"])
            {
                Response.Redirect("~/Login.aspx?ReturnUrl=" + Server.UrlEncode(Request.Url.PathAndQuery));
                return;
            }

            // Handle close panel postback
            if (Request.Form["__EVENTTARGET"] == hdnSelectedProductId.UniqueID && 
                Request.Form["__EVENTARGUMENT"] == "CLOSE")
            {
                pnlProductDetails.Visible = false;
                hdnSelectedProductId.Value = "";
                return;
            }

            // Initialize service
            try
            {
                var variantRepo = new ProductVariantRepository();
                _variantService = new ProductVariantService(variantRepo);
                System.Diagnostics.Debug.WriteLine("? Using MongoDB ProductVariantRepository");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"? MongoDB failed: {ex.Message}. Using InMemory repository");
                var inMemoryRepo = new InMemoryProductVariantRepository();
                _variantService = new ProductVariantService(inMemoryRepo);
            }

            if (!IsPostBack)
            {
                litUsername.Text = Session["Username"]?.ToString() ?? "User";
                // Load all products immediately on first load
                Page.RegisterAsyncTask(new PageAsyncTask(LoadDashboardDataAsync));
            }
        }

        private async System.Threading.Tasks.Task LoadDashboardDataAsync()
        {
            try
            {
                pnlLoading.Visible = true;
                pnlNoData.Visible = false;
                pnlProductsGrid.Visible = false;

                var variants = await _variantService.GetAllProductVariantsAsync();
                
                if (variants != null && variants.Any())
                {
                    UpdateStatistics(variants);
                    var filteredVariants = ApplyFilters(variants);
                    BindProductsGrid(filteredVariants);
                    
                    // Always show the grid if we have products
                    pnlProductsGrid.Visible = true;
                    pnlNoData.Visible = false;
                }
                else
                {
                    pnlNoData.Visible = true;
                    pnlProductsGrid.Visible = false;
                    UpdateStatistics(new List<ProductVariant>());
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"? Error loading data: {ex.Message}");
                pnlNoData.Visible = true;
                pnlProductsGrid.Visible = false;
                UpdateStatistics(new List<ProductVariant>());
            }
            finally
            {
                pnlLoading.Visible = false;
            }
        }

        private void UpdateStatistics(List<ProductVariant> variants)
        {
            if (variants == null) variants = new List<ProductVariant>();

            litTotalProducts.Text = variants.Count.ToString();
            litInStock.Text = variants.Count(v => v.StockQuantity > 10).ToString();
            litLowStock.Text = variants.Count(v => v.StockQuantity > 0 && v.StockQuantity <= 10).ToString();
            litOutOfStock.Text = variants.Count(v => v.StockQuantity == 0).ToString();
        }

        private List<ProductVariant> ApplyFilters(List<ProductVariant> variants)
        {
            var filtered = variants;

            // Search filter
            if (!string.IsNullOrEmpty(txtSearch.Text))
            {
                string searchTerm = txtSearch.Text.ToLower();
                filtered = filtered.Where(v =>
                    (v.VariantName?.ToLower().Contains(searchTerm) == true) ||
                    (v.SKU?.ToLower().Contains(searchTerm) == true)
                ).ToList();
            }

            // Status filter
            if (!string.IsNullOrEmpty(ddlStatusFilter.SelectedValue))
            {
                switch (ddlStatusFilter.SelectedValue)
                {
                    case "in-stock":
                        filtered = filtered.Where(v => v.StockQuantity > 10).ToList();
                        break;
                    case "low-stock":
                        filtered = filtered.Where(v => v.StockQuantity > 0 && v.StockQuantity <= 10).ToList();
                        break;
                    case "out-of-stock":
                        filtered = filtered.Where(v => v.StockQuantity == 0).ToList();
                        break;
                }
            }

            return filtered;
        }

        private void BindProductsGrid(List<ProductVariant> variants)
        {
            gvProducts.DataSource = variants;
            gvProducts.DataBind();
        }

        protected void btnScan_Click(object sender, EventArgs e)
        {
            Page.RegisterAsyncTask(new PageAsyncTask(ScanProductAsync));
        }

        private async System.Threading.Tasks.Task ScanProductAsync()
        {
            try
            {
                string sku = txtScanSKU.Text.Trim();
                
                if (string.IsNullOrEmpty(sku))
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "scanError", 
                        "alert('Please enter a SKU to scan');", true);
                    return;
                }

                System.Diagnostics.Debug.WriteLine($"?? Scanning for SKU: {sku}");

                var variant = await _variantService.GetProductVariantBySKUAsync(sku);
                
                if (variant != null)
                {
                    System.Diagnostics.Debug.WriteLine($"? Found variant: {variant.VariantName}");
                    
                    // Show details panel
                    SelectedProductId = variant.Id;
                    await ShowProductDetailsAsync(variant.Id);
                    
                    // Clear scan input
                    txtScanSKU.Text = "";
                    
                    // Show success message
                    ScriptManager.RegisterStartupScript(this, GetType(), "scanSuccess", 
                        $"showDetailsPanel(); alert('? Product found: {variant.VariantName}');", true);
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine($"? No variant found for SKU: {sku}");
                    ScriptManager.RegisterStartupScript(this, GetType(), "scanNotFound", 
                        $"alert('? No product found with SKU: {sku}');", true);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"? Scan error: {ex.Message}");
                ScriptManager.RegisterStartupScript(this, GetType(), "scanError", 
                    $"alert('Error: {ex.Message}');", true);
            }
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            Page.RegisterAsyncTask(new PageAsyncTask(LoadDashboardDataAsync));
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Response.Redirect("~/Login.aspx");
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            Page.RegisterAsyncTask(new PageAsyncTask(LoadDashboardDataAsync));
        }

        protected void ddlStatusFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Clear search text when filtering by status
            txtSearch.Text = "";
            Page.RegisterAsyncTask(new PageAsyncTask(LoadDashboardDataAsync));
        }

        protected void btnClearFilters_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            txtScanSKU.Text = "";
            ddlStatusFilter.SelectedIndex = 0; // Reset to "All Status"
            
            // Reload all products
            Page.RegisterAsyncTask(new PageAsyncTask(LoadDashboardDataAsync));
        }

        protected void gvProducts_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            Page.RegisterAsyncTask(new PageAsyncTask(() => HandleRowCommandAsync(e)));
        }

        private async System.Threading.Tasks.Task HandleRowCommandAsync(GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName == "ViewDetails")
                {
                    string productId = e.CommandArgument.ToString();
                    SelectedProductId = productId;
                    await ShowProductDetailsAsync(productId);
                    
                    // Make panel visible and show it
                    pnlProductDetails.Visible = true;
                    ScriptManager.RegisterStartupScript(this, GetType(), "showDetails", 
                        "showDetailsPanel();", true);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"? Row command error: {ex.Message}");
            }
        }

        protected void gvProducts_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            // Additional row binding logic if needed
        }

        private async System.Threading.Tasks.Task ShowProductDetailsAsync(string productId)
        {
            try
            {
                var variant = await _variantService.GetProductVariantByIdAsync(productId);
                
                if (variant != null)
                {
                    // Set product image
                    if (!string.IsNullOrEmpty(variant.VariantImg))
                    {
                        imgProductVariant.ImageUrl = variant.VariantImg;
                        imgProductVariant.Visible = true;
                        litNoImage.Visible = false;
                    }
                    else
                    {
                        imgProductVariant.Visible = false;
                        litNoImage.Visible = true;
                    }
                    
                    litDetailName.Text = variant.VariantName ?? "N/A";
                    litDetailDescription.Text = $"{variant.Size} | {variant.Color}";
                    litDetailSKU.Text = variant.SKU ?? "N/A";
                    litDetailSize.Text = variant.Size ?? "N/A";
                    litDetailColor.Text = variant.Color ?? "N/A";
                    litDetailPrice.Text = variant.Price.ToString("C");
                    litDetailLocation.Text = variant.Location ?? "N/A";
                    litDetailBatch.Text = variant.BatchNumber ?? "N/A";
                    litDetailSupplier.Text = variant.SupplierName ?? "N/A";
                    litDetailStock.Text = variant.StockQuantity.ToString();
                    litDetailLastStockIn.Text = variant.LastStockIn?.ToString("MMM dd, yyyy HH:mm") ?? "N/A";
                    litDetailLastStockOut.Text = variant.LastStockOut?.ToString("MMM dd, yyyy HH:mm") ?? "N/A";
                    
                    pnlProductDetails.Visible = true;
                    
                    System.Diagnostics.Debug.WriteLine($"? Details shown for: {variant.VariantName}");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"? Error showing details: {ex.Message}");
            }
        }

        protected void btnDecreaseStock_Click(object sender, EventArgs e)
        {
            Page.RegisterAsyncTask(new PageAsyncTask(() => UpdateStockAsync(-1)));
        }

        protected void btnIncreaseStock_Click(object sender, EventArgs e)
        {
            Page.RegisterAsyncTask(new PageAsyncTask(() => UpdateStockAsync(1)));
        }

        private async System.Threading.Tasks.Task UpdateStockAsync(int change)
        {
            try
            {
                string productId = SelectedProductId;
                
                if (string.IsNullOrEmpty(productId))
                {
                    System.Diagnostics.Debug.WriteLine("? No product selected");
                    return;
                }

                var variant = await _variantService.GetProductVariantByIdAsync(productId);
                
                if (variant != null)
                {
                    int newStock = Math.Max(0, variant.StockQuantity + change);
                    variant.StockQuantity = newStock;
                    variant.UpdatedAt = DateTime.UtcNow;
                    
                    // Update last stock in/out
                    if (change > 0)
                    {
                        variant.LastStockIn = DateTime.UtcNow;
                        
                        // Add stock movement
                        variant.StockMovements.Add(new StockMovement
                        {
                            MovementType = "StockIn",
                            Quantity = change,
                            ToLocation = variant.Location,
                            EmployeeName = Session["Username"]?.ToString() ?? "Employee",
                            Reason = "Manual Adjustment",
                            Notes = "Stock increased via dashboard",
                            Timestamp = DateTime.UtcNow
                        });
                    }
                    else if (change < 0)
                    {
                        variant.LastStockOut = DateTime.UtcNow;
                        
                        // Add stock movement
                        variant.StockMovements.Add(new StockMovement
                        {
                            MovementType = "StockOut",
                            Quantity = Math.Abs(change),
                            FromLocation = variant.Location,
                            EmployeeName = Session["Username"]?.ToString() ?? "Employee",
                            Reason = "Manual Adjustment",
                            Notes = "Stock decreased via dashboard",
                            Timestamp = DateTime.UtcNow
                        });
                    }
                    
                    bool success = await _variantService.UpdateProductVariantAsync(productId, variant);
                    
                    if (success)
                    {
                        System.Diagnostics.Debug.WriteLine($"? Stock updated: {variant.VariantName} -> {newStock}");
                        
                        // Refresh details
                        await ShowProductDetailsAsync(productId);
                        
                        // Reload grid
                        await LoadDashboardDataAsync();
                        
                        // Show panel again
                        ScriptManager.RegisterStartupScript(this, GetType(), "stockUpdated", 
                            $"showDetailsPanel(); alert('? Stock updated to {newStock}');", true);
                    }
                    else
                    {
                        System.Diagnostics.Debug.WriteLine("? Failed to update stock");
                        ScriptManager.RegisterStartupScript(this, GetType(), "updateError", 
                            "alert('Failed to update stock');", true);
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"? Stock update error: {ex.Message}");
                ScriptManager.RegisterStartupScript(this, GetType(), "updateError", 
                    $"alert('Error: {ex.Message}');", true);
            }
        }

        protected string GetStockStatusClass(object stockQuantity)
        {
            if (stockQuantity == null) return "bg-secondary";
            
            int stock = Convert.ToInt32(stockQuantity);
            
            if (stock == 0) return "bg-danger";
            if (stock <= 10) return "bg-warning";
            return "bg-success";
        }
    }
}