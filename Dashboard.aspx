<%@ Page Title="Dashboard" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="InventorySystem.Dashboard" Async="true" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="row">
        <div class="col-12">
            <div class="card fade-in">
                <div class="card-header" style="background: var(--gradient-pink); color: white;">
                    <div class="row align-items-center">
                        <div class="col">
                            <h4 class="mb-0">
                                <i class="fas fa-heart"></i> SheEssentials Inventory Dashboard
                            </h4>
                            <small>Welcome, <asp:Literal ID="litUsername" runat="server"></asp:Literal></small>
                        </div>
                        <div class="col-auto">
                            <asp:Button ID="btnRefresh" runat="server" Text="?? Refresh" CssClass="btn btn-light btn-sm" OnClick="btnRefresh_Click" />
                            <asp:Button ID="btnLogout" runat="server" Text="?? Logout" CssClass="btn btn-outline-light btn-sm ms-2" OnClick="btnLogout_Click" />
                        </div>
                    </div>
                </div>
                <div class="card-body">
                    
                    <!-- Scanner Section -->
                    <div class="row mb-4" data-aos="fade-down">
                        <div class="col-12">
                            <div class="card scanner-card" style="border: 2px dashed var(--primary-pink); background: rgba(252, 228, 236, 0.3);">
                                <div class="card-body">
                                    <div class="row align-items-center">
                                        <div class="col-md-2 text-center">
                                            <i class="fas fa-barcode fa-3x pulse-icon" style="color: var(--primary-pink);"></i>
                                        </div>
                                        <div class="col-md-10">
                                            <h5 class="mb-2"><i class="fas fa-search"></i> Quick Product Scanner</h5>
                                            <div class="input-group input-group-lg">
                                                <span class="input-group-text" style="background: var(--light-pink); border-color: var(--primary-pink);">
                                                    <i class="fas fa-qrcode" style="color: var(--primary-pink);"></i>
                                                </span>
                                                <asp:TextBox ID="txtScanSKU" runat="server" CssClass="form-control" 
                                                            placeholder="?? Scan or type SKU here..." 
                                                            style="border-color: var(--primary-pink); font-size: 1.1rem;"
                                                            onkeypress="return handleScanEnter(event)" />
                                                <asp:Button ID="btnScan" runat="server" Text="?? Scan" CssClass="btn btn-primary" OnClick="btnScan_Click" />
                                            </div>
                                            <small class="text-muted mt-1 d-block">
                                                <i class="fas fa-info-circle"></i> Scan barcode or type SKU to quickly find and manage product stock
                                            </small>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                    
                    <!-- Statistics Cards -->
                    <div class="row mb-4" data-aos="fade-up">
                        <div class="col-md-3">
                            <div class="card text-center stat-card" style="border-left: 4px solid var(--primary-pink);">
                                <div class="card-body">
                                    <i class="fas fa-cubes fa-2x mb-2" style="color: var(--primary-pink);"></i>
                                    <h6>Total Products</h6>
                                    <h3 class="text-primary"><asp:Literal ID="litTotalProducts" runat="server">0</asp:Literal></h3>
                                </div>
                            </div>
                        </div>
                        <div class="col-md-3">
                            <div class="card text-center stat-card" style="border-left: 4px solid #4CAF50;">
                                <div class="card-body">
                                    <i class="fas fa-check-circle fa-2x mb-2" style="color: #4CAF50;"></i>
                                    <h6>In Stock</h6>
                                    <h3 class="text-success"><asp:Literal ID="litInStock" runat="server">0</asp:Literal></h3>
                                </div>
                            </div>
                        </div>
                        <div class="col-md-3">
                            <div class="card text-center stat-card" style="border-left: 4px solid #FF9800;">
                                <div class="card-body">
                                    <i class="fas fa-exclamation-triangle fa-2x mb-2" style="color: #FF9800;"></i>
                                    <h6>Low Stock</h6>
                                    <h3 class="text-warning"><asp:Literal ID="litLowStock" runat="server">0</asp:Literal></h3>
                                </div>
                            </div>
                        </div>
                        <div class="col-md-3">
                            <div class="card text-center stat-card" style="border-left: 4px solid #F44336;">
                                <div class="card-body">
                                    <i class="fas fa-times-circle fa-2x mb-2" style="color: #F44336;"></i>
                                    <h6>Out of Stock</h6>
                                    <h3 class="text-danger"><asp:Literal ID="litOutOfStock" runat="server">0</asp:Literal></h3>
                                </div>
                            </div>
                        </div>
                    </div>

                    <!-- Search and Filter -->
                    <div class="row mb-3" data-aos="fade-right">
                        <div class="col-md-6">
                            <div class="input-group">
                                <span class="input-group-text" style="background: var(--light-pink); border-color: #E1BEE7;">
                                    <i class="fas fa-search" style="color: var(--primary-pink);"></i>
                                </span>
                                <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" placeholder="Search by name or SKU..." />
                                <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn btn-primary" OnClick="btnSearch_Click" />
                            </div>
                        </div>
                        <div class="col-md-3">
                            <asp:DropDownList ID="ddlStatusFilter" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlStatusFilter_SelectedIndexChanged">
                                <asp:ListItem Value="" Text="All Status"></asp:ListItem>
                                <asp:ListItem Value="in-stock" Text="In Stock"></asp:ListItem>
                                <asp:ListItem Value="low-stock" Text="Low Stock"></asp:ListItem>
                                <asp:ListItem Value="out-of-stock" Text="Out of Stock"></asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="col-md-3">
                            <asp:Button ID="btnClearFilters" runat="server" Text="Clear Filters" CssClass="btn btn-outline-secondary w-100" OnClick="btnClearFilters_Click" />
                        </div>
                    </div>

                    <!-- Loading indicator -->
                    <asp:Panel ID="pnlLoading" runat="server" CssClass="text-center py-4" Visible="false">
                        <div class="loading-spinner"></div>
                        <p class="mt-2">Loading products...</p>
                    </asp:Panel>

                    <!-- No data message -->
                    <asp:Panel ID="pnlNoData" runat="server" CssClass="text-center py-5" Visible="false">
                        <i class="fas fa-box-open fa-3x text-muted mb-3"></i>
                        <h5 class="text-muted">No products found</h5>
                        <p class="text-muted">Try adjusting your search criteria or add products to your inventory.</p>
                    </asp:Panel>

                    <!-- Products Grid -->
                    <asp:Panel ID="pnlProductsGrid" runat="server" data-aos="fade-up">
                        <div class="table-responsive">
                            <asp:GridView ID="gvProducts" runat="server" CssClass="table table-striped table-hover" 
                                          AutoGenerateColumns="false" EmptyDataText="No products found" 
                                          OnRowCommand="gvProducts_RowCommand" OnRowDataBound="gvProducts_RowDataBound">
                                <HeaderStyle CssClass="table-header" />
                                <Columns>
                                    <asp:BoundField DataField="SKU" HeaderText="SKU" HeaderStyle-Width="120px" />
                                    <asp:BoundField DataField="VariantName" HeaderText="Product Name" HeaderStyle-Width="250px" />
                                    <asp:BoundField DataField="Size" HeaderText="Size" HeaderStyle-Width="80px" />
                                    <asp:BoundField DataField="Color" HeaderText="Color" HeaderStyle-Width="100px" />
                                    
                                    <asp:TemplateField HeaderText="Stock" HeaderStyle-Width="100px" HeaderStyle-CssClass="text-center">
                                        <ItemTemplate>
                                            <span class="badge <%# GetStockStatusClass(Eval("StockQuantity")) %>">
                                                <%# Eval("StockQuantity") %>
                                            </span>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    
                                    <asp:BoundField DataField="Price" HeaderText="Price" DataFormatString="{0:C}" HeaderStyle-Width="100px" />
                                    <asp:BoundField DataField="Location" HeaderText="Location" HeaderStyle-Width="120px" />
                                    
                                    <asp:TemplateField HeaderText="Actions" HeaderStyle-Width="150px" HeaderStyle-CssClass="text-center">
                                        <ItemTemplate>
                                            <asp:Button ID="btnDetails" runat="server" Text="?? Details" CssClass="btn btn-sm btn-outline-primary" 
                                                       CommandName="ViewDetails" CommandArgument='<%# Eval("Id") %>' />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </asp:Panel>
                </div>
            </div>
        </div>
    </div>

    <!-- Product Details Panel (Sliding from right) -->
    <asp:Panel ID="pnlProductDetails" runat="server" CssClass="product-details-panel" Visible="false">
        <div class="product-details-overlay" onclick="closeDetailsPanel()"></div>
        <div class="product-details-content">
            <div class="details-header" style="background: var(--gradient-pink); color: white; padding: 1.5rem;">
                <div class="d-flex justify-content-between align-items-center">
                    <h5 class="mb-0">
                        <i class="fas fa-info-circle"></i> Product Details
                    </h5>
                    <button type="button" class="btn btn-sm btn-light" onclick="closeDetailsPanel()">
                        <i class="fas fa-times"></i>
                    </button>
                </div>
            </div>
            
            <div class="details-body" style="padding: 2rem;">
                <!-- Product Image -->
                <div class="text-center mb-4">
                    <asp:Image ID="imgProductVariant" runat="server" 
                              CssClass="product-detail-image" 
                              AlternateText="Product Image" 
                              style="max-width: 100%; max-height: 300px; border-radius: 16px; box-shadow: 0 4px 15px rgba(233, 30, 99, 0.2); object-fit: cover;" />
                    <asp:Literal ID="litNoImage" runat="server" Visible="false">
                        <div class="no-image-placeholder" style="width: 100%; height: 300px; background: linear-gradient(135deg, var(--light-pink), var(--soft-pink)); border-radius: 16px; display: flex; align-items: center; justify-content: center; margin-bottom: 1rem;">
                            <div style="text-align: center;">
                                <i class="fas fa-image fa-4x" style="color: var(--primary-pink); opacity: 0.5;"></i>
                                <p class="mt-3 text-muted">No Image Available</p>
                            </div>
                        </div>
                    </asp:Literal>
                </div>
                
                <!-- Product Info -->
                <div class="mb-4">
                    <h4 class="text-primary"><asp:Literal ID="litDetailName" runat="server"></asp:Literal></h4>
                    <p class="text-muted"><asp:Literal ID="litDetailDescription" runat="server"></asp:Literal></p>
                </div>
                
                <!-- Product Information Table -->
                <table class="table table-borderless">
                    <tr>
                        <td class="fw-bold" style="width: 150px;">SKU:</td>
                        <td><asp:Literal ID="litDetailSKU" runat="server"></asp:Literal></td>
                    </tr>
                    <tr>
                        <td class="fw-bold">Size:</td>
                        <td><asp:Literal ID="litDetailSize" runat="server"></asp:Literal></td>
                    </tr>
                    <tr>
                        <td class="fw-bold">Color:</td>
                        <td><asp:Literal ID="litDetailColor" runat="server"></asp:Literal></td>
                    </tr>
                    <tr>
                        <td class="fw-bold">Price:</td>
                        <td class="text-primary" style="font-size: 1.3rem; font-weight: bold;">
                            <asp:Literal ID="litDetailPrice" runat="server"></asp:Literal>
                        </td>
                    </tr>
                    <tr>
                        <td class="fw-bold">Location:</td>
                        <td><asp:Literal ID="litDetailLocation" runat="server"></asp:Literal></td>
                    </tr>
                    <tr>
                        <td class="fw-bold">Batch #:</td>
                        <td><asp:Literal ID="litDetailBatch" runat="server"></asp:Literal></td>
                    </tr>
                    <tr>
                        <td class="fw-bold">Supplier:</td>
                        <td><asp:Literal ID="litDetailSupplier" runat="server"></asp:Literal></td>
                    </tr>
                </table>
                
                <!-- Stock Management Section -->
                <div class="stock-management-section mt-4 p-4" style="background: var(--light-pink); border-radius: 16px;">
                    <h6 class="text-primary fw-bold mb-3">
                        <i class="fas fa-box-open"></i> Stock Management
                    </h6>
                    
                    <div class="d-flex align-items-center justify-content-center gap-3">
                        <!-- Decrease Button -->
                        <asp:Button ID="btnDecreaseStock" runat="server" Text="?" 
                                   CssClass="btn btn-outline-danger btn-lg stock-btn" 
                                   OnClick="btnDecreaseStock_Click" />
                        
                        <!-- Current Stock Display -->
                        <div class="text-center stock-display">
                            <small class="text-muted d-block mb-1">Current Stock</small>
                            <div class="stock-badge">
                                <asp:Literal ID="litDetailStock" runat="server"></asp:Literal>
                            </div>
                        </div>
                        
                        <!-- Increase Button -->
                        <asp:Button ID="btnIncreaseStock" runat="server" Text="?" 
                                   CssClass="btn btn-outline-success btn-lg stock-btn" 
                                   OnClick="btnIncreaseStock_Click" />
                    </div>
                    
                    <div class="text-center mt-3">
                        <small class="text-muted">
                            <i class="fas fa-info-circle"></i> Click arrows to adjust stock quantity
                        </small>
                    </div>
                </div>
                
                <!-- Additional Info -->
                <div class="mt-4">
                    <h6 class="text-primary fw-bold">
                        <i class="fas fa-calendar"></i> Timeline
                    </h6>
                    <table class="table table-sm table-borderless">
                        <tr>
                            <td class="text-muted">Last Stock In:</td>
                            <td><asp:Literal ID="litDetailLastStockIn" runat="server"></asp:Literal></td>
                        </tr>
                        <tr>
                            <td class="text-muted">Last Stock Out:</td>
                            <td><asp:Literal ID="litDetailLastStockOut" runat="server"></asp:Literal></td>
                        </tr>
                    </table>
                </div>
            </div>
        </div>
    </asp:Panel>

    <!-- Hidden field to store selected product ID -->
    <asp:HiddenField ID="hdnSelectedProductId" runat="server" />

    <style>
        /* Scanner Card Animation */
        .scanner-card {
            transition: all 0.3s ease;
        }
        
        .scanner-card:hover {
            transform: translateY(-2px);
            box-shadow: 0 8px 25px rgba(233, 30, 99, 0.2);
        }
        
        .pulse-icon {
            animation: pulse 2s infinite;
        }
        
        @keyframes pulse {
            0%, 100% { transform: scale(1); }
            50% { transform: scale(1.1); }
        }
        
        /* Stat Cards Animation */
        .stat-card {
            transition: all 0.3s ease;
            cursor: pointer;
        }
        
        .stat-card:hover {
            transform: translateY(-5px);
            box-shadow: 0 8px 20px rgba(233, 30, 99, 0.2);
        }
        
        /* Product Image Styling */
        .product-detail-image {
            transition: all 0.3s ease;
            animation: fadeInScale 0.6s ease;
        }
        
        .product-detail-image:hover {
            transform: scale(1.05);
            box-shadow: 0 8px 30px rgba(233, 30, 99, 0.3) !important;
        }
        
        .no-image-placeholder {
            animation: fadeIn 0.5s ease;
        }
        
        @keyframes fadeInScale {
            from {
                opacity: 0;
                transform: scale(0.8);
            }
            to {
                opacity: 1;
                transform: scale(1);
            }
        }
        
        /* Product Details Sliding Panel */
        .product-details-panel {
            position: fixed;
            top: 0;
            right: -600px;
            width: 550px;
            height: 100vh;
            z-index: 9999;
            transition: right 0.4s cubic-bezier(0.4, 0, 0.2, 1);
        }
        
        .product-details-panel.show {
            right: 0;
        }
        
        .product-details-overlay {
            position: fixed;
            top: 0;
            left: 0;
            width: 100%;
            height: 100%;
            background: rgba(0, 0, 0, 0.5);
            opacity: 0;
            visibility: hidden;
            transition: all 0.3s ease;
            z-index: -1;
        }
        
        .product-details-panel.show .product-details-overlay {
            opacity: 1;
            visibility: visible;
        }
        
        .product-details-content {
            position: relative;
            height: 100%;
            background: white;
            box-shadow: -5px 0 25px rgba(0, 0, 0, 0.2);
            overflow-y: auto;
        }
        
        /* Stock Management Buttons */
        .stock-btn {
            width: 60px;
            height: 60px;
            border-radius: 50%;
            font-size: 1.5rem;
            transition: all 0.3s ease;
            border-width: 3px;
        }
        
        .stock-btn:hover {
            transform: scale(1.15);
            box-shadow: 0 5px 15px rgba(0, 0, 0, 0.2);
        }
        
        .stock-btn:active {
            transform: scale(0.95);
        }
        
        .stock-display {
            min-width: 150px;
        }
        
        .stock-badge {
            font-size: 3rem;
            font-weight: bold;
            color: var(--primary-pink);
            animation: fadeInScale 0.5s ease;
        }
        
        @keyframes fadeInScale {
            from {
                opacity: 0;
                transform: scale(0.5);
            }
            to {
                opacity: 1;
                transform: scale(1);
            }
        }
        
        /* Stock Status Badges */
        .badge {
            font-size: 0.9rem;
            padding: 0.5rem 1rem;
        }
        
        /* Table Row Hover */
        .table tbody tr {
            transition: all 0.2s ease;
        }
        
        .table tbody tr:hover {
            background: rgba(252, 228, 236, 0.5);
            transform: scale(1.01);
            cursor: pointer;
        }
        
        /* Loading Spinner */
        .loading-spinner {
            width: 40px;
            height: 40px;
            border: 4px solid rgba(233, 30, 99, 0.2);
            border-radius: 50%;
            border-top-color: #E91E63;
            animation: spin 1s linear infinite;
            margin: 0 auto;
        }
        
        @keyframes spin {
            to { transform: rotate(360deg); }
        }
        
        /* Responsive */
        @media (max-width: 768px) {
            .product-details-panel {
                width: 100%;
                right: -100%;
            }
        }
    </style>

    <script type="text/javascript">
        function handleScanEnter(e) {
            if (e.keyCode === 13) {
                e.preventDefault();
                document.getElementById('<%= btnScan.ClientID %>').click();
                return false;
            }
            return true;
        }
        
        function closeDetailsPanel() {
            const panel = document.querySelector('.product-details-panel');
            if (panel) {
                panel.classList.remove('show');
                // Trigger server-side to hide the panel
                setTimeout(function() {
                    __doPostBack('<%= hdnSelectedProductId.UniqueID %>', 'CLOSE');
                }, 400);
            }
        }
        
        function showDetailsPanel() {
            const panel = document.querySelector('.product-details-panel');
            if (panel) {
                panel.classList.add('show');
            }
        }
        
        // Auto-focus on scan input
        window.addEventListener('DOMContentLoaded', function() {
            const scanInput = document.getElementById('<%= txtScanSKU.ClientID %>');
            if (scanInput) {
                scanInput.focus();
            }
        });
    </script>
</asp:Content>