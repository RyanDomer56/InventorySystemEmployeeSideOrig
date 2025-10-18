<%@ Page Title="Inventory Scanner" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Inventory.aspx.cs" Inherits="InventorySystem.Pages.Inventory" Async="true" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    
    <!-- Simplified Inventory System CSS -->
    <style>
        :root {
            --primary-color: #6366f1;
            --secondary-color: #e0e7ff;
            --success-color: #10b981;
            --warning-color: #f59e0b;
            --error-color: #ef4444;
            --info-color: #3b82f6;
            --text-primary: #111827;
            --text-secondary: #6b7280;
            --text-muted: #9ca3af;
            --bg-primary: #ffffff;
            --bg-secondary: #f9fafb;
            --border-color: #e5e7eb;
            --border-radius: 12px;
            --shadow-md: 0 4px 6px -1px rgba(0, 0, 0, 0.1), 0 2px 4px -1px rgba(0, 0, 0, 0.06);
        }
        
        .main-content {
            padding: 2rem;
            max-width: 1200px;
            margin: 0 auto;
        }
        
        .scanner-section {
            background: var(--bg-primary);
            border-radius: var(--border-radius);
            padding: 2rem;
            box-shadow: var(--shadow-md);
            margin-bottom: 2rem;
            text-align: center;
        }
        
        .scanner-title {
            font-size: 1.75rem;
            font-weight: 700;
            margin-bottom: 1rem;
        }
        
        .scanner-subtitle {
            color: var(--text-secondary);
            margin-bottom: 1.5rem;
        }
        
        .scanner-input {
            width: 100%;
            padding: 1rem;
            font-size: 1.25rem;
            border: 2px solid var(--border-color);
            border-radius: var(--border-radius);
            text-align: center;
        }
        
        .scanner-input:focus {
            outline: none;
            border-color: var(--primary-color);
        }
        
        .products-section {
            background: var(--bg-primary);
            border-radius: var(--border-radius);
            box-shadow: var(--shadow-md);
            overflow: hidden;
        }
        
        .section-header {
            padding: 1.5rem;
            border-bottom: 1px solid var(--border-color);
        }
        
        .section-title {
            font-size: 1.5rem;
            font-weight: 700;
        }
        
        .products-table {
            width: 100%;
            border-collapse: collapse;
        }
        
        .products-table th,
        .products-table td {
            padding: 1rem;
            text-align: left;
            border-bottom: 1px solid var(--border-color);
        }
        
        .products-table th {
            background: var(--bg-secondary);
            font-weight: 600;
            color: var(--text-secondary);
        }
        
        .status-indicator {
            display: inline-flex;
            align-items: center;
            gap: 0.5rem;
            padding: 0.25rem 0.5rem;
            border-radius: 9999px;
            font-size: 0.75rem;
            font-weight: 600;
        }
        
        .status-dot {
            width: 8px;
            height: 8px;
            border-radius: 50%;
        }
        
        .status-in-stock { background: rgba(16, 185, 129, 0.1); color: var(--success-color); }
        .status-in-stock .status-dot { background: var(--success-color); }
        .status-low-stock { background: rgba(245, 158, 11, 0.1); color: var(--warning-color); }
        .status-low-stock .status-dot { background: var(--warning-color); }
        .status-out-of-stock { background: rgba(239, 68, 68, 0.1); color: var(--error-color); }
        .status-out-of-stock .status-dot { background: var(--error-color); }
        
        .btn-group { display: flex; gap: 4px; }
        .btn { padding: 0.5rem 1rem; border-radius: 8px; font-weight: 600; border: none; cursor: pointer; }
        .btn-secondary { background: #e5e7eb; color: #374151; }
        .btn-warning { background: var(--warning-color); color: white; }
        
        .product-modal { position: fixed; top: 0; left: 0; right: 0; bottom: 0; z-index: 2000; display: flex; align-items: center; justify-content: center; }
        .modal-overlay { position: absolute; top: 0; left: 0; right: 0; bottom: 0; background: rgba(0, 0, 0, 0.5); }
        .modal-content { background: white; border-radius: 12px; max-width: 600px; width: 90%; position: relative; }
        .modal-header { padding: 1.5rem; border-bottom: 1px solid #e5e7eb; }
        .modal-header h3 { margin: 0; font-size: 1.25rem; }
        .modal-body { padding: 1.5rem; }
        .form-actions { margin-top: 1.5rem; padding-top: 1.5rem; border-top: 1px solid #e5e7eb; display: flex; justify-content: flex-end; gap: 0.75rem; }
        .hidden { display: none; }
    </style>
    
    <div class="main-content">
        <!-- Scanner Section -->
        <section class="scanner-section">
            <h2 class="scanner-title">SKU Scanner</h2>
            <p class="scanner-subtitle">Scan a product SKU to view its details and update stock.</p>
            <div class="scanner-input-group">
                <input type="text" id="barcode-scanner-input" class="scanner-input" placeholder="Scan SKU and press Enter..." autocomplete="off" autofocus />
            </div>
        </section>

        <!-- Scanned Products Table -->
        <div class="products-section">
            <div class="section-header">
                <h3 class="section-title">Scanned Products</h3>
            </div>
            <div class="table-container">
                <table class="products-table">
                    <thead>
                        <tr>
                            <th>Status</th>
                            <th>SKU</th>
                            <th>Variant Name</th>
                            <th>Stock Qty</th>
                            <th>Price</th>
                            <th>Details</th>
                            <th>Actions</th>
                        </tr>
                    </thead>
                    <tbody>
                        <!-- Rows will be added dynamically -->
                    </tbody>
                </table>
            </div>
        </div>
    </div>

    <script type="text/javascript">
        document.addEventListener('DOMContentLoaded', () => {
            const scannerInput = document.getElementById('barcode-scanner-input');
            const tableBody = document.querySelector('.products-table tbody');

            scannerInput.addEventListener('keypress', async (e) => {
                if (e.key === 'Enter') {
                    const sku = scannerInput.value.trim();
                    if (sku) {
                        const response = await callServer('GetProductVariantBySKU', { sku });
                        if (response && response.success && response.data) {
                            addProductToTable(response.data);
                        } else {
                            alert(`Product with SKU "${sku}" not found.`);
                        }
                        scannerInput.value = '';
                    }
                }
            });

            function addProductToTable(variant) {
                // Prevent duplicate rows
                if (document.querySelector(`tr[data-sku="${variant.SKU}"]`)) return;

                const status = getVariantStatus(variant);
                const row = document.createElement('tr');
                row.dataset.sku = variant.SKU;
                row.dataset.variantId = variant.Id;

                row.innerHTML = `
                    <td><span class="status-indicator ${status.class}">${status.text}</span></td>
                    <td>${variant.SKU}</td>
                    <td>${variant.VariantName}</td>
                    <td>${variant.StockQuantity}</td>
                    <td>$${parseFloat(variant.Price || 0).toFixed(2)}</td>
                    <td>
                        <small>
                            📍 ${variant.Location || 'N/A'}<br/>
                            📅 ${variant.ExpirationDate ? new Date(variant.ExpirationDate).toLocaleDateString() : 'N/A'}
                        </small>
                    </td>
                    <td>
                        <div class="btn-group">
                            <button class="btn btn-secondary btn-view-details">Details</button>
                            <button class="btn btn-warning btn-update-stock">Update Stock</button>
                        </div>
                    </td>
                `;
                tableBody.prepend(row);
            }

            document.addEventListener('click', async (e) => {
                const variantId = e.target.closest('tr')?.dataset.variantId;
                if (!variantId) return;

                if (e.target.classList.contains('btn-view-details')) {
                    const response = await callServer('GetProductVariantById', { variantId });
                    if (response?.success) showModal('Product Details', getDetailsHtml(response.data));
                }

                if (e.target.classList.contains('btn-update-stock')) {
                    const response = await callServer('GetProductVariantById', { variantId });
                    if (response?.success) showModal('Update Stock', getUpdateStockHtml(response.data), () => setupStockUpdate(variantId));
                }
            });

            function getVariantStatus(variant) {
                if (variant.StockQuantity === 0) return { text: 'Out of Stock', class: 'status-out-of-stock' };
                if (variant.StockQuantity <= variant.MinimumStock) return { text: 'Low Stock', class: 'status-low-stock' };
                return { text: 'In Stock', class: 'status-in-stock' };
            }

            function getDetailsHtml(variant) {
                return `
                    <p><strong>Name:</strong> ${variant.VariantName}</p>
                    <p><strong>SKU:</strong> ${variant.SKU}</p>
                    <p><strong>Location:</strong> ${variant.Location}</p>
                    <p><strong>Expiration:</strong> ${variant.ExpirationDate ? new Date(variant.ExpirationDate).toLocaleDateString() : 'N/A'}</p>
                `;
            }

            function getUpdateStockHtml(variant) {
                return `
                    <p><strong>Product:</strong> ${variant.VariantName}</p>
                    <p><strong>Current Stock:</strong> ${variant.StockQuantity}</p>
                    <label for="newStockQuantity">New Stock Quantity:</label>
                    <input type="number" id="newStockQuantity" class="scanner-input" value="${variant.StockQuantity}" />
                `;
            }

            function setupStockUpdate(variantId) {
                const saveBtn = document.getElementById('modalSaveBtn');
                saveBtn.style.display = 'inline-block';
                saveBtn.onclick = async () => {
                    const newQuantity = document.getElementById('newStockQuantity').value;
                    const response = await callServer('UpdateStockQuantity', { variantId, quantity: parseInt(newQuantity) });
                    if (response?.success) {
                        // Update UI
                        const row = document.querySelector(`tr[data-variant-id="${variantId}"]`);
                        if(row) row.cells[3].textContent = newQuantity;
                        closeModal();
                    } else {
                        alert('Failed to update stock.');
                    }
                };
            }

            function showModal(title, content, callback) {
                closeModal(); // Close any existing modal
                const modal = document.createElement('div');
                modal.className = 'product-modal';
                modal.id = 'active-modal';
                modal.innerHTML = `
                    <div class="modal-overlay"></div>
                    <div class="modal-content">
                        <div class="modal-header"><h3>${title}</h3></div>
                        <div class="modal-body">${content}</div>
                        <div class="form-actions">
                            <button class="btn btn-secondary" id="modalCloseBtn">Close</button>
                            <button class="btn btn-primary" id="modalSaveBtn" style="display:none;">Save</button>
                        </div>
                    </div>
                `;
                document.body.appendChild(modal);
                document.getElementById('modalCloseBtn').onclick = closeModal;
                modal.querySelector('.modal-overlay').onclick = closeModal;
                if (callback) callback();
            }

            function closeModal() {
                const modal = document.getElementById('active-modal');
                if (modal) modal.remove();
            }

            async function callServer(methodName, parameters) {
                const response = await fetch(window.location.href, {
                    method: 'POST',
                    headers: { 'Content-Type': 'application/json' },
                    body: JSON.stringify({ methodName, parameters })
                });
                return response.json();
            }
        });
    </script>
</asp:Content>