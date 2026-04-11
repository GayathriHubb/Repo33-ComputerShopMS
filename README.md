This is a Windows Forms Desktop Application built with C# and SQL Server that manages operations for a computer shop. Here's a comprehensive overview:

Project Overview
Name: Computer Shop Management System (ComputerShopMS) |
Technology Stack: C# (Windows Forms), SQL Server Database |
UI Framework: Guna.UI2.WinForms (modern UI components) |
License: MIT License

Core Features
The application provides a complete management system with the following modules accessible from the main dashboard:

1. Dashboard (UCDashboard)
Central hub displaying key metrics and overview information |
Loads as the default view when users log in
2. Categories Management (UCCategories)
Add, edit, and manage product categories |
View all categories in the system |
Delete categories as needed
3. Brands Management (UCBrands) |
Manage computer hardware brands |
Add new brands to the inventory |
Update and delete brand information |
Search and filter brand listings
4. Products Management (UCProducts) |
Complete product inventory management |
Add new products with details |
Edit existing product information |
Delete products from inventory |
View all products with categorization and brand association 
5. Orders Management (UCOrders) |
Process and manage customer orders |
Track order status and history |
View detailed order information |
Handle order modifications and cancellations
6. Users Management (UCUsers)
Manage system users and accounts |
Add new users to the system |
Edit user roles and permissions |
Delete inactive or unnecessary user accounts

Authentication System
The application includes a complete authentication flow:

Login Form: User authentication with username/password
Registration Form: New user registration |
Forgot Password: Password recovery mechanism |
Load Form: Splash screen/loading form for app initialization

Technical Architecture
Main Components:

Program.cs: Application entry point using Windows Forms |
MainForm.cs: Primary application window with navigation controls |
ComputerShopData.cs: Static data holder for category and brand information |
Database: SQL Server (ComputerShop.mdf) with transaction logs
UI Components:

Navigation buttons for each module with color-coded selection indicators |
User greeting with capitalized username display |
Real-time date/time display |
Logout and exit functionality with confirmation dialogs

Database
The project includes:

ComputerShop.mdf: Main SQL Server database file,
ComputerShop_log.ldf: Database transaction log,
Structured tables for categories, brands, products, orders, and users

Key Functionality Highlights
✅ Modular design with separate User Controls (UC prefixed) for each feature |
✅ Responsive UI with Guna2 framework components |
✅ Data persistence with SQL Server |
✅ User authentication and role management |
✅ Form validation and error handling |
✅ Confirmation dialogs for critical operations |
✅ Clean navigation interface with visual feedback

This is a well-structured inventory and order management system suitable for small to medium-sized computer shops to manage their daily operations, inventory, and customer orders efficiently.
