# Inventory Management System - Setup Guide

## Current Status ?
Your ASP.NET Web Forms inventory system is now successfully building and ready to run! The basic structure is complete with:

- ? Modern, responsive UI with Figma-inspired design
- ? Barcode scanner functionality
- ? Clean architecture (Core, Data, Web layers)
- ? In-memory repository working with test data
- ? AJAX communication between frontend and backend
- ? Professional folder structure

## Step 1: Test the Application
1. **Build and Run**: Press F5 or click Start in Visual Studio
2. **Navigate to Inventory**: Go to `Pages/Inventory.aspx`
3. **Test Scanning**: Click the test barcode buttons to see the system working
4. **Verify Features**:
   - Scanner input focus
   - Product lookup
   - Statistics updates
   - Table population

## Step 2: Install MongoDB Packages (Optional - for Production)

### Method 1: Using Package Manager Console (Recommended)
1. Open **Tools ? NuGet Package Manager ? Package Manager Console**
2. Run these commands:
```powershell
Install-Package MongoDB.Driver -Version 2.25.0
Install-Package MongoDB.Bson -Version 2.25.0
```

### Method 2: Using Package Manager UI
1. Right-click on the **InventorySystem** project
2. Select **Manage NuGet Packages**
3. Click **Browse** tab
4. Search for "MongoDB.Driver" and install version 2.25.0
5. Search for "MongoDB.Bson" and install version 2.25.0

## Step 3: Switch to MongoDB (After Package Installation)

Once MongoDB packages are installed, update these files:

### 1. Update Product Model
Add MongoDB attributes back to `InventorySystem.Core/Models/Product.cs`:
```csharp
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

[BsonId]
[BsonRepresentation(BsonType.ObjectId)]
public string Id { get; set; }

[BsonElement("barcode")]
public string Barcode { get; set; }
// ... add other BsonElement attributes
```

### 2. Enable MongoDB Repository
Replace the implementation in `InventorySystem.Data/Repositories/ProductRepository.cs` with the commented code.

### 3. Update Code-Behind
Change in `Pages/Inventory.aspx.cs`:
```csharp
// Change from:
var productRepository = new InMemoryProductRepository();
// To:
var productRepository = new ProductRepository();
```

## Step 4: Production Images Setup

### Download Recommended Images:
1. **Logo/Brand Image**: 40x40px PNG for sidebar logo
2. **Empty State Icon**: 64x64px SVG for empty table state
3. **Product Placeholders**: Various sizes for product images
4. **User Avatar**: Default avatar images

Save images in: `Assets/images/`

### Update Image Paths:
Replace SVG icons with actual images in:
- `Pages/Inventory.aspx` (logo, icons)
- `Assets/css/inventory-main.css` (background images)

## Step 5: Database Configuration

### MongoDB Atlas Setup:
Your connection string is already configured:
```xml
<connectionStrings>
  <add name="MongoDBConnection" connectionString="mongodb+srv://delacruzonesimuspalles_db_user:mokmokxdpapogs19@cluster0.1uursjj.mongodb.net/InventorySystemDB?retryWrites=true&amp;w=majority&amp;appName=Cluster0&amp;tls=true&amp;tlsInsecure=true&amp;connectTimeoutMS=5000&amp;socketTimeoutMS=5000&amp;serverSelectionTimeoutMS=5000" />
</connectionStrings>
```

## Current Project Structure ??
```
InventorySystem/
??? Assets/
?   ??? css/
?   ?   ??? inventory-main.css     ? Modern styling
?   ??? js/
?   ?   ??? inventory-main.js      ? Barcode scanner logic
?   ??? images/                    ?? Add your images here
??? Pages/
?   ??? Inventory.aspx            ? Main UI
?   ??? Inventory.aspx.cs         ? Code-behind with AJAX
?   ??? Inventory.aspx.designer.cs ? Designer file
??? InventorySystem.Core/
?   ??? Models/
?   ?   ??? Product.cs            ? Domain models
?   ??? Interfaces/
?   ?   ??? IProductRepository.cs ? Contracts
?   ??? Services/
?       ??? ProductService.cs     ? Business logic
??? InventorySystem.Data/
?   ??? Repositories/
?   ?   ??? InMemoryProductRepository.cs ? Working now
?   ?   ??? ProductRepository.cs         ?? For MongoDB
?   ??? MongoDbContext.cs               ?? For MongoDB
??? Web.config                          ? Configured
```

## Features Working Now ??

### 1. Barcode Scanner
- USB scanner integration (keyboard emulation)
- Manual barcode entry
- Test buttons for development
- Auto-focus functionality

### 2. Product Management
- Real-time product lookup
- Stock status indicators (In Stock, Low Stock, Out of Stock)
- Product details modal
- CRUD operations ready

### 3. Dashboard
- Statistics cards
- Real-time updates
- Modern animations
- Responsive design

### 4. UI/UX
- Professional sidebar navigation
- Clean, modern design
- Responsive layout
- Loading animations
- Status indicators

## Next Steps ??

1. **Test Current Version**: Run the application and test all features
2. **Install MongoDB Packages**: Follow Step 2 above
3. **Switch to MongoDB**: Follow Step 3 above
4. **Add Custom Images**: Replace SVG icons with your brand images
5. **Deploy**: Configure for production deployment

## Troubleshooting ??

### If Build Fails:
1. Clean Solution (Build ? Clean Solution)
2. Rebuild Solution (Build ? Rebuild Solution)
3. Check all file paths are correct

### If MongoDB Packages Won't Install:
- Use the current InMemoryRepository (fully functional for testing)
- Try installing packages one by one
- Restart Visual Studio after installation

### If Scanner Doesn't Work:
- Test with test buttons first
- Check if input field has focus
- Verify USB scanner is in keyboard emulation mode

## Development Tips ??

1. **Testing**: Use the test barcode buttons for development
2. **Debugging**: Check browser console for JavaScript errors
3. **Database**: Start with InMemoryRepository, switch to MongoDB later
4. **Styling**: Customize CSS variables in `:root` for color themes
5. **Images**: Add your brand images to `Assets/images/`

Your inventory system is ready to use! ??