/**
 * Inventory Management System - Fixed Version with Session Storage
 * Modern barcode scanning and inventory management functionality
 */

console.log('?? Starting Enhanced Product Variants Inventory System...');

class InventoryManager {
    constructor() {
        this.scannerInput = null;
        this.isScanning = false;
        this.stats = { totalScanned: 0, foundItems: 0, lowStockItems: 0, notFoundItems: 0 };
        this.scannedItems = []; // Store scanned items to prevent refresh issues
        this.sessionKey = 'sheessentials_scanned_items';
        console.log('InventoryManager created for Product Variants');
        
        // Load previously scanned items from session storage
        this.loadFromSession();
        
        // Initialize immediately if DOM is ready, otherwise wait
        if (document.readyState === 'loading') {
            document.addEventListener('DOMContentLoaded', () => this.initialize());
        } else {
            this.initialize();
        }
    }

    initialize() {
        console.log('Initializing Product Variants InventoryManager...');
        this.setupElements();
        this.setupEventListeners();
        this.restoreScannedItems(); // Restore items from session storage
        console.log('? Product Variants InventoryManager ready!');
    }

    loadFromSession() {
        try {
            const stored = sessionStorage.getItem(this.sessionKey);
            if (stored) {
                this.scannedItems = JSON.parse(stored);
                console.log('?? Loaded', this.scannedItems.length, 'items from session storage');
            }
        } catch (error) {
            console.warn('?? Failed to load from session storage:', error);
            this.scannedItems = [];
        }
    }

    saveToSession() {
        try {
            sessionStorage.setItem(this.sessionKey, JSON.stringify(this.scannedItems));
            console.log('?? Saved', this.scannedItems.length, 'items to session storage');
        } catch (error) {
            console.warn('?? Failed to save to session storage:', error);
        }
    }

    restoreScannedItems() {
        if (this.scannedItems.length > 0) {
            console.log('?? Restoring', this.scannedItems.length, 'previously scanned items');
            
            const tbody = document.querySelector('.products-table tbody');
            if (tbody) {
                // Clear any existing empty state
                const emptyState = tbody.querySelector('.empty-state');
                if (emptyState) {
                    emptyState.closest('tr').remove();
                }
                
                // Restore each item
                this.scannedItems.forEach(item => {
                    this.addProductVariantToTableDirect(item, item.found, false);
                    this.updateStats(item.found, item.StockQuantity <= item.MinimumStock, false);
                });
                
                console.log('? Restored all scanned items');
            }
        }
    }

    setupElements() {
        this.scannerInput = document.getElementById('barcode-scanner-input');
        if (this.scannerInput) {
            this.scannerInput.focus();
            console.log('?? Scanner input found and focused');
        } else {
            console.error('? Scanner input not found!');
        }
    }

    setupEventListeners() {
        console.log('?? Setting up event listeners...');
        
        // Prevent form submission that causes page refresh
        document.addEventListener('submit', (e) => {
            e.preventDefault();
            console.log('?? Form submission prevented');
        });
        
        // Handle manual input
        if (this.scannerInput) {
            this.scannerInput.addEventListener('keypress', (e) => {
                if (e.key === 'Enter') {
                    e.preventDefault(); // Prevent form submission
                    const sku = this.scannerInput.value.trim();
                    if (sku && !this.isScanning) {
                        this.processSKU(sku);
                        this.scannerInput.value = '';
                    }
                    return false; // Double prevention
                }
            });
            console.log('?? Scanner input listeners added');
        }

        // Handle all click events with delegation
        document.addEventListener('click', (e) => {
            console.log('?? Click detected on:', e.target.className);
            
            // Prevent default for all buttons to avoid page refresh
            if (e.target.tagName === 'BUTTON' || e.target.closest('button')) {
                e.preventDefault();
            }
            
            // Test buttons
            if (e.target.classList.contains('btn-test-barcode')) {
                const sku = e.target.dataset.barcode;
                console.log('?? Test button clicked for SKU:', sku);
                if (sku) {
                    this.processSKU(sku);
                }
                return false;
            }

            // Clear all button
            if (e.target.classList.contains('btn-clear-all')) {
                console.log('??? Clear all clicked');
                this.clearTable();
                return false;
            }

            // Details button
            if (e.target.classList.contains('btn-view-details') || e.target.closest('.btn-view-details')) {
                const button = e.target.classList.contains('btn-view-details') ? e.target : e.target.closest('.btn-view-details');
                const variantId = button.dataset.variantId;
                console.log('??? Details button clicked for variant:', variantId);
                if (variantId) {
                    this.showVariantDetails(variantId);
                }
                return false;
            }

            // Create new button
            if (e.target.classList.contains('btn-create-new') || e.target.closest('.btn-create-new')) {
                const button = e.target.classList.contains('btn-create-new') ? e.target : e.target.closest('.btn-create-new');
                const sku = button.dataset.sku;
                console.log('? Create new button clicked for SKU:', sku);
                if (sku) {
                    this.showCreateNewModal(sku);
                }
                return false;
            }

            // Delete button
            if (e.target.classList.contains('btn-delete-variant') || e.target.closest('.btn-delete-variant')) {
                const button = e.target.classList.contains('btn-delete-variant') ? e.target : e.target.closest('.btn-delete-variant');
                const variantId = button.dataset.variantId;
                const variantName = button.dataset.variantName;
                console.log('??? Delete button clicked for variant:', variantId, variantName);
                if (variantId) {
                    this.deleteVariant(variantId, variantName);
                }
                return false;
            }

            // Remove row button
            if (e.target.classList.contains('btn-remove-row') || e.target.closest('.btn-remove-row')) {
                const button = e.target.classList.contains('btn-remove-row') ? e.target : e.target.closest('.btn-remove-row');
                const row = button.closest('tr');
                console.log('? Remove row button clicked');
                if (row) {
                    this.removeRowFromTable(row);
                }
                return false;
            }

            // Modal close buttons
            if (e.target.classList.contains('modal-close') || e.target.classList.contains('cancel-btn')) {
                console.log('?? Modal close clicked');
                const modal = e.target.closest('.product-modal');
                if (modal) {
                    modal.remove();
                }
                return false;
            }

            // Modal overlay click
            if (e.target.classList.contains('modal-overlay')) {
                console.log('?? Modal overlay clicked');
                e.target.closest('.product-modal').remove();
                return false;
            }
        });

        console.log('? Event listeners setup for Product Variants');
    }

    async processSKU(sku) {
        console.log('=== PROCESSING SKU:', sku, '===');
        
        if (this.isScanning) {
            console.log('? Already scanning, ignoring...');
            return;
        }
        this.isScanning = true;

        try {
            this.showMessage('Searching for SKU...', 'info');

            // Call server to get product variant by SKU
            const response = await this.callServer('GetProductVariantBySKU', { sku: sku });
            console.log('?? Server response:', response);
            
            if (response && response.success) {
                if (response.data) {
                    console.log('? Product Variant found:', response.data);
                    this.addProductVariantToTable(response.data, true);
                    this.updateStats(true, response.data.StockQuantity <= response.data.MinimumStock);
                    this.showMessage(`Found: ${response.data.VariantName}`, 'success');
                } else {
                    console.log('? Product Variant not found');
                    this.addNotFoundToTable(sku);
                    this.updateStats(false, false);
                    this.showMessage(`Product variant "${sku}" not found`, 'warning');
                }
            } else {
                console.error('? Server error:', response ? response.message : 'No response');
                this.showMessage('Server error: ' + (response ? response.message : 'No response'), 'error');
            }
        } catch (error) {
            console.error('?? Network error:', error);
            this.showMessage('Network error: ' + error.message, 'error');
        }

        this.isScanning = false;
        
        // Refocus on input after processing
        setTimeout(() => {
            if (this.scannerInput) {
                this.scannerInput.focus();
            }
        }, 100);
    }

    async callServer(methodName, parameters) {
        console.log(`?? Calling server method: ${methodName}`, parameters);
        
        try {
            const response = await fetch(window.location.href, {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                },
                body: JSON.stringify({
                    methodName: methodName,
                    parameters: parameters
                })
            });

            console.log(`?? HTTP Response Status: ${response.status}`);

            if (!response.ok) {
                throw new Error(`HTTP ${response.status}: ${response.statusText}`);
            }

            const result = await response.json();
            console.log('?? Server response:', result);
            return result;
        } catch (error) {
            console.error('?? Server call failed:', error);
            throw error;
        }
    }

    addProductVariantToTable(variant, found) {
        this.addProductVariantToTableDirect(variant, found, true);
    }

    addProductVariantToTableDirect(variant, found, saveToSession = true) {
        console.log('=== ADDING PRODUCT VARIANT TO TABLE ===', variant);
        
        const tbody = document.querySelector('.products-table tbody');
        if (!tbody) {
            console.error('? Table body not found!');
            return;
        }

        // Remove empty state
        const emptyState = tbody.querySelector('.empty-state');
        if (emptyState) {
            emptyState.closest('tr').remove();
            console.log('??? Empty state removed');
        }

        // Check if this SKU is already in the table
        const existingRow = tbody.querySelector(`tr[data-sku="${variant.SKU}"]`);
        if (existingRow) {
            console.log('?? SKU already in table, highlighting...');
            existingRow.classList.add('highlight');
            setTimeout(() => existingRow.classList.remove('highlight'), 2000);
            return;
        }

        // Store in scanned items to prevent loss on refresh
        if (saveToSession) {
            this.scannedItems.push({...variant, scanTime: new Date(), found: found});
            this.saveToSession();
        }

        // Create row
        const row = document.createElement('tr');
        row.className = 'product-row highlight';
        row.dataset.sku = variant.SKU;
        row.dataset.variantId = variant.Id;
        
        const status = this.getVariantStatus(variant);
        const time = new Date().toLocaleTimeString();
        const price = `$${parseFloat(variant.Price || 0).toFixed(2)}`;

        const actionButtons = found 
            ? `<button class="btn btn-sm btn-secondary btn-view-details" data-variant-id="${variant.Id}" title="View Details">
                   <svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
                       <path d="M1 12s4-8 11-8 11 8 11 8-4 8-11 8-11-8-11-8z"></path>
                       <circle cx="12" cy="12" r="3"></circle>
                   </svg>
               </button>
               <button class="btn btn-sm btn-danger btn-delete-variant" data-variant-id="${variant.Id}" data-variant-name="${variant.VariantName}" title="Delete Variant">
                   <svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
                       <path d="M3 6h18"></path>
                       <path d="M19 6v14c0 1-1 2-2 2H7c-1 0-2-1-2-2V6"></path>
                       <path d="M8 6V4c0-1 1-2 2-2h4c1 0 2 1 2 2v2"></path>
                   </svg>
               </button>`
            : `<button class="btn btn-sm btn-success btn-create-new" data-sku="${variant.SKU}" title="Create New Product">
                   <svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
                       <line x1="12" y1="5" x2="12" y2="19"></line>
                       <line x1="5" y1="12" x2="19" y2="12"></line>
                   </svg>
                   Create
               </button>`;

        row.innerHTML = `
            <td>${this.getStatusBadge(status)}</td>
            <td><span class="barcode">${variant.SKU}</span></td>
            <td><strong>${variant.VariantName}</strong></td>
            <td>${variant.SKU}</td>
            <td>${variant.StockQuantity || 'N/A'}</td>
            <td>${price}</td>
            <td><small>${variant.Size || 'N/A'} | ${variant.Color || 'N/A'} | ${variant.Weight || 0}kg</small></td>
            <td><small>${time}</small></td>
            <td>
                <div class="btn-group">
                    ${actionButtons}
                    <button class="btn btn-sm btn-secondary btn-remove-row" title="Remove from List">
                        <svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
                            <line x1="18" y1="6" x2="6" y2="18"></line>
                            <line x1="6" y1="6" x2="18" y2="18"></line>
                        </svg>
                    </button>
                </div>
            </td>
        `;

        tbody.insertBefore(row, tbody.firstChild);
        console.log('? Product variant row added! Table has', tbody.children.length, 'rows');

        // Animation
        setTimeout(() => row.classList.remove('highlight'), 2000);
    }

    addNotFoundToTable(sku) {
        console.log('=== ADDING NOT FOUND TO TABLE ===', sku);
        
        const notFoundVariant = {
            SKU: sku,
            VariantName: 'Product Not Found',
            StockQuantity: 'N/A',
            Price: 'N/A',
            Size: 'N/A',
            Color: 'N/A',
            Weight: 'N/A'
        };

        this.addProductVariantToTableDirect(notFoundVariant, false, true);
    }

    updateStats(found, isLowStock, saveToSession = true) {
        this.stats.totalScanned++;
        if (found) {
            this.stats.foundItems++;
            if (isLowStock) this.stats.lowStockItems++;
        } else {
            this.stats.notFoundItems++;
        }

        document.getElementById('total-scanned').textContent = this.stats.totalScanned;
        document.getElementById('found-items').textContent = this.stats.foundItems;
        document.getElementById('low-stock-items').textContent = this.stats.lowStockItems;
        document.getElementById('not-found-items').textContent = this.stats.notFoundItems;

        console.log('?? Stats updated:', this.stats);
    }

    removeRowFromTable(row) {
        console.log('? Removing row from table');
        
        if (confirm('Remove this item from the scanned list?\n\n(This will not delete it from the database)')) {
            const sku = row.dataset.sku;
            // Remove from scanned items array and session storage
            this.scannedItems = this.scannedItems.filter(item => item.SKU !== sku);
            this.saveToSession();
            
            row.style.opacity = '0';
            row.style.transform = 'translateX(-100%)';
            
            setTimeout(() => {
                row.remove();
                this.checkForEmptyTable();
            }, 300);
        }
    }

    clearTable() {
        if (confirm('Clear all scanned product variants?')) {
            const tbody = document.querySelector('.products-table tbody');
            if (tbody) {
                this.scannedItems = []; // Clear stored items
                this.saveToSession(); // Clear session storage
                tbody.innerHTML = `
                    <tr><td colspan="9" class="text-center">
                        <div class="empty-state">
                            <div class="empty-state-icon">
                                <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1">
                                    <path d="M9 12l2 2 4-4"/>
                                    <path d="M8 21l13-13"/>
                                    <path d="M8 21l5-5"/>
                                </svg>
                            </div>
                            <h3>No Product Variants Scanned</h3>
                            <p>Start scanning SKUs to see product variants appear here</p>
                        </div>
                    </td></tr>
                `;
                
                this.stats = { totalScanned: 0, foundItems: 0, lowStockItems: 0, notFoundItems: 0 };
                this.updateStats(false, false, false);
                
                console.log('??? Table cleared');
            }
        }
    }

    async showVariantDetails(variantId) {
        console.log('??? Showing details for variant:', variantId);
        
        try {
            this.showMessage('Loading variant details...', 'info');
            
            const response = await this.callServer('GetProductVariantById', { variantId: variantId });
            console.log('?? Details response:', response);
            
            if (response && response.success && response.data) {
                const variant = response.data;
                this.showDetailModal(variant);
                this.showMessage('', 'info'); // Clear loading message
            } else {
                const errorMsg = 'Error loading variant details: ' + (response ? response.message : 'Unknown error');
                console.error('?', errorMsg);
                this.showMessage(errorMsg, 'error');
            }
        } catch (error) {
            const errorMsg = 'Error loading variant details: ' + error.message;
            console.error('?', errorMsg);
            this.showMessage(errorMsg, 'error');
        }
    }

    showDetailModal(variant) {
        console.log('?? Creating detail modal for:', variant.VariantName);
        
        // Remove any existing modals
        document.querySelectorAll('.product-modal').forEach(modal => modal.remove());
        
        // Create and show detailed modal
        const modal = document.createElement('div');
        modal.className = 'product-modal';
        modal.innerHTML = `
            <div class="modal-overlay">
                <div class="modal-content">
                    <div class="modal-header">
                        <h3>Product Variant Details</h3>
                        <button class="modal-close" type="button">&times;</button>
                    </div>
                    <div class="modal-body">
                        <div class="product-details-grid">
                            <div class="detail-item">
                                <label>Variant Name:</label>
                                <span>${variant.VariantName || 'N/A'}</span>
                            </div>
                            <div class="detail-item">
                                <label>SKU:</label>
                                <span>${variant.SKU || 'N/A'}</span>
                            </div>
                            <div class="detail-item">
                                <label>Size:</label>
                                <span>${variant.Size || 'N/A'}</span>
                            </div>
                            <div class="detail-item">
                                <label>Color:</label>
                                <span>${variant.Color || 'N/A'}</span>
                            </div>
                            <div class="detail-item">
                                <label>Price:</label>
                                <span>$${parseFloat(variant.Price || 0).toFixed(2)}</span>
                            </div>
                            <div class="detail-item">
                                <label>Stock Quantity:</label>
                                <span>${variant.StockQuantity || 0}</span>
                            </div>
                            <div class="detail-item">
                                <label>Minimum Stock:</label>
                                <span>${variant.MinimumStock || 0}</span>
                            </div>
                            <div class="detail-item">
                                <label>Weight:</label>
                                <span>${variant.Weight || 0}kg</span>
                            </div>
                            <div class="detail-item full-width">
                                <label>Dimensions:</label>
                                <span>${variant.Dimensions || 'N/A'}</span>
                            </div>
                            <div class="detail-item full-width">
                                <label>Status:</label>
                                <span>${variant.IsActive ? 'Active' : 'Inactive'}</span>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        `;

        document.body.appendChild(modal);
        console.log('? Detail modal created and added to DOM');
    }

    showCreateNewModal(sku) {
        console.log('? Creating new variant modal for SKU:', sku);
        
        // Remove any existing modals
        document.querySelectorAll('.product-modal').forEach(modal => modal.remove());
        
        const modal = document.createElement('div');
        modal.className = 'product-modal';
        modal.innerHTML = `
            <div class="modal-overlay">
                <div class="modal-content">
                    <div class="modal-header">
                        <h3>Create New Product Variant</h3>
                        <button class="modal-close" type="button">&times;</button>
                    </div>
                    <div class="modal-body">
                        <form id="createVariantForm">
                            <div class="form-grid">
                                <div class="form-group">
                                    <label>SKU:</label>
                                    <input type="text" name="sku" value="${sku}" readonly>
                                </div>
                                <div class="form-group">
                                    <label>Variant Name:</label>
                                    <input type="text" name="variantName" required placeholder="e.g., Hydrating Serum - 30ml">
                                </div>
                                <div class="form-group">
                                    <label>Size:</label>
                                    <input type="text" name="size" placeholder="e.g., 30ml">
                                </div>
                                <div class="form-group">
                                    <label>Color:</label>
                                    <input type="text" name="color" placeholder="e.g., Clear">
                                </div>
                                <div class="form-group">
                                    <label>Price:</label>
                                    <input type="number" name="price" step="0.01" min="0" placeholder="0.00">
                                </div>
                                <div class="form-group">
                                    <label>Stock Quantity:</label>
                                    <input type="number" name="stockQuantity" min="0" placeholder="0">
                                </div>
                                <div class="form-group">
                                    <label>Minimum Stock:</label>
                                    <input type="number" name="minimumStock" min="0" value="5">
                                </div>
                                <div class="form-group">
                                    <label>Weight (kg):</label>
                                    <input type="number" name="weight" step="0.01" min="0" placeholder="0.00">
                                </div>
                                <div class="form-group full-width">
                                    <label>Dimensions:</label>
                                    <input type="text" name="dimensions" placeholder="e.g., 3x3x8 cm">
                                </div>
                            </div>
                            <div class="form-actions">
                                <button type="button" class="btn btn-secondary cancel-btn">Cancel</button>
                                <button type="submit" class="btn btn-primary">Create Product</button>
                            </div>
                        </form>
                    </div>
                </div>
            </div>
        `;

        document.body.appendChild(modal);
        console.log('? Create modal added to DOM');

        // Handle form submission
        const form = modal.querySelector('#createVariantForm');
        form.addEventListener('submit', async (e) => {
            e.preventDefault();
            console.log('?? Create form submitted');
            await this.createNewVariant(new FormData(e.target));
            modal.remove();
        });
    }

    async createNewVariant(formData) {
        console.log('?? Creating new variant...');
        
        try {
            const parameters = {};
            for (let [key, value] of formData.entries()) {
                parameters[key] = value;
            }
            
            console.log('?? Form data:', parameters);

            this.showMessage('Creating product variant...', 'info');
            const response = await this.callServer('CreateProductVariant', parameters);
            
            if (response && response.success) {
                console.log('? Variant created successfully:', response.data);
                this.showMessage('Product variant created successfully!', 'success');
                
                // Update the not-found row with the new variant
                const sku = parameters.sku;
                const row = document.querySelector(`tr[data-sku="${sku}"]`);
                if (row) {
                    row.remove();
                }
                
                // Remove the not-found item from scanned items
                this.scannedItems = this.scannedItems.filter(item => item.SKU !== sku);
                
                // Add the new variant to the table and scanned items
                this.addProductVariantToTable(response.data, true);
                this.updateStats(true, response.data.StockQuantity <= response.data.MinimumStock);
            } else {
                const errorMsg = 'Error creating product variant: ' + (response ? response.message : 'Unknown error');
                console.error('?', errorMsg);
                this.showMessage(errorMsg, 'error');
            }
        } catch (error) {
            const errorMsg = 'Error creating product variant: ' + error.message;
            console.error('?', errorMsg);
            this.showMessage(errorMsg, 'error');
        }
    }

    async deleteVariant(variantId, variantName) {
        console.log('??? Delete requested for:', variantId, variantName);
        
        if (confirm(`Are you sure you want to delete "${variantName}"?\n\nThis action cannot be undone and will permanently remove this product variant from the database.`)) {
            try {
                this.showMessage('Deleting product variant...', 'info');
                const response = await this.callServer('DeleteProductVariant', { variantId: variantId });
                
                if (response && response.success) {
                    console.log('? Variant deleted successfully');
                    this.showMessage('Product variant deleted successfully!', 'success');
                    
                    // Remove the row from the table
                    const row = document.querySelector(`tr[data-variant-id="${variantId}"]`);
                    if (row) {
                        const sku = row.dataset.sku;
                        // Remove from scanned items
                        this.scannedItems = this.scannedItems.filter(item => item.SKU !== sku);
                        this.saveToSession();
                        
                        row.remove();
                        this.checkForEmptyTable();
                    }
                } else {
                    const errorMsg = 'Error deleting product variant: ' + (response ? response.message : 'Unknown error');
                    console.error('?', errorMsg);
                    this.showMessage(errorMsg, 'error');
                }
            } catch (error) {
                const errorMsg = 'Error deleting product variant: ' + error.message;
                console.error('?', errorMsg);
                this.showMessage(errorMsg, 'error');
            }
        }
    }

    getVariantStatus(variant) {
        if (!variant.IsActive) return 'inactive';
        if (variant.StockQuantity === 0) return 'out-of-stock';
        if (variant.StockQuantity <= variant.MinimumStock) return 'low-stock';
        return 'in-stock';
    }

    getStatusBadge(status) {
        const badges = {
            'in-stock': '<span class="status-indicator status-in-stock"><span class="status-dot"></span>In Stock</span>',
            'low-stock': '<span class="status-indicator status-low-stock"><span class="status-dot"></span>Low Stock</span>',
            'out-of-stock': '<span class="status-indicator status-out-of-stock"><span class="status-dot"></span>Out of Stock</span>',
            'inactive': '<span class="status-indicator status-out-of-stock"><span class="status-dot"></span>Inactive</span>',
            'not-found': '<span class="status-indicator status-out-of-stock"><span class="status-dot"></span>Not Found</span>'
        };
        return badges[status] || badges['not-found'];
    }

    showMessage(text, type) {
        if (!text) return;
        
        // Remove old alerts
        document.querySelectorAll('.alert').forEach(alert => alert.remove());

        const alert = document.createElement('div');
        alert.className = `alert ${type}`;
        alert.textContent = text;

        const scanner = document.querySelector('.scanner-section');
        if (scanner) {
            scanner.parentNode.insertBefore(alert, scanner.nextSibling);
            setTimeout(() => alert.remove(), 4000);
        }
    }

    checkForEmptyTable() {
        const tbody = document.querySelector('.products-table tbody');
        if (tbody && tbody.children.length === 0) {
            tbody.innerHTML = `
                <tr><td colspan="9" class="text-center">
                    <div class="empty-state">
                        <div class="empty-state-icon">
                            <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1">
                                <path d="M9 12l2 2 4-4"/>
                                <path d="M8 21l13-13"/>
                                <path d="M8 21l5-5"/>
                            </svg>
                        </div>
                        <h3>No Product Variants Scanned</h3>
                        <p>Start scanning SKUs to see product variants appear here</p>
                    </div>
                </td></tr>
            `;
        }
    }
}

// Initialize when DOM is ready
let inventoryManager;

function initializeSystem() {
    console.log('?? Initializing inventory system...');
    inventoryManager = new InventoryManager();
    window.inventoryManager = inventoryManager; // Make it globally available
    console.log('? System initialized!');
}

// Multiple initialization attempts to ensure it works
if (document.readyState === 'loading') {
    document.addEventListener('DOMContentLoaded', initializeSystem);
} else {
    initializeSystem();
}

// Fallback initialization
setTimeout(() => {
    if (!window.inventoryManager) {
        console.log('?? Fallback initialization...');
        initializeSystem();
    }
}, 1000);

console.log('?? Enhanced Product Variants System script loaded!');