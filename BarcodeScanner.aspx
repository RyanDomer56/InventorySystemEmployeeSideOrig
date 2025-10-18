<%@ Page Title="Barcode Scanner" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="BarcodeScanner.aspx.cs" Inherits="InventorySystem.BarcodeScanner" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="row" data-aos="fade-up">
        <div class="col-12">
            <div class="card fade-in">
                <div class="card-header" style="background: var(--gradient-pink); color: white;">
                    <h4 class="mb-0">
                        <i class="fas fa-barcode pulse-icon"></i> Barcode Scanner
                    </h4>
                    <small>Scan or type SKU/Barcode to find products</small>
                </div>
                <div class="card-body">
                    <div class="row">
                        <!-- Scanner Input Section -->
                        <div class="col-md-6" data-aos="fade-right">
                            <div class="card h-100 scanner-card" style="border: 2px dashed var(--primary-pink);">
                                <div class="card-body text-center">
                                    <div class="scanner-icon-container">
                                        <i class="fas fa-barcode fa-4x mb-3 scanner-icon" style="color: var(--primary-pink);"></i>
                                        <div class="scanner-beam"></div>
                                    </div>
                                    <h5>Scan or Enter Product Code</h5>
                                    
                                    <div class="form-group mb-3">
                                        <label for="txtBarcode" class="form-label fw-semibold">SKU / Barcode</label>
                                        <div class="input-group input-group-lg">
                                            <span class="input-group-text animated-input-icon" style="background: var(--light-pink); border-color: var(--primary-pink);">
                                                <i class="fas fa-search" style="color: var(--primary-pink);"></i>
                                            </span>
                                            <asp:TextBox ID="txtBarcode" runat="server" CssClass="form-control animated-input" 
                                                        placeholder="Scan or type here..." 
                                                        style="border-color: var(--primary-pink); font-size: 1.2rem;"
                                                        onkeypress="return handleEnterKey(event)" />
                                        </div>
                                    </div>
                                    
                                    <asp:Button ID="btnSearch" runat="server" Text="Search Product" 
                                               CssClass="btn btn-primary btn-lg mb-3 animated-btn" OnClick="btnSearch_Click" />
                                    
                                    <div>
                                        <small class="text-muted">
                                            <i class="fas fa-info-circle"></i> 
                                            Position the barcode in front of your scanner or type manually
                                        </small>
                                    </div>
                                    
                                    <asp:Panel ID="pnlScanning" runat="server" CssClass="mt-3 scanning-panel" Visible="false">
                                        <div class="scanning-animation">
                                            <div class="loading-spinner"></div>
                                            <div class="scan-lines">
                                                <div class="scan-line"></div>
                                                <div class="scan-line"></div>
                                                <div class="scan-line"></div>
                                            </div>
                                        </div>
                                        <p class="mt-2">Searching...</p>
                                    </asp:Panel>
                                </div>
                            </div>
                        </div>
                        
                        <!-- Product Info Section -->
                        <div class="col-md-6" data-aos="fade-left">
                            <asp:Panel ID="pnlProductInfo" runat="server" Visible="false">
                                <div class="card h-100 product-card" style="border: 2px solid var(--primary-pink);">
                                    <div class="card-header product-header" style="background: var(--light-pink); color: var(--text-dark);">
                                        <h6 class="mb-0">
                                            <i class="fas fa-box rotate-icon"></i> Product Information
                                        </h6>
                                    </div>
                                    <div class="card-body">
                                        <div class="row">
                                            <div class="col-12 mb-3">
                                                <h5 class="text-primary product-name"><asp:Literal ID="litProductName" runat="server"></asp:Literal></h5>
                                                <p class="text-muted mb-2 product-description"><asp:Literal ID="litProductDescription" runat="server"></asp:Literal></p>
                                            </div>
                                        </div>
                                        
                                        <table class="table table-borderless table-sm product-details">
                                            <tr>
                                                <td class="fw-semibold">SKU:</td>
                                                <td><asp:Literal ID="litSKU" runat="server"></asp:Literal></td>
                                            </tr>
                                            <tr>
                                                <td class="fw-semibold">Barcode:</td>
                                                <td><asp:Literal ID="litBarcode" runat="server"></asp:Literal></td>
                                            </tr>
                                            <tr>
                                                <td class="fw-semibold">Price:</td>
                                                <td class="price-display"><asp:Literal ID="litPrice" runat="server"></asp:Literal></td>
                                            </tr>
                                            <tr>
                                                <td class="fw-semibold">Location:</td>
                                                <td><asp:Literal ID="litLocation" runat="server"></asp:Literal></td>
                                            </tr>
                                            <tr>
                                                <td class="fw-semibold">Status:</td>
                                                <td><asp:Literal ID="litStatus" runat="server"></asp:Literal></td>
                                            </tr>
                                        </table>
                                        
                                        <!-- Quantity Control -->
                                        <div class="row mt-4">
                                            <div class="col-12">
                                                <h6 class="fw-bold text-primary">Stock Management</h6>
                                                <div class="quantity-control d-flex align-items-center justify-content-center bg-light p-3 rounded">
                                                    <asp:Button ID="btnDecrease" runat="server" Text="-" 
                                                               CssClass="btn btn-outline-danger btn-lg me-3 quantity-btn" 
                                                               OnClick="btnDecrease_Click" />
                                                    
                                                    <div class="text-center mx-4">
                                                        <small class="text-muted d-block">Current Stock</small>
                                                        <span class="badge fs-4 px-4 py-2 quantity-badge" id="quantityBadge" runat="server">
                                                            <asp:Literal ID="litQuantity" runat="server">0</asp:Literal>
                                                        </span>
                                                    </div>
                                                    
                                                    <asp:Button ID="btnIncrease" runat="server" Text="+" 
                                                               CssClass="btn btn-outline-success btn-lg ms-3 quantity-btn" 
                                                               OnClick="btnIncrease_Click" />
                                                </div>
                                            </div>
                                        </div>
                                        
                                        <div class="mt-3 text-center">
                                            <asp:Button ID="btnClearProduct" runat="server" Text="Clear" 
                                                       CssClass="btn btn-outline-secondary clear-btn" OnClick="btnClearProduct_Click" />
                                        </div>
                                    </div>
                                </div>
                            </asp:Panel>
                            
                            <!-- No Product Found -->
                            <asp:Panel ID="pnlNoProduct" runat="server" Visible="false">
                                <div class="card h-100 error-card" style="border: 2px dashed #dc3545;">
                                    <div class="card-body text-center">
                                        <div class="error-animation">
                                            <i class="fas fa-exclamation-triangle fa-3x text-warning mb-3 shake-icon"></i>
                                        </div>
                                        <h5 class="text-danger">Product Not Found</h5>
                                        <p class="text-muted">
                                            No product found with the entered SKU or barcode.
                                            <br />Please check and try again.
                                        </p>
                                        <asp:Button ID="btnTryAgain" runat="server" Text="Try Again" 
                                                   CssClass="btn btn-outline-primary retry-btn" OnClick="btnTryAgain_Click" />
                                    </div>
                                </div>
                            </asp:Panel>
                            
                            <!-- Welcome Message -->
                            <asp:Panel ID="pnlWelcome" runat="server">
                                <div class="card h-100 welcome-card" style="border: 2px dashed var(--accent-pink);">
                                    <div class="card-body text-center">
                                        <div class="welcome-animation">
                                            <i class="fas fa-hand-sparkles fa-3x mb-3 float-icon" style="color: var(--primary-pink);"></i>
                                        </div>
                                        <h5 style="color: var(--primary-pink);">Welcome to SheEssentials</h5>
                                        <p class="text-muted">
                                            Scan or enter a product SKU/barcode to view and manage inventory.
                                            <br />
                                            <br />
                                            <small>
                                                <i class="fas fa-lightbulb"></i> 
                                                <strong>Tips:</strong> Use a barcode scanner for faster input, 
                                                or type the SKU manually.
                                            </small>
                                        </p>
                                    </div>
                                </div>
                            </asp:Panel>
                        </div>
                    </div>
                    
                    <!-- Recent Scans -->
                    <asp:Panel ID="pnlRecentScans" runat="server" CssClass="mt-4" Visible="false" data-aos="fade-up" data-aos-delay="200">
                        <div class="card recent-scans-card">
                            <div class="card-header" style="background: var(--light-pink); color: var(--text-dark);">
                                <h6 class="mb-0">
                                    <i class="fas fa-history rotate-icon"></i> Recent Scans
                                </h6>
                            </div>
                            <div class="card-body">
                                <asp:Repeater ID="rptRecentScans" runat="server">
                                    <HeaderTemplate>
                                        <div class="list-group">
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <div class="list-group-item list-group-item-action recent-scan-item">
                                            <div class="d-flex w-100 justify-content-between">
                                                <h6 class="mb-1"><%# Eval("Name") %></h6>
                                                <small class="text-muted"><%# Eval("ScannedAt", "{0:HH:mm}") %></small>
                                            </div>
                                            <p class="mb-1">SKU: <%# Eval("SKU") %> | Quantity: <%# Eval("Quantity") %></p>
                                            <small class="text-muted"><%# Eval("Location") %></small>
                                        </div>
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        </div>
                                    </FooterTemplate>
                                </asp:Repeater>
                            </div>
                        </div>
                    </asp:Panel>
                </div>
            </div>
        </div>
    </div>

    <!-- Toast Container -->
    <div id="toastContainer" style="position: fixed; top: 20px; right: 20px; z-index: 9999;"></div>

    <style>
        /* Enhanced Animations */
        .pulse-icon {
            animation: pulse 2s infinite;
        }

        .scanner-icon-container {
            position: relative;
            display: inline-block;
        }

        .scanner-beam {
            position: absolute;
            top: 50%;
            left: 0;
            right: 0;
            height: 2px;
            background: linear-gradient(90deg, transparent, var(--primary-pink), transparent);
            animation: scannerBeam 2s ease-in-out infinite;
            transform: translateY(-50%);
        }

        .scanner-icon {
            transition: all 0.3s ease;
        }

        .scanner-card:hover .scanner-icon {
            transform: scale(1.1);
            color: var(--dark-pink) !important;
        }

        .animated-input {
            transition: all 0.3s ease;
        }

        .animated-input:focus {
            transform: scale(1.02);
            box-shadow: 0 0 20px rgba(233, 30, 99, 0.3);
        }

        .animated-input-icon {
            transition: all 0.3s ease;
        }

        .animated-input:focus + .animated-input-icon {
            transform: scale(1.1);
        }

        .animated-btn {
            position: relative;
            overflow: hidden;
            transition: all 0.3s ease;
        }

        .animated-btn:hover {
            transform: translateY(-3px);
            box-shadow: 0 8px 25px rgba(233, 30, 99, 0.3);
        }

        .scanning-animation {
            position: relative;
            display: flex;
            flex-direction: column;
            align-items: center;
        }

        .scan-lines {
            display: flex;
            gap: 5px;
            margin-top: 10px;
        }

        .scan-line {
            width: 3px;
            height: 20px;
            background: var(--primary-pink);
            animation: scanPulse 1.5s ease-in-out infinite;
        }

        .scan-line:nth-child(2) {
            animation-delay: 0.3s;
        }

        .scan-line:nth-child(3) {
            animation-delay: 0.6s;
        }

        .product-card {
            transform-origin: center;
            transition: all 0.5s ease;
        }

        .product-name {
            animation: fadeInUp 0.6s ease;
        }

        .product-description {
            animation: fadeInUp 0.8s ease;
        }

        .product-details tr {
            animation: slideInRight 0.4s ease;
        }

        .product-details tr:nth-child(1) { animation-delay: 0.1s; }
        .product-details tr:nth-child(2) { animation-delay: 0.2s; }
        .product-details tr:nth-child(3) { animation-delay: 0.3s; }
        .product-details tr:nth-child(4) { animation-delay: 0.4s; }
        .product-details tr:nth-child(5) { animation-delay: 0.5s; }

        .quantity-control {
            animation: bounceIn 0.8s ease;
        }

        .quantity-btn {
            transition: all 0.3s ease;
        }

        .quantity-btn:hover {
            transform: scale(1.2);
        }

        .quantity-badge {
            transition: all 0.3s ease;
            animation: pulse 2s infinite;
        }

        .price-display {
            font-weight: bold;
            color: var(--primary-pink);
            font-size: 1.1em;
        }

        .rotate-icon {
            animation: rotate 2s linear infinite;
        }

        .shake-icon {
            animation: shake 0.5s ease-in-out infinite;
        }

        .float-icon {
            animation: float 3s ease-in-out infinite;
        }

        .error-card {
            animation: shakeCard 0.6s ease;
        }

        .welcome-card {
            animation: welcomePulse 3s ease-in-out infinite;
        }

        .recent-scan-item {
            transition: all 0.3s ease;
            border-left: 4px solid transparent;
        }

        .recent-scan-item:hover {
            border-left-color: var(--primary-pink);
            transform: translateX(5px);
            background-color: var(--light-pink);
        }

        .clear-btn, .retry-btn {
            transition: all 0.3s ease;
        }

        .clear-btn:hover, .retry-btn:hover {
            transform: scale(1.05);
        }

        /* Keyframe Animations */
        @keyframes scannerBeam {
            0%, 100% { opacity: 0; transform: translateY(-50%) scaleX(0); }
            50% { opacity: 1; transform: translateY(-50%) scaleX(1); }
        }

        @keyframes scanPulse {
            0%, 100% { opacity: 0.3; transform: scaleY(1); }
            50% { opacity: 1; transform: scaleY(1.5); }
        }

        @keyframes fadeInUp {
            from { opacity: 0; transform: translateY(20px); }
            to { opacity: 1; transform: translateY(0); }
        }

        @keyframes slideInRight {
            from { opacity: 0; transform: translateX(30px); }
            to { opacity: 1; transform: translateX(0); }
        }

        @keyframes bounceIn {
            0% { transform: scale(0.3); opacity: 0; }
            50% { transform: scale(1.05); }
            70% { transform: scale(0.9); }
            100% { transform: scale(1); opacity: 1; }
        }

        @keyframes rotate {
            from { transform: rotate(0deg); }
            to { transform: rotate(360deg); }
        }

        @keyframes shake {
            0%, 100% { transform: translateX(0); }
            25% { transform: translateX(-5px); }
            75% { transform: translateX(5px); }
        }

        @keyframes float {
            0%, 100% { transform: translateY(0px); }
            50% { transform: translateY(-10px); }
        }

        @keyframes shakeCard {
            0%, 100% { transform: translateX(0); }
            25% { transform: translateX(-10px); }
            75% { transform: translateX(10px); }
        }

        @keyframes welcomePulse {
            0%, 100% { transform: scale(1); }
            50% { transform: scale(1.02); }
        }

        @keyframes pulse {
            0% { transform: scale(1); }
            50% { transform: scale(1.05); }
            100% { transform: scale(1); }
        }

        /* Responsive adjustments */
        @media (max-width: 768px) {
            .quantity-control {
                padding: 1rem !important;
            }
            
            .quantity-btn {
                margin: 0 1rem !important;
            }
        }
    </style>

    <script type="text/javascript">
        function handleEnterKey(e) {
            if (e.keyCode === 13) {
                e.preventDefault();
                document.getElementById('<%= btnSearch.ClientID %>').click();
                return false;
            }
            return true;
        }

        function focusSearch() {
            const input = document.getElementById('<%= txtBarcode.ClientID %>');
            if (input) {
                input.focus();
                input.select();
            }
        }

        function animateProductFound() {
            const productCard = document.querySelector('.product-card');
            if (productCard) {
                productCard.style.animation = 'bounceIn 0.8s ease';
                
                // Add sparkle effect
                createSparkles(productCard);
            }
        }

        function animateQuantityUpdate() {
            const quantityBadge = document.querySelector('.quantity-badge');
            if (quantityBadge) {
                quantityBadge.style.animation = 'none';
                setTimeout(() => {
                    quantityBadge.style.animation = 'pulse 0.6s ease';
                }, 10);
                
                // Add ripple effect
                createRipple(quantityBadge);
            }
        }

        function createSparkles(element) {
            for (let i = 0; i < 6; i++) {
                setTimeout(() => {
                    const sparkle = document.createElement('div');
                    sparkle.className = 'sparkle';
                    sparkle.style.cssText = `
                        position: absolute;
                        width: 6px;
                        height: 6px;
                        background: var(--primary-pink);
                        border-radius: 50%;
                        pointer-events: none;
                        animation: sparkleAnimation 1s ease-out forwards;
                        top: ${Math.random() * element.offsetHeight}px;
                        left: ${Math.random() * element.offsetWidth}px;
                        z-index: 1000;
                    `;
                    
                    element.style.position = 'relative';
                    element.appendChild(sparkle);
                    
                    setTimeout(() => sparkle.remove(), 1000);
                }, i * 100);
            }
        }

        function createRipple(element) {
            const ripple = document.createElement('div');
            const rect = element.getBoundingClientRect();
            const size = Math.max(rect.width, rect.height);
            
            ripple.style.cssText = `
                position: absolute;
                border-radius: 50%;
                background: rgba(233, 30, 99, 0.3);
                transform: scale(0);
                animation: rippleEffect 0.6s linear;
                width: ${size}px;
                height: ${size}px;
                left: ${rect.width / 2 - size / 2}px;
                top: ${rect.height / 2 - size / 2}px;
                pointer-events: none;
                z-index: 1000;
            `;
            
            element.style.position = 'relative';
            element.appendChild(ripple);
            
            setTimeout(() => ripple.remove(), 600);
        }

        function showToast(message, type) {
            const container = document.getElementById('toastContainer');
            const toast = document.createElement('div');
            toast.className = `alert alert-${type} alert-dismissible fade show`;
            toast.style.cssText = 'max-width: 300px; margin-bottom: 10px; animation: slideInRight 0.5s ease;';
            toast.innerHTML = `
                <strong>${type === 'success' ? 'Success!' : type === 'danger' ? 'Error!' : 'Info'}</strong> ${message}
                <button type="button" class="btn-close" onclick="this.parentElement.remove()"></button>
            `;
            container.appendChild(toast);
            
            setTimeout(() => {
                if (toast.parentElement) {
                    toast.style.animation = 'slideOutRight 0.5s ease';
                    setTimeout(() => toast.remove(), 500);
                }
            }, 5000);
        }

        // Auto-focus on search input when page loads
        window.onload = function() {
            focusSearch();
            
            // Add dynamic CSS for animations
            const style = document.createElement('style');
            style.textContent = `
                @keyframes sparkleAnimation {
                    0% { transform: scale(0) rotate(0deg); opacity: 1; }
                    100% { transform: scale(1) rotate(180deg); opacity: 0; }
                }
                
                @keyframes rippleEffect {
                    to { transform: scale(2); opacity: 0; }
                }
                
                @keyframes slideInRight {
                    from { transform: translateX(100%); opacity: 0; }
                    to { transform: translateX(0); opacity: 1; }
                }
                
                @keyframes slideOutRight {
                    from { transform: translateX(0); opacity: 1; }
                    to { transform: translateX(100%); opacity: 0; }
                }
            `;
            document.head.appendChild(style);
        };

        // Clear search input on double-click
        document.addEventListener('DOMContentLoaded', function() {
            const txtBarcode = document.getElementById('<%= txtBarcode.ClientID %>');
            if (txtBarcode) {
                txtBarcode.addEventListener('dblclick', function() {
                    this.value = '';
                    this.focus();
                    
                    // Add clear animation
                    this.style.animation = 'shake 0.5s ease';
                    setTimeout(() => {
                        this.style.animation = '';
                    }, 500);
                });
                
                // Add typing animation effect
                txtBarcode.addEventListener('input', function() {
                    this.style.borderColor = 'var(--primary-pink)';
                    this.style.boxShadow = '0 0 10px rgba(233, 30, 99, 0.3)';
                });
                
                txtBarcode.addEventListener('blur', function() {
                    this.style.borderColor = '';
                    this.style.boxShadow = '';
                });
            }
        });
    </script>
</asp:Content>