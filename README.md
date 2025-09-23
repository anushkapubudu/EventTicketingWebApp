<<<<<<< Updated upstream
# EventTicketingWebApp
=======
# Event Ticketing Web Application

A online event ticketing platform built with ASP.NET Core that allows event organizers to create and manage events while providing customers with an easy way to discover, book, and purchase tickets for various events.

![Home Page](.screenshots/index.png)
*Main landing page with event listings*

## What is this project?

This is a full-featured event ticketing system designed for three types of users:

### **Admin Users**
- Manage all events, venues, and user accounts
- Generate comprehensive reports and analytics
- Oversee promotional campaigns and discounts
- Monitor system performance and user activity

### **Event Organizers**
- Create and manage their events with detailed information
- Set up multiple ticket types with different pricing tiers
- Track sales and generate event-specific reports
- Manage venue bookings and event logistics

### **Customers**
- Browse and search for events by category, date, or location
- Purchase tickets with secure payment processing
- Manage their bookings and download digital tickets
- Earn and redeem loyalty points for discounts
- Use promotional codes for special offers

## Tech Stack

- **.NET 8.0** - Backend framework
- **ASP.NET Core MVC** - Web application framework
- **Entity Framework Core** - ORM for database operations
- **MS SQL Server** - Database management system
- **Bootstrap** - Frontend UI framework
- **jQuery** - JavaScript library for enhanced user interactions

## 3rd Party Services

- **[PayHere Payment Gateway](https://www.payhere.lk/)** (Sandbox) - Secure payment processing for ticket purchases
- **[MailTrap](https://mailtrap.io/)** (Email Sandbox) - Email delivery service for notifications and confirmations

## Testing Payments

The application uses PayHere sandbox for testing payments. To test the payment functionality:

### Test Card Information
Use the following test card for successful payments:
- **Card Number:** 4916217501611292 (Visa)
- **Name on Card:** Any valid name
- **CVV:** Any 3-digit number
- **Expiry Date:** Any future date

### Testing Instructions
1. Navigate to any event and proceed to checkout
2. Use the test card information above
3. Complete the payment process
4. Verify the booking confirmation

For more test cards and decline scenarios, visit: [PayHere Sandbox Testing Guide](https://support.payhere.lk/sandbox-and-testing)

## Instructions to Setup

### Prerequisites
- Visual Studio 2022 or later
- .NET 8.0 SDK
- SQL Server (LocalDB or full instance)
- Git

### Setup Steps

1. **Clone the repository**
   ```bash
   git clone https://github.com/anushkapubudu/EventTicketingWebApp.git
   ```
   
   ```bash
   cd EventTicketingWebApp
   ```

2. **Open in Visual Studio**
   - Open `EventTicketingWebApp.sln` in Visual Studio 2022
   - Restore NuGet packages if prompted

3. **Configure Database Connection**
   - Update the connection string in `appsettings.json` if needed:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=localhost;Database=EventTicketDB;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True;"
   }
   ```

4. **Enable Seed Data (Optional - Turn on if you need test data)**
   - In `appsettings.json`, set seeding to enabled:
   ```json
   "Seeding": {
     "Enabled": true,
     "SeedAdminUser": true,
     "SeedUsers": true,
     "SeedEventCategories": true,
     "SeedEventVenues": true,
     "SeedEvents": true,
     "SeedTicketTypes": true,
     "SeedPromotionalDiscounts": true,
     "SeedBookings": true,
     "SeedTickets": true,
     "SeedLoyaltyPoints": true
   }
   ```

5. **Run the Application**
   - Press F5 or click "Start Debugging" in Visual Studio
   - The application will automatically create the database and seed initial data
   - Navigate to `https://localhost:7197` in your browser

## Demo Accounts

When seeding is enabled, the following demo accounts are created:

### Admin Account
- **Email:** admin@gmail.com
- **Password:** 123456
- **Role:** System Administrator

### Organizer Demo Account
- **Email:** org@gmail.com | **Password:** 123456

### Customer Demo Account
- **Email:** cus@gmail.com | **Password:** 123456

## Instructions to Set Up Without Seeding

If you prefer not to use the seed data:

1. **Modify Admin User Settings**
   - In `appsettings.json`, update the admin user configuration:
   ```json
   "AdminUser": {
     "Email": "your-admin@email.com",
     "Password": "YourSecurePassword",
     "Username": "admin"
   }
   ```

2. **Create New Accounts**
   - **Admin Account:** Will be created automatically on first run
   - **Organizer Account:** Register through the application's registration page
   - **Customer Account:** Register through the application's registration page

3. **Manual Data Entry**
   - Create event categories, venues, and events through the admin panel
   - Set up ticket types and promotional discounts as needed

## Getting Started

1. Log in with any of the demo accounts above
2. Explore the different user roles and their capabilities
3. Create test events, make bookings, and process payments
4. Check the admin dashboard for comprehensive reporting features

## Features Overview

- **Event Management:** Create, edit, and manage events with rich details
- **Ticket Sales:** Multiple ticket types with dynamic pricing
- **Payment Processing:** Secure payment integration with PayHere
- **User Management:** Role-based access control for different user types
- **Reporting:** Comprehensive analytics and sales reports
- **Loyalty System:** Points-based rewards for customer retention
- **Promotional Campaigns:** Discount codes and special offers
- **Email Notifications:** Automated email confirmations and updates
- **QR Code Tickets:** Digital ticket generation with QR codes
- **PDF Generation:** Downloadable tickets and receipts
>>>>>>> Stashed changes
