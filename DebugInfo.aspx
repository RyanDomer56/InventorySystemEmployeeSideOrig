<%@ Page Title="Debug Info" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="DebugInfo.aspx.cs" Inherits="InventorySystem.DebugInfo" Async="true" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="row">
        <div class="col-12">
            <div class="card fade-in">
                <div class="card-header" style="background: var(--gradient-pink); color: white;">
                    <h4 class="mb-0">
                        <i class="fas fa-bug"></i> ProductVariant System Debug
                    </h4>
                    <small>Testing ProductVariant Repository & Services</small>
                </div>
                <div class="card-body">
                    
                    <!-- Session Information -->
                    <div class="mb-4">
                        <h5 class="text-primary"><i class="fas fa-user-shield"></i> Session Information</h5>
                        <table class="table table-bordered">
                            <tr>
                                <td><strong>Session ID:</strong></td>
                                <td><asp:Literal ID="litSessionId" runat="server" /></td>
                            </tr>
                            <tr>
                                <td><strong>Is Authenticated:</strong></td>
                                <td><asp:Literal ID="litIsAuth" runat="server" /></td>
                            </tr>
                            <tr>
                                <td><strong>Username:</strong></td>
                                <td><asp:Literal ID="litUsername" runat="server" /></td>
                            </tr>
                            <tr>
                                <td><strong>User Role:</strong></td>
                                <td><asp:Literal ID="litUserRole" runat="server" /></td>
                            </tr>
                            <tr>
                                <td><strong>Login Time:</strong></td>
                                <td><asp:Literal ID="litLoginTime" runat="server" /></td>
                            </tr>
                        </table>
                    </div>

                    <!-- ProductVariant Repository Status -->
                    <div class="mb-4">
                        <h5 class="text-primary"><i class="fas fa-database"></i> ProductVariant Repository Status</h5>
                        <table class="table table-bordered">
                            <tr>
                                <td><strong>Repository Type:</strong></td>
                                <td><asp:Literal ID="litVariantRepo" runat="server" /></td>
                            </tr>
                            <tr>
                                <td><strong>Total ProductVariants:</strong></td>
                                <td><asp:Literal ID="litVariantCount" runat="server" /></td>
                            </tr>
                            <tr>
                                <td><strong>Repository Status:</strong></td>
                                <td><asp:Literal ID="litRepoStatus" runat="server" /></td>
                            </tr>
                        </table>
                    </div>

                    <!-- Test ProductVariants List -->
                    <div class="mb-4">
                        <h5 class="text-primary"><i class="fas fa-boxes"></i> All ProductVariants in System</h5>
                        <div class="table-responsive">
                            <asp:GridView ID="gvVariants" runat="server" CssClass="table table-striped table-hover" 
                                          AutoGenerateColumns="false" EmptyDataText="No product variants found">
                                <Columns>
                                    <asp:BoundField DataField="SKU" HeaderText="SKU" />
                                    <asp:BoundField DataField="VariantName" HeaderText="Product Name" />
                                    <asp:BoundField DataField="Size" HeaderText="Size" />
                                    <asp:BoundField DataField="Color" HeaderText="Color" />
                                    <asp:BoundField DataField="StockQuantity" HeaderText="Stock" />
                                    <asp:BoundField DataField="Price" HeaderText="Price" DataFormatString="{0:C}" />
                                    <asp:BoundField DataField="Location" HeaderText="Location" />
                                    <asp:BoundField DataField="BatchNumber" HeaderText="Batch #" />
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>

                    <!-- Test Search Functionality -->
                    <div class="mb-4">
                        <h5 class="text-primary"><i class="fas fa-search"></i> Test Search Functionality</h5>
                        <div class="row mb-3">
                            <div class="col-md-6">
                                <div class="input-group">
                                    <asp:TextBox ID="txtSearchSKU" runat="server" CssClass="form-control" placeholder="Enter SKU to search (e.g., HS-30ML-001)" />
                                    <asp:Button ID="btnSearchSKU" runat="server" Text="Search by SKU" CssClass="btn btn-primary" OnClick="btnSearchSKU_Click" />
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="input-group">
                                    <asp:TextBox ID="txtSearchBarcode" runat="server" CssClass="form-control" placeholder="Enter Batch Number" />
                                    <asp:Button ID="btnSearchBarcode" runat="server" Text="Search by Batch #" CssClass="btn btn-primary" OnClick="btnSearchBarcode_Click" />
                                </div>
                            </div>
                        </div>
                        <asp:Panel ID="pnlSearchResult" runat="server" Visible="false" CssClass="alert alert-info">
                            <h6>Search Result:</h6>
                            <asp:Literal ID="litSearchResult" runat="server" />
                        </asp:Panel>
                    </div>

                    <!-- Statistics -->
                    <div class="mb-4">
                        <h5 class="text-primary"><i class="fas fa-chart-bar"></i> ProductVariant Statistics</h5>
                        <div class="row">
                            <div class="col-md-3">
                                <div class="card text-center" style="border-left: 4px solid #E91E63;">
                                    <div class="card-body">
                                        <i class="fas fa-cubes fa-2x mb-2" style="color: #E91E63;"></i>
                                        <h6>Total Variants</h6>
                                        <h3><asp:Literal ID="litTotalVariants" runat="server">0</asp:Literal></h3>
                                    </div>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="card text-center" style="border-left: 4px solid #4CAF50;">
                                    <div class="card-body">
                                        <i class="fas fa-check-circle fa-2x mb-2" style="color: #4CAF50;"></i>
                                        <h6>In Stock</h6>
                                        <h3><asp:Literal ID="litInStock" runat="server">0</asp:Literal></h3>
                                    </div>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="card text-center" style="border-left: 4px solid #FF9800;">
                                    <div class="card-body">
                                        <i class="fas fa-exclamation-triangle fa-2x mb-2" style="color: #FF9800;"></i>
                                        <h6>Low Stock</h6>
                                        <h3><asp:Literal ID="litLowStock" runat="server">0</asp:Literal></h3>
                                    </div>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="card text-center" style="border-left: 4px solid #F44336;">
                                    <div class="card-body">
                                        <i class="fas fa-times-circle fa-2x mb-2" style="color: #F44336;"></i>
                                        <h6>Out of Stock</h6>
                                        <h3><asp:Literal ID="litOutOfStock" runat="server">0</asp:Literal></h3>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>

                    <!-- Actions -->
                    <div class="mt-4">
                        <asp:Button ID="btnRefresh" runat="server" Text="?? Refresh Data" CssClass="btn btn-primary" OnClick="btnRefresh_Click" />
                        <asp:Button ID="btnClearSession" runat="server" Text="??? Clear Session" CssClass="btn btn-warning ms-2" OnClick="btnClearSession_Click" />
                        <a href="Login.aspx" class="btn btn-info ms-2">?? Go to Login</a>
                        <a href="Pages/Inventory.aspx" class="btn btn-success ms-2">?? Go to Inventory</a>
                    </div>

                </div>
            </div>
        </div>
    </div>
</asp:Content>