# SheEssentials Images Folder

This folder contains all images used in the SheEssentials Inventory Management System.

## Recommended Images to Add:

### 1. **Logo & Branding**
- `logo.png` - Main logo (40x40px) for navbar and sidebar
- `logo-large.png` - Large logo (200x100px) for landing page
- `favicon.ico` - Browser favicon (32x32px)

### 2. **Icons**
- `barcode-icon.svg` - Barcode scanner icon
- `product-icon.svg` - Product placeholder icon
- `user-avatar.png` - Default user avatar (64x64px)
- `empty-state.svg` - Empty state illustration (128x128px)

### 3. **Product Images**
- `product-placeholder.png` - Default product image (300x300px)
- `no-image.png` - No image available placeholder (200x200px)

### 4. **Background Images**
- `hero-background.jpg` - Hero section background (1920x1080px)
- `login-background.jpg` - Login page background (1920x1080px)
- `pattern.png` - Subtle background pattern (256x256px, tileable)

## Image Guidelines:

### Formats:
- **PNG** - For logos, icons, and images with transparency
- **JPG** - For photographs and backgrounds
- **SVG** - For scalable icons and graphics

### Optimization:
- Compress all images for web
- Use appropriate dimensions
- Keep file sizes under 500KB for performance

### Naming Convention:
- Use lowercase
- Use hyphens for spaces
- Be descriptive: `product-placeholder.png` not `img1.png`

## Current Usage in Application:

### Landing Page (Default.aspx)
- Logo in navigation
- Hero section floating cards icons
- Feature icons

### Login Page (Login.aspx)
- Logo/brand image
- Background image (optional)

### Dashboard (Dashboard.aspx)
- Product images in grid
- User avatar
- Empty state icons

### Barcode Scanner (BarcodeScanner.aspx)
- Scanner icon
- Product images
- Status icons

### Inventory (Pages/Inventory.aspx)
- Product thumbnails
- Icons for actions
- Empty state illustrations

## How to Add Images:

1. **Copy your images** to this folder
2. **Update image references** in your code:
   ```html
   <img src="~/Assets/images/logo.png" alt="Logo" />
   ```
3. **For CSS backgrounds**:
   ```css
   background-image: url('../images/hero-background.jpg');
   ```

## Free Image Resources:

- **Icons**: FontAwesome (already included), Heroicons, Feather Icons
- **Illustrations**: unDraw, Storyset, DrawKit
- **Stock Photos**: Unsplash, Pexels, Pixabay
- **Patterns**: Subtle Patterns, Hero Patterns

## Pink/Beauty Theme Suggestions:

For your SheEssentials beauty product theme, consider:
- Soft pink gradients
- Elegant beauty product photos
- Minimalist icons in pink/white
- Feminine patterns and textures
- Product showcase images with pink accents

---

**Note**: This folder is currently empty. Add your images here and they'll be accessible via `~/Assets/images/your-image.png` in your ASPX pages.
