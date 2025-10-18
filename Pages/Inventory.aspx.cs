using System;
using System.Threading.Tasks;
using System.Web;
using System.Web.UI;
using System.Collections.Generic;
using Newtonsoft.Json;
using InventorySystem.Core.Models;
using InventorySystem.Core.Services;
using InventorySystem.Data.Repositories;
using System.IO;
using MongoDB.Bson;

namespace InventorySystem.Pages
{
    public partial class Inventory : System.Web.UI.Page
    {
        private ProductVariantService _productVariantService;

        protected void Page_Load(object sender, EventArgs e)
        {
            // Check authentication first - redirect to login if not authenticated
            if (Session["IsAuthenticated"] == null || !(bool)Session["IsAuthenticated"])
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            // Try MongoDB first, fall back to InMemory if it fails
            try
            {
                var productVariantRepository = new ProductVariantRepository(); // MongoDB
                _productVariantService = new ProductVariantService(productVariantRepository);
                System.Diagnostics.Debug.WriteLine("? Using MongoDB ProductVariant repository");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"? MongoDB failed: {ex.Message}. Using InMemory repository");
                var inMemoryRepository = new InMemoryProductVariantRepository();
                _productVariantService = new ProductVariantService(inMemoryRepository);
            }

            // Handle AJAX requests
            if (Request.HttpMethod == "POST" && Request.ContentType != null && Request.ContentType.Contains("application/json"))
            {
                ProcessAjaxRequest();
                return;
            }

            if (!IsPostBack)
            {
                System.Diagnostics.Debug.WriteLine("Page loaded - ProductVariant service ready");
            }
        }

        private async void ProcessAjaxRequest()
        {
            try
            {
                // Read the request body
                string requestBody;
                using (var reader = new StreamReader(Request.InputStream))
                {
                    Request.InputStream.Position = 0;
                    requestBody = await reader.ReadToEndAsync();
                }

                System.Diagnostics.Debug.WriteLine($"AJAX Request received: {requestBody}");

                var ajaxRequest = JsonConvert.DeserializeObject<AjaxRequest>(requestBody);
                object result = null;

                // Increment scan counter when searching for products
                if (ajaxRequest.MethodName == "GetProductVariantBySKU")
                {
                    Global.IncrementScanCounter();
                }

                switch (ajaxRequest.MethodName)
                {
                    case "GetProductVariantBySKU":
                        result = await GetProductVariantBySKU(ajaxRequest.Parameters["sku"]?.ToString());
                        break;

                    case "GetProductVariantById":
                        result = await GetProductVariantById(ajaxRequest.Parameters["variantId"]?.ToString());
                        break;

                    case "GetDashboardData":
                        result = await GetDashboardData();
                        break;

                    case "SearchProductVariants":
                        result = await SearchProductVariants(ajaxRequest.Parameters["searchTerm"]?.ToString());
                        break;

                    case "UpdateStockQuantity":
                        result = await UpdateStockQuantity(
                            ajaxRequest.Parameters["variantId"]?.ToString(),
                            Convert.ToInt32(ajaxRequest.Parameters["quantity"])
                        );
                        break;

                    case "CreateProductVariant":
                        result = await CreateProductVariant(ajaxRequest.Parameters);
                        break;

                    case "DeleteProductVariant":
                        result = await DeleteProductVariant(ajaxRequest.Parameters["variantId"]?.ToString());
                        break;

                    case "UpdateProductVariant":
                        result = await UpdateProductVariant(ajaxRequest.Parameters);
                        break;

                    case "StockIn":
                        result = await StockIn(ajaxRequest.Parameters);
                        break;

                    case "StockOut":
                        result = await StockOut(ajaxRequest.Parameters);
                        break;

                    case "TransferLocation":
                        result = await TransferLocation(ajaxRequest.Parameters);
                        break;

                    case "AdjustStock":
                        result = await AdjustStock(ajaxRequest.Parameters);
                        break;

                    case "GetExpiringProducts":
                        result = await GetExpiringProducts(ajaxRequest.Parameters);
                        break;

                    case "GetStockMovementHistory":
                        result = await GetStockMovementHistory(ajaxRequest.Parameters["variantId"]?.ToString());
                        break;

                    case "CheckRepositoryStatus":
                        result = await CheckRepositoryStatus();
                        break;

                    default:
                        result = new { success = false, message = "Unknown method: " + ajaxRequest.MethodName };
                        break;
                }

                // Send JSON response
                Response.Clear();
                Response.ContentType = "application/json; charset=utf-8";
                Response.Cache.SetCacheability(HttpCacheability.NoCache);
                
                var jsonResult = JsonConvert.SerializeObject(result, Formatting.Indented);
                System.Diagnostics.Debug.WriteLine($"AJAX Response: {jsonResult}");
                
                Response.Write(jsonResult);
                Response.Flush();
                Response.End();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"AJAX Error: {ex.Message}");
                
                // Send error response
                Response.Clear();
                Response.ContentType = "application/json; charset=utf-8";
                Response.Cache.SetCacheability(HttpCacheability.NoCache);
                
                var errorResult = new { 
                    success = false, 
                    message = ex.Message,
                    stackTrace = ex.StackTrace
                };
                
                Response.Write(JsonConvert.SerializeObject(errorResult, Formatting.Indented));
                Response.Flush();
                Response.End();
            }
        }

        private async Task<object> GetProductVariantBySKU(string sku)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"Searching for SKU: {sku}");

                if (string.IsNullOrWhiteSpace(sku))
                {
                    return new { success = false, message = "SKU is required" };
                }

                if (_productVariantService == null)
                {
                    return new { success = false, message = "Product variant service not available" };
                }

                var variant = await _productVariantService.GetProductVariantBySKUAsync(sku);

                if (variant != null)
                {
                    System.Diagnostics.Debug.WriteLine($"Product variant found: {variant.VariantName}");
                    return new { success = true, data = variant };
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine($"Product variant not found for SKU: {sku}");
                    return new { success = true, data = (object)null };
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in GetProductVariantBySKU: {ex.Message}");
                return new { success = false, message = ex.Message };
            }
        }

        private async Task<object> GetProductVariantById(string variantId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(variantId))
                {
                    return new { success = false, message = "Variant ID is required" };
                }

                if (_productVariantService == null)
                {
                    return new { success = false, message = "Product variant service not available" };
                }

                var variant = await _productVariantService.GetProductVariantByIdAsync(variantId);

                if (variant != null)
                {
                    return new { success = true, data = variant };
                }
                else
                {
                    return new { success = false, message = "Product variant not found" };
                }
            }
            catch (Exception ex)
            {
                return new { success = false, message = ex.Message };
            }
        }

        private async Task<object> GetDashboardData()
        {
            try
            {
                if (_productVariantService == null)
                {
                    return new { success = false, message = "Product variant service not available" };
                }

                var dashboardData = await _productVariantService.GetDashboardDataAsync();
                return new { success = true, data = dashboardData };
            }
            catch (Exception ex)
            {
                return new { success = false, message = ex.Message };
            }
        }

        private async Task<object> SearchProductVariants(string searchTerm)
        {
            try
            {
                if (_productVariantService == null)
                {
                    return new { success = false, message = "Product variant service not available" };
                }

                var variants = await _productVariantService.SearchProductVariantsAsync(searchTerm);
                return new { success = true, data = variants };
            }
            catch (Exception ex)
            {
                return new { success = false, message = ex.Message };
            }
        }

        private async Task<object> UpdateStockQuantity(string variantId, int quantity)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(variantId))
                {
                    return new { success = false, message = "Variant ID is required" };
                }

                if (_productVariantService == null)
                {
                    return new { success = false, message = "Product variant service not available" };
                }

                var success = await _productVariantService.UpdateStockQuantityAsync(variantId, quantity);
                return new { success = success, message = success ? "Stock quantity updated" : "Failed to update stock quantity" };
            }
            catch (Exception ex)
            {
                return new { success = false, message = ex.Message };
            }
        }

        private async Task<object> CreateProductVariant(Dictionary<string, object> parameters)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("?? === CREATING PRODUCT VARIANT ===");
                System.Diagnostics.Debug.WriteLine($"?? Parameters received: {string.Join(", ", parameters.Keys)}");
                
                if (_productVariantService == null)
                {
                    return new { success = false, message = "Product variant service not available" };
                }

                // Helper method to safely get parameter values
                string GetParameterValue(string key, string defaultValue = "")
                {
                    return parameters.ContainsKey(key) ? parameters[key]?.ToString() ?? defaultValue : defaultValue;
                }

                bool TryGetDecimal(string key, out decimal value, decimal defaultValue = 0m)
                {
                    if (parameters.ContainsKey(key) && decimal.TryParse(parameters[key]?.ToString(), out value))
                        return true;
                    value = defaultValue;
                    return defaultValue != 0m;
                }

                bool TryGetInt(string key, out int value, int defaultValue = 0)
                {
                    if (parameters.ContainsKey(key) && int.TryParse(parameters[key]?.ToString(), out value))
                        return true;
                    value = defaultValue;
                    return defaultValue != 0;
                }

                bool TryGetDateTime(string key, out DateTime? value)
                {
                    value = null;
                    if (parameters.ContainsKey(key) && !string.IsNullOrWhiteSpace(parameters[key]?.ToString()))
                    {
                        if (DateTime.TryParse(parameters[key].ToString(), out DateTime dateValue))
                        {
                            value = dateValue;
                            return true;
                        }
                    }
                    return false;
                }

                var variant = new ProductVariant
                {
                    SKU = GetParameterValue("sku"),
                    VariantName = GetParameterValue("variantName", "New Product Variant"),
                    Size = GetParameterValue("size", "Standard"),
                    Color = GetParameterValue("color", "Default"),
                    Dimensions = GetParameterValue("dimensions", "N/A"),
                    Location = GetParameterValue("location", "Warehouse A1"),
                    SupplierName = GetParameterValue("supplierName", "Default Supplier"),
                    BatchNumber = GetParameterValue("batchNumber"),
                    ProductId = GetParameterValue("productId", MongoDB.Bson.ObjectId.GenerateNewId().ToString()),
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                // Handle numeric values with proper error handling
                TryGetDecimal("price", out decimal price);
                variant.Price = price;

                TryGetInt("stockQuantity", out int stockQuantity);
                variant.StockQuantity = stockQuantity;

                TryGetInt("minimumStock", out int minimumStock, 5);
                variant.MinimumStock = minimumStock;

                TryGetDecimal("weight", out decimal weight);
                variant.Weight = weight;

                // Handle expiration date
                TryGetDateTime("expirationDate", out DateTime? expirationDate);
                variant.ExpirationDate = expirationDate;

                System.Diagnostics.Debug.WriteLine($"?? Creating variant: SKU={variant.SKU}, Name={variant.VariantName}");
                System.Diagnostics.Debug.WriteLine($"?? Price=${variant.Price}, Stock={variant.StockQuantity}");

                var createdVariant = await _productVariantService.CreateProductVariantAsync(variant);
                
                System.Diagnostics.Debug.WriteLine($"? Product variant created successfully with ID: {createdVariant.Id}");
                
                return new { success = true, data = createdVariant, message = "Product variant created successfully" };
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"? Error creating product variant: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"?? Stack trace: {ex.StackTrace}");
                return new { success = false, message = $"Error creating product variant: {ex.Message}" };
            }
        }

        private async Task<object> DeleteProductVariant(string variantId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(variantId))
                {
                    return new { success = false, message = "Variant ID is required" };
                }

                if (_productVariantService == null)
                {
                    return new { success = false, message = "Product variant service not available" };
                }

                var success = await _productVariantService.DeleteProductVariantAsync(variantId);
                return new { success = success, message = success ? "Product variant deleted successfully" : "Failed to delete product variant" };
            }
            catch (Exception ex)
            {
                return new { success = false, message = ex.Message };
            }
        }

        private async Task<object> UpdateProductVariant(Dictionary<string, object> parameters)
        {
            try
            {
                if (_productVariantService == null)
                {
                    return new { success = false, message = "Product variant service not available" };
                }

                var variantId = parameters["variantId"]?.ToString();
                if (string.IsNullOrWhiteSpace(variantId))
                {
                    return new { success = false, message = "Variant ID is required" };
                }

                // Get the existing variant first
                var existingVariant = await _productVariantService.GetProductVariantByIdAsync(variantId);
                if (existingVariant == null)
                {
                    return new { success = false, message = "Product variant not found" };
                }

                // Helper method to safely get parameter values
                string GetParameterValue(string key, string defaultValue = "")
                {
                    return parameters.ContainsKey(key) ? parameters[key]?.ToString() ?? defaultValue : defaultValue;
                }

                bool TryGetDateTime(string key, out DateTime? value)
                {
                    value = null;
                    if (parameters.ContainsKey(key) && !string.IsNullOrWhiteSpace(parameters[key]?.ToString()))
                    {
                        if (DateTime.TryParse(parameters[key].ToString(), out DateTime dateValue))
                        {
                            value = dateValue;
                            return true;
                        }
                    }
                    return false;
                }

                // Update the variant with new values
                existingVariant.VariantName = GetParameterValue("variantName", existingVariant.VariantName);
                existingVariant.Size = GetParameterValue("size", existingVariant.Size);
                existingVariant.Color = GetParameterValue("color", existingVariant.Color);
                existingVariant.Price = decimal.TryParse(parameters["price"]?.ToString(), out decimal price) ? price : existingVariant.Price;
                existingVariant.StockQuantity = int.TryParse(parameters["stockQuantity"]?.ToString(), out int stock) ? stock : existingVariant.StockQuantity;
                existingVariant.MinimumStock = int.TryParse(parameters["minimumStock"]?.ToString(), out int minStock) ? minStock : existingVariant.MinimumStock;
                existingVariant.Weight = decimal.TryParse(parameters["weight"]?.ToString(), out decimal weight) ? weight : existingVariant.Weight;
                existingVariant.Dimensions = GetParameterValue("dimensions", existingVariant.Dimensions);
                existingVariant.Location = GetParameterValue("location", existingVariant.Location);
                
                // Handle expiration date - if empty string is provided, set to null
                if (TryGetDateTime("expirationDate", out DateTime? expirationDate))
                {
                    existingVariant.ExpirationDate = expirationDate;
                }
                else if (parameters.ContainsKey("expirationDate") && string.IsNullOrWhiteSpace(parameters["expirationDate"]?.ToString()))
                {
                    existingVariant.ExpirationDate = null; // Clear expiration date if empty
                }
                
                existingVariant.UpdatedAt = DateTime.UtcNow;

                var success = await _productVariantService.UpdateProductVariantAsync(variantId, existingVariant);
                if (success)
                {
                    return new { success = true, data = existingVariant, message = "Product variant updated successfully" };
                }
                else
                {
                    return new { success = false, message = "Failed to update product variant" };
                }
            }
            catch (Exception ex)
            {
                return new { success = false, message = ex.Message };
            }
        }

        private async Task<object> StockIn(Dictionary<string, object> parameters)
        {
            try
            {
                if (_productVariantService == null)
                    return new { success = false, message = "Service not available" };

                var variantId = parameters["variantId"]?.ToString();
                var quantity = int.Parse(parameters["quantity"]?.ToString() ?? "0");
                var employeeId = parameters["employeeId"]?.ToString() ?? "SYSTEM";
                var employeeName = parameters["employeeName"]?.ToString() ?? "System User";
                var batchNumber = parameters["batchNumber"]?.ToString();
                var notes = parameters["notes"]?.ToString() ?? "";

                DateTime? expirationDate = null;
                if (parameters.ContainsKey("expirationDate") && parameters["expirationDate"] != null)
                {
                    if (DateTime.TryParse(parameters["expirationDate"].ToString(), out DateTime expDate))
                        expirationDate = expDate;
                }

                var result = await _productVariantService.StockInAsync(variantId, quantity, employeeId, employeeName, batchNumber, expirationDate, notes);
                return new { success = true, data = result, message = "Stock added successfully" };
            }
            catch (Exception ex)
            {
                return new { success = false, message = ex.Message };
            }
        }

        private async Task<object> StockOut(Dictionary<string, object> parameters)
        {
            try
            {
                if (_productVariantService == null)
                    return new { success = false, message = "Service not available" };

                var variantId = parameters["variantId"]?.ToString();
                var quantity = int.Parse(parameters["quantity"]?.ToString() ?? "0");
                var employeeId = parameters["employeeId"]?.ToString() ?? "SYSTEM";
                var employeeName = parameters["employeeName"]?.ToString() ?? "System User";
                var reason = parameters["reason"]?.ToString() ?? "Sale";
                var notes = parameters["notes"]?.ToString() ?? "";

                var result = await _productVariantService.StockOutAsync(variantId, quantity, employeeId, employeeName, reason, notes);
                return new { success = true, data = result, message = "Stock removed successfully" };
            }
            catch (Exception ex)
            {
                return new { success = false, message = ex.Message };
            }
        }

        private async Task<object> TransferLocation(Dictionary<string, object> parameters)
        {
            try
            {
                if (_productVariantService == null)
                    return new { success = false, message = "Service not available" };

                var variantId = parameters["variantId"]?.ToString();
                var newLocation = parameters["newLocation"]?.ToString();
                var employeeId = parameters["employeeId"]?.ToString() ?? "SYSTEM";
                var employeeName = parameters["employeeName"]?.ToString() ?? "System User";
                var notes = parameters["notes"]?.ToString() ?? "";

                var result = await _productVariantService.TransferLocationAsync(variantId, newLocation, employeeId, employeeName, notes);
                return new { success = true, data = result, message = "Location updated successfully" };
            }
            catch (Exception ex)
            {
                return new { success = false, message = ex.Message };
            }
        }

        private async Task<object> AdjustStock(Dictionary<string, object> parameters)
        {
            try
            {
                if (_productVariantService == null)
                    return new { success = false, message = "Service not available" };

                var variantId = parameters["variantId"]?.ToString();
                var newQuantity = int.Parse(parameters["newQuantity"]?.ToString() ?? "0");
                var employeeId = parameters["employeeId"]?.ToString() ?? "SYSTEM";
                var employeeName = parameters["employeeName"]?.ToString() ?? "System User";
                var reason = parameters["reason"]?.ToString() ?? "Manual Adjustment";
                var notes = parameters["notes"]?.ToString() ?? "";

                var result = await _productVariantService.AdjustStockAsync(variantId, newQuantity, employeeId, employeeName, reason, notes);
                return new { success = true, data = result, message = "Stock adjusted successfully" };
            }
            catch (Exception ex)
            {
                return new { success = false, message = ex.Message };
            }
        }

        private async Task<object> GetExpiringProducts(Dictionary<string, object> parameters)
        {
            try
            {
                if (_productVariantService == null)
                    return new { success = false, message = "Service not available" };

                var daysFromNow = int.Parse(parameters["daysFromNow"]?.ToString() ?? "30");
                var result = await _productVariantService.GetExpiringProductsAsync(daysFromNow);
                return new { success = true, data = result };
            }
            catch (Exception ex)
            {
                return new { success = false, message = ex.Message };
            }
        }

        private async Task<object> GetStockMovementHistory(string variantId)
        {
            try
            {
                if (_productVariantService == null)
                    return new { success = false, message = "Service not available" };

                var result = await _productVariantService.GetStockMovementHistoryAsync(variantId);
                return new { success = true, data = result };
            }
            catch (Exception ex)
            {
                return new { success = false, message = ex.Message };
            }
        }

        private async Task<object> CheckRepositoryStatus()
        {
            try
            {
                var repositoryType = _productVariantService.GetType().GetField("_productVariantRepository", 
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.GetValue(_productVariantService);
                
                var isMongoDb = repositoryType?.GetType().Name == "ProductVariantRepository";
                var allVariants = await _productVariantService.GetAllProductVariantsAsync();
                var totalCount = allVariants.Count;
                
                return new { 
                    success = true, 
                    isMongoDb = isMongoDb,
                    repositoryType = repositoryType?.GetType().Name ?? "Unknown",
                    totalVariants = totalCount,
                    connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["MongoDBConnection"]?.ConnectionString?.Substring(0, 50) + "...",
                    databaseName = System.Configuration.ConfigurationManager.AppSettings["DatabaseName"]
                };
            }
            catch (Exception ex)
            {
                return new { success = false, message = ex.Message };
            }
        }

        // Helper class for AJAX requests
        public class AjaxRequest
        {
            public string MethodName { get; set; }
            public Dictionary<string, object> Parameters { get; set; } = new Dictionary<string, object>();
        }
    }
}