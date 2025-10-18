<%@ Page Title="Initialize Database" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="InitializeData.aspx.cs" Inherits="InventorySystem.InitializeData" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="row justify-content-center">
        <div class="col-md-8">
            <div class="card fade-in">
                <div class="card-header" style="background: var(--gradient-pink); color: white;">
                    <h4 class="mb-0">
                        <i class="fas fa-database"></i> Database Initialization
                    </h4>
                    <small>Initialize your SheEssentials inventory with sample data</small>
                </div>
                <div class="card-body">
                    <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="mb-3">
                        <asp:Literal ID="litMessage" runat="server"></asp:Literal>
                    </asp:Panel>
                    
                    <div class="row">
                        <div class="col-md-6">
                            <div class="card" style="border-left: 4px solid var(--primary-pink);">
                                <div class="card-body">
                                    <h6 class="card-title">
                                        <i class="fas fa-sparkles"></i> Sample Beauty Products
                                    </h6>
                                    <p class="card-text">Add sample SheEssentials beauty products to your database for testing.</p>
                                    <asp:Button ID="btnInitializeSampleData" runat="server" Text="Add Sample Products" 
                                               CssClass="btn btn-primary" OnClick="btnInitializeSampleData_Click" />
                                </div>
                            </div>
                        </div>
                        
                        <div class="col-md-6">
                            <div class="card" style="border-left: 4px solid #dc3545;">
                                <div class="card-body">
                                    <h6 class="card-title">
                                        <i class="fas fa-trash"></i> Clear Database
                                    </h6>
                                    <p class="card-text">Remove all products from the database. Use with caution!</p>
                                    <asp:Button ID="btnClearDatabase" runat="server" Text="Clear All Data" 
                                               CssClass="btn btn-danger" OnClick="btnClearDatabase_Click" 
                                               OnClientClick="return confirm('Are you sure you want to delete all products? This action cannot be undone.');" />
                                </div>
                            </div>
                        </div>
                    </div>
                    
                    <div class="row mt-4">
                        <div class="col-12">
                            <div class="card" style="border-left: 4px solid #28a745;">
                                <div class="card-body">
                                    <h6 class="card-title">
                                        <i class="fas fa-info-circle"></i> Database Status
                                    </h6>
                                    <asp:Panel ID="pnlDatabaseStatus" runat="server">
                                        <p>Current products in database: <strong><asp:Literal ID="litProductCount" runat="server">Loading...</asp:Literal></strong></p>
                                        <asp:Button ID="btnRefreshStatus" runat="server" Text="Refresh Status" 
                                                   CssClass="btn btn-outline-success btn-sm" OnClick="btnRefreshStatus_Click" />
                                    </asp:Panel>
                                </div>
                            </div>
                        </div>
                    </div>
                    
                    <div class="row mt-4">
                        <div class="col-12">
                            <div class="alert alert-info">
                                <h6><i class="fas fa-lightbulb"></i> Sample Data Includes:</h6>
                                <ul class="mb-0">
                                    <li>Skincare products (cleansers, moisturizers, serums)</li>
                                    <li>Makeup items (lipsticks, foundations, mascaras)</li>
                                    <li>Hair care products (shampoos, conditioners)</li>
                                    <li>Beauty tools and accessories</li>
                                    <li>Each product has SKU, barcode, pricing, and inventory levels</li>
                                </ul>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>