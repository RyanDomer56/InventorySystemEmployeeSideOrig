using System;
using System.Collections.Generic;
using System.Web.UI;
using InventorySystem.Core.Models;
using InventorySystem.Core.Services;
using InventorySystem.Data.Repositories;

namespace InventorySystem
{
    public partial class InitializeData : Page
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
            catch (Exception ex)
            {
                ShowError($"Database connection error: {ex.Message}");
                return;
            }

            if (!IsPostBack)
            {
                LoadDatabaseStatus();
            }
        }

        protected async void btnInitializeSampleData_Click(object sender, EventArgs e)
        {
            try
            {
                var sampleProducts = GetSampleProducts();
                int addedCount = 0;
                int skippedCount = 0;

                foreach (var product in sampleProducts)
                {
                    // Check if product already exists
                    var existing = await _productService.GetProductByBarcodeAsync(product.Barcode);
                    if (existing == null)
                    {
                        var result = await _productService.CreateProductAsync(product);
                        if (result != null)
                        {
                            addedCount++;
                        }
                    }
                    else
                    {
                        skippedCount++;
                    }
                }

                string message = $"Successfully added {addedCount} products to the database.";
                if (skippedCount > 0)
                {
                    message += $" Skipped {skippedCount} products that already exist.";
                }

                ShowSuccess(message);
                LoadDatabaseStatus();
            }
            catch (Exception ex)
            {
                ShowError($"Error initializing sample data: {ex.Message}");
            }
        }

        protected async void btnClearDatabase_Click(object sender, EventArgs e)
        {
            try
            {
                var allProducts = await _productService.GetAllProductsAsync();
                int deletedCount = 0;

                foreach (var product in allProducts)
                {
                    bool deleted = await _productService.DeleteProductAsync(product.Id);
                    if (deleted)
                    {
                        deletedCount++;
                    }
                }

                ShowSuccess($"Successfully deleted {deletedCount} products from the database.");
                LoadDatabaseStatus();
            }
            catch (Exception ex)
            {
                ShowError($"Error clearing database: {ex.Message}");
            }
        }

        protected async void btnRefreshStatus_Click(object sender, EventArgs e)
        {
            LoadDatabaseStatus();
        }

        private async void LoadDatabaseStatus()
        {
            try
            {
                var products = await _productService.GetAllProductsAsync();
                litProductCount.Text = products?.Count.ToString() ?? "0";
            }
            catch (Exception ex)
            {
                litProductCount.Text = $"Error: {ex.Message}";
            }
        }

        private List<Product> GetSampleProducts()
        {
            return new List<Product>
            {
                // Skincare Products
                new Product
                {
                    SKU = "SHE-CLEAN-001",
                    Barcode = "1234567890123",
                    Name = "Gentle Cleansing Foam",
                    Description = "Luxurious foaming cleanser for all skin types. Removes makeup and impurities while maintaining skin's natural moisture barrier.",
                    Quantity = 25,
                    Price = 24.99M,
                    Location = "A1-Skincare",
                    Supplier = new Supplier
                    {
                        Name = "BeautyLab Suppliers",
                        ContactPerson = "Sarah Johnson",
                        Phone = "+1-555-0101",
                        Email = "sarah@beautylab.com"
                    }
                },
                new Product
                {
                    SKU = "SHE-MOIST-002",
                    Barcode = "1234567890124",
                    Name = "Hydrating Day Moisturizer",
                    Description = "Lightweight daily moisturizer with SPF 30 protection. Infused with hyaluronic acid and vitamin E.",
                    Quantity = 18,
                    Price = 32.50M,
                    Location = "A1-Skincare",
                    Supplier = new Supplier
                    {
                        Name = "BeautyLab Suppliers",
                        ContactPerson = "Sarah Johnson",
                        Phone = "+1-555-0101",
                        Email = "sarah@beautylab.com"
                    }
                },
                new Product
                {
                    SKU = "SHE-SERUM-003",
                    Barcode = "1234567890125",
                    Name = "Vitamin C Brightening Serum",
                    Description = "Potent vitamin C serum that brightens complexion and reduces dark spots. Perfect for morning skincare routine.",
                    Quantity = 12,
                    Price = 45.00M,
                    Location = "A1-Skincare",
                    Supplier = new Supplier
                    {
                        Name = "Pure Essence Co.",
                        ContactPerson = "Michael Chen",
                        Phone = "+1-555-0102",
                        Email = "michael@pureessence.com"
                    }
                },
                new Product
                {
                    SKU = "SHE-NIGHT-004",
                    Barcode = "1234567890126",
                    Name = "Overnight Repair Cream",
                    Description = "Rich nighttime moisturizer with retinol and peptides. Helps reduce fine lines and improves skin texture.",
                    Quantity = 8,
                    Price = 38.75M,
                    Location = "A1-Skincare",
                    Supplier = new Supplier
                    {
                        Name = "Pure Essence Co.",
                        ContactPerson = "Michael Chen",
                        Phone = "+1-555-0102",
                        Email = "michael@pureessence.com"
                    }
                },

                // Makeup Products
                new Product
                {
                    SKU = "SHE-LIP-005",
                    Barcode = "1234567890127",
                    Name = "Matte Liquid Lipstick - Rose",
                    Description = "Long-lasting matte liquid lipstick in beautiful rose shade. Comfortable wear for up to 8 hours.",
                    Quantity = 30,
                    Price = 18.99M,
                    Location = "B2-Makeup",
                    Supplier = new Supplier
                    {
                        Name = "ColorCraft Cosmetics",
                        ContactPerson = "Emma Rodriguez",
                        Phone = "+1-555-0103",
                        Email = "emma@colorcraft.com"
                    }
                },
                new Product
                {
                    SKU = "SHE-FOUND-006",
                    Barcode = "1234567890128",
                    Name = "Full Coverage Foundation",
                    Description = "Medium to full coverage foundation with buildable formula. Available in 20 shades for all skin tones.",
                    Quantity = 22,
                    Price = 28.50M,
                    Location = "B2-Makeup",
                    Supplier = new Supplier
                    {
                        Name = "ColorCraft Cosmetics",
                        ContactPerson = "Emma Rodriguez",
                        Phone = "+1-555-0103",
                        Email = "emma@colorcraft.com"
                    }
                },
                new Product
                {
                    SKU = "SHE-MASC-007",
                    Barcode = "1234567890129",
                    Name = "Volumizing Mascara",
                    Description = "Dramatic volume and length mascara with buildable formula. Waterproof and smudge-proof for all-day wear.",
                    Quantity = 35,
                    Price = 22.00M,
                    Location = "B2-Makeup",
                    Supplier = new Supplier
                    {
                        Name = "Glamour Beauty Inc.",
                        ContactPerson = "David Kim",
                        Phone = "+1-555-0104",
                        Email = "david@glamourbeauty.com"
                    }
                },
                new Product
                {
                    SKU = "SHE-BROW-008",
                    Barcode = "1234567890130",
                    Name = "Precision Brow Pencil",
                    Description = "Ultra-fine brow pencil for precise hair-like strokes. Includes spoolie brush for blending.",
                    Quantity = 28,
                    Price = 16.75M,
                    Location = "B2-Makeup",
                    Supplier = new Supplier
                    {
                        Name = "Glamour Beauty Inc.",
                        ContactPerson = "David Kim",
                        Phone = "+1-555-0104",
                        Email = "david@glamourbeauty.com"
                    }
                },

                // Hair Care Products
                new Product
                {
                    SKU = "SHE-SHAM-009",
                    Barcode = "1234567890131",
                    Name = "Sulfate-Free Shampoo",
                    Description = "Gentle sulfate-free shampoo for color-treated hair. Infused with argan oil and keratin.",
                    Quantity = 15,
                    Price = 19.99M,
                    Location = "C3-Haircare",
                    Supplier = new Supplier
                    {
                        Name = "Hair Therapy Solutions",
                        ContactPerson = "Lisa Martinez",
                        Phone = "+1-555-0105",
                        Email = "lisa@hairtherapy.com"
                    }
                },
                new Product
                {
                    SKU = "SHE-COND-010",
                    Barcode = "1234567890132",
                    Name = "Deep Conditioning Treatment",
                    Description = "Intensive conditioning treatment for dry and damaged hair. Weekly treatment for smooth, shiny hair.",
                    Quantity = 20,
                    Price = 24.50M,
                    Location = "C3-Haircare",
                    Supplier = new Supplier
                    {
                        Name = "Hair Therapy Solutions",
                        ContactPerson = "Lisa Martinez",
                        Phone = "+1-555-0105",
                        Email = "lisa@hairtherapy.com"
                    }
                },

                // Beauty Tools
                new Product
                {
                    SKU = "SHE-BRUSH-011",
                    Barcode = "1234567890133",
                    Name = "Professional Makeup Brush Set",
                    Description = "10-piece professional makeup brush set with synthetic bristles. Includes foundation, eyeshadow, and blending brushes.",
                    Quantity = 12,
                    Price = 49.99M,
                    Location = "D4-Tools",
                    Supplier = new Supplier
                    {
                        Name = "Professional Tools Co.",
                        ContactPerson = "Robert Wilson",
                        Phone = "+1-555-0106",
                        Email = "robert@protools.com"
                    }
                },
                new Product
                {
                    SKU = "SHE-SPONGE-012",
                    Barcode = "1234567890134",
                    Name = "Beauty Blending Sponge",
                    Description = "Latex-free beauty sponge for flawless makeup application. Use damp for best results.",
                    Quantity = 45,
                    Price = 8.99M,
                    Location = "D4-Tools",
                    Supplier = new Supplier
                    {
                        Name = "Professional Tools Co.",
                        ContactPerson = "Robert Wilson",
                        Phone = "+1-555-0106",
                        Email = "robert@protools.com"
                    }
                },

                // Low stock items for testing
                new Product
                {
                    SKU = "SHE-LIP-013",
                    Barcode = "1234567890135",
                    Name = "Lip Gloss - Clear",
                    Description = "Non-sticky clear lip gloss with high shine finish. Perfect for everyday wear.",
                    Quantity = 3, // Low stock
                    Price = 12.99M,
                    Location = "B2-Makeup",
                    Supplier = new Supplier
                    {
                        Name = "ColorCraft Cosmetics",
                        ContactPerson = "Emma Rodriguez",
                        Phone = "+1-555-0103",
                        Email = "emma@colorcraft.com"
                    }
                },

                // Out of stock item for testing
                new Product
                {
                    SKU = "SHE-TONER-014",
                    Barcode = "1234567890136",
                    Name = "Balancing Toner",
                    Description = "Alcohol-free toner that balances skin pH and minimizes pores. Suitable for sensitive skin.",
                    Quantity = 0, // Out of stock
                    Price = 21.50M,
                    Location = "A1-Skincare",
                    Supplier = new Supplier
                    {
                        Name = "Pure Essence Co.",
                        ContactPerson = "Michael Chen",
                        Phone = "+1-555-0102",
                        Email = "michael@pureessence.com"
                    }
                }
            };
        }

        private void ShowSuccess(string message)
        {
            pnlMessage.CssClass = "alert alert-success";
            litMessage.Text = $"<i class='fas fa-check-circle'></i> {message}";
            pnlMessage.Visible = true;
        }

        private void ShowError(string message)
        {
            pnlMessage.CssClass = "alert alert-danger";
            litMessage.Text = $"<i class='fas fa-exclamation-triangle'></i> {message}";
            pnlMessage.Visible = true;
        }
    }
}