using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using InventorySystem.Core.Models;
using InventorySystem.Core.Services;
using InventorySystem.Data.Repositories;

namespace InventorySystem
{
    public partial class BarcodeScanner : Page
    {
        private ProductService _productService;
        private List<ScannedProduct> RecentScans
        {
            get
            {
                return Session["RecentScans"] as List<ScannedProduct> ?? new List<ScannedProduct>();
            }
            set
            {
                Session["RecentScans"] = value;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            // Check authentication
            if (Session["IsAuthenticated"] == null || !(bool)Session["IsAuthenticated"])
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            // Initialize service with fallback repository
            try
            {
                // Try MongoDB first, fall back to InMemory if it fails
                var productRepository = new ProductRepository();
                _productService = new ProductService(productRepository);
                System.Diagnostics.Debug.WriteLine("? Using MongoDB ProductRepository");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"? MongoDB failed: {ex.Message}. Using InMemory repository");
                // Fall back to in-memory repository
                var inMemoryRepository = new InMemoryProductRepository();
                _productService = new ProductService(inMemoryRepository);
            }

            if (!IsPostBack)
            {
                LoadRecentScans();
                FocusOnSearch();
            }
        }

        protected async void btnSearch_Click(object sender, EventArgs e)
        {
            string searchTerm = txtBarcode.Text.Trim();
            
            if (string.IsNullOrEmpty(searchTerm))
            {
                ShowError("Please enter a SKU or barcode to search.");
                return;
            }

            try
            {
                pnlScanning.Visible = true;
                pnlProductInfo.Visible = false;
                pnlNoProduct.Visible = false;
                pnlWelcome.Visible = false;

                // Search by SKU or Barcode
                Product product = await _productService.GetProductBySKUAsync(searchTerm);
                if (product == null)
                {
                    product = await _productService.GetProductByBarcodeAsync(searchTerm);
                }

                pnlScanning.Visible = false;

                if (product != null)
                {
                    DisplayProduct(product);
                    AddToRecentScans(product);
                    LoadRecentScans();
                    
                    // Increment scan counter
                    Global.IncrementScanCounter();
                    
                    ShowSuccess($"Product found: {product.Name}");
                }
                else
                {
                    pnlNoProduct.Visible = true;
                    ShowError("Product not found with the entered SKU or barcode.");
                }
            }
            catch (Exception ex)
            {
                pnlScanning.Visible = false;
                ShowError($"Error searching for product: {ex.Message}");
            }
            finally
            {
                // Clear search and refocus
                txtBarcode.Text = "";
                FocusOnSearch();
            }
        }

        private void DisplayProduct(Product product)
        {
            litProductName.Text = product.Name ?? "Unknown Product";
            litProductDescription.Text = product.Description ?? "No description available";
            litSKU.Text = product.SKU ?? "N/A";
            litBarcode.Text = product.Barcode ?? "N/A";
            litPrice.Text = product.Price.ToString("C");
            litLocation.Text = product.Location ?? "Not specified";
            litQuantity.Text = product.Quantity.ToString();
            
            // Set status with badge styling
            string statusBadge = GetStatusBadge(product);
            litStatus.Text = statusBadge;
            
            // Update quantity badge styling
            quantityBadge.Attributes["class"] = $"badge fs-4 px-4 py-2 {GetQuantityBadgeClass(product)}";
            
            // Enable/disable buttons based on quantity
            btnDecrease.Enabled = product.Quantity > 0;
            if (product.Quantity <= 0)
            {
                btnDecrease.CssClass = "btn btn-outline-danger btn-lg me-3 disabled";
            }
            else
            {
                btnDecrease.CssClass = "btn btn-outline-danger btn-lg me-3";
            }
            
            // Store product ID in ViewState for quantity updates
            ViewState["CurrentProductId"] = product.Id;
            
            pnlProductInfo.Visible = true;
            
            // Add product found animation
            ScriptManager.RegisterStartupScript(this, GetType(), "productFound", 
                "animateProductFound();", true);
        }

        private string GetStatusBadge(Product product)
        {
            string badgeClass = GetStatusClass(product.Status);
            return $"<span class='badge {badgeClass}'>{product.StatusText}</span>";
        }

        private string GetStatusClass(string status)
        {
            switch (status)
            {
                case "in-stock": return "in-stock";
                case "low-stock": return "low-stock";
                case "out-of-stock": return "out-of-stock";
                default: return "in-stock";
            }
        }

        private string GetQuantityBadgeClass(Product product)
        {
            switch (product.Status)
            {
                case "in-stock": return "in-stock";
                case "low-stock": return "low-stock";
                case "out-of-stock": return "out-of-stock";
                default: return "in-stock";
            }
        }

        protected async void btnIncrease_Click(object sender, EventArgs e)
        {
            await UpdateProductQuantity(1);
        }

        protected async void btnDecrease_Click(object sender, EventArgs e)
        {
            await UpdateProductQuantity(-1);
        }

        private async System.Threading.Tasks.Task UpdateProductQuantity(int change)
        {
            try
            {
                string productId = ViewState["CurrentProductId"]?.ToString();
                if (string.IsNullOrEmpty(productId))
                {
                    ShowError("No product selected for quantity update.");
                    return;
                }

                var product = await _productService.GetProductByIdAsync(productId);
                if (product != null)
                {
                    int newQuantity = Math.Max(0, product.Quantity + change);
                    product.Quantity = newQuantity;

                    bool success = await _productService.UpdateProductAsync(productId, product);
                    if (success)
                    {
                        DisplayProduct(product); // Refresh display
                        string action = change > 0 ? "increased" : "decreased";
                        ShowSuccess($"Quantity {action} successfully. New quantity: {newQuantity}");
                        
                        // Update recent scans if this product is in the list
                        UpdateRecentScansQuantity(product);
                        LoadRecentScans();
                        
                        // Add quantity update animation
                        ScriptManager.RegisterStartupScript(this, GetType(), "quantityUpdate", 
                            "animateQuantityUpdate();", true);
                    }
                    else
                    {
                        ShowError("Failed to update product quantity.");
                    }
                }
                else
                {
                    ShowError("Product not found for quantity update.");
                }
            }
            catch (Exception ex)
            {
                ShowError($"Error updating quantity: {ex.Message}");
            }
        }

        protected void btnClearProduct_Click(object sender, EventArgs e)
        {
            ClearProductDisplay();
            FocusOnSearch();
        }

        protected void btnTryAgain_Click(object sender, EventArgs e)
        {
            pnlNoProduct.Visible = false;
            pnlWelcome.Visible = true;
            FocusOnSearch();
        }

        private void ClearProductDisplay()
        {
            pnlProductInfo.Visible = false;
            pnlNoProduct.Visible = false;
            pnlWelcome.Visible = true;
            ViewState["CurrentProductId"] = null;
            txtBarcode.Text = "";
        }

        private void AddToRecentScans(Product product)
        {
            var recentScans = RecentScans;
            
            // Remove existing entry if present
            recentScans.RemoveAll(s => s.Id == product.Id);
            
            // Add to beginning of list
            recentScans.Insert(0, new ScannedProduct
            {
                Id = product.Id,
                Name = product.Name,
                SKU = product.SKU,
                Quantity = product.Quantity,
                Location = product.Location,
                ScannedAt = DateTime.Now
            });
            
            // Keep only last 10 scans
            if (recentScans.Count > 10)
            {
                recentScans = recentScans.Take(10).ToList();
            }
            
            RecentScans = recentScans;
        }

        private void UpdateRecentScansQuantity(Product product)
        {
            var recentScans = RecentScans;
            var existingItem = recentScans.FirstOrDefault(s => s.Id == product.Id);
            if (existingItem != null)
            {
                existingItem.Quantity = product.Quantity;
                RecentScans = recentScans;
            }
        }

        private void LoadRecentScans()
        {
            var recentScans = RecentScans;
            if (recentScans.Any())
            {
                rptRecentScans.DataSource = recentScans;
                rptRecentScans.DataBind();
                pnlRecentScans.Visible = true;
            }
            else
            {
                pnlRecentScans.Visible = false;
            }
        }

        private void FocusOnSearch()
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "focusSearch", "focusSearch();", true);
        }

        private void ShowError(string message)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "showError", 
                $"showToast('{message.Replace("'", "\\'")}', 'danger');", true);
        }

        private void ShowSuccess(string message)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "showSuccess", 
                $"showToast('{message.Replace("'", "\\'")}', 'success');", true);
        }
    }

    // Helper class for recent scans
    public class ScannedProduct
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string SKU { get; set; }
        public int Quantity { get; set; }
        public string Location { get; set; }
        public DateTime ScannedAt { get; set; }
    }
}