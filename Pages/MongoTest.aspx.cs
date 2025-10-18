using System;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using InventorySystem.Data.Repositories;
using InventorySystem.Core.Services;

namespace InventorySystem.Pages
{
    public partial class MongoTest : System.Web.UI.Page
    {
        protected Button btnTest;
        protected Literal ltResults;

        protected void Page_Load(object sender, EventArgs e)
        {
            // Test page loaded
        }

        protected void btnTest_Click(object sender, EventArgs e)
        {
            var result = new StringBuilder();
            result.Append("<h2>Connection Test Results:</h2>");

            try
            {
                // Test MongoDB connection
                result.Append("<h3>Testing MongoDB Connection...</h3>");
                
                try
                {
                    var mongoRepo = new ProductVariantRepository();
                    var mongoService = new ProductVariantService(mongoRepo);
                    var variants = mongoService.GetAllProductVariantsAsync().Result;
                    
                    result.Append($"<p class='success'>? MongoDB Connection: SUCCESS</p>");
                    result.Append($"<p class='info'>Found {variants.Count} product variants in MongoDB</p>");
                }
                catch (Exception mongoEx)
                {
                    result.Append($"<p class='error'>? MongoDB Connection: FAILED</p>");
                    result.Append($"<p class='error'>Error: {mongoEx.Message}</p>");
                    
                    // Test InMemory fallback
                    result.Append("<h3>Testing InMemory Fallback...</h3>");
                    try
                    {
                        var inMemoryRepo = new InMemoryProductVariantRepository();
                        var inMemoryService = new ProductVariantService(inMemoryRepo);
                        var variants = inMemoryService.GetAllProductVariantsAsync().Result;
                        
                        result.Append($"<p class='success'>? InMemory Repository: SUCCESS</p>");
                        result.Append($"<p class='info'>Found {variants.Count} product variants in memory</p>");
                        
                        // Test specific SKU lookup
                        var testVariant = inMemoryService.GetProductVariantBySKUAsync("HS-30ML-001").Result;
                        if (testVariant != null)
                        {
                            result.Append($"<p class='success'>? SKU Lookup Test: SUCCESS</p>");
                            result.Append($"<pre>Found: {testVariant.VariantName}<br/>SKU: {testVariant.SKU}<br/>Price: ${testVariant.Price}<br/>Stock: {testVariant.StockQuantity}</pre>");
                        }
                        else
                        {
                            result.Append($"<p class='error'>? SKU Lookup Test: FAILED</p>");
                        }
                    }
                    catch (Exception inMemoryEx)
                    {
                        result.Append($"<p class='error'>? InMemory Repository: FAILED</p>");
                        result.Append($"<p class='error'>Error: {inMemoryEx.Message}</p>");
                    }
                }
            }
            catch (Exception ex)
            {
                result.Append($"<p class='error'>? General Error: {ex.Message}</p>");
                result.Append($"<pre>{ex.StackTrace}</pre>");
            }

            ltResults.Text = result.ToString();
        }
    }
}