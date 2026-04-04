# TechMart: E-Commerce Shopping Cart & Checkout Module

An N-Tier ASP.NET Core application demonstrating a fully functional shopping cart and checkout process. This project emphasizes clean architecture, strict separation of concerns, and the implementation of the **Repository Pattern** for all data access.

## Architecture Overview

The solution is built using an **N-Tier Architecture**, divided into four distinct layers to ensure maintainability and scalability:

* **1. Presentation Layer (`TechMart.Presentation`)**
    * ASP.NET Core Web App (MVC / Razor Pages).
    * Handles routing, controllers, views, and user interactions.
    * Utilizes **Bootstrap** for a responsive, clean UI.
* **2. Business Logic Layer (`TechMart.BusinessLogic`)**
    * Contains the core business rules and services (`CartService`, `CheckoutService`).
    * Handles calculations (subtotals, taxes, shipping) and order processing validations.
    * *Strictly interacts with the DataAcess via Dependency Injected Repository Interfaces.*
* **3. Data Access Layer (`TechMart.DataAcess`)**
    * Manages all database operations using **Entity Framework Core** and SQL Server.
    * Implements the **Repository Pattern** (`ProductRepo`, `CartRepo`, `OrderRepo`).
    * Keeps `TechMartDbContext` completely isolated from the Business Logic Layer and Presentation layers.
* **4. Domain Layer (`TechMart.Domain`)**
    * Contains the core entity models (POCOs) shared across all layers: `Product`, `CartItem`, `Order`, and `OrderItem`.

## Key Features

### Cart Module
* **Add to Cart:** Users can add products to their cart from the product listings.
* **Session Management:** Cart persistence is handled via a `CartSessionId` (no user authentication required).
* **Manage Items:** Update quantities, remove specific items, or clear the entire cart.
* **Real-time Subtotals:** Dynamically calculates subtotal based on current cart items.

### Checkout Module
* **Cart Summary:** Review items before finalizing the purchase.
* **Shipping & Tax Calculation:** Automatically calculates final totals including shipping fees and taxes.
* **Order Processing:** Places the order, generates `Order` and `OrderItem` records, and safely reduces product stock.
* **Order Confirmation:** Displays a clear summary of the completed order.

## Tech Stack

* **Framework:** .NET 8 / 9 / 10
* **Web:** ASP.NET Core (MVC / Razor Pages)
* **ORM:** Entity Framework Core
* **Database:** SQL Server
* **Frontend:** HTML5, CSS3, Bootstrap 5
* **Patterns:** N-Tier Architecture, Repository Pattern, Dependency Injection (DI)

## Getting Started

Follow these steps to set up and run the project locally.

### Prerequisites
* [.NET SDK (Version 8, 9, or 10)](https://dotnet.microsoft.com/download)
* [SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) (Express or Developer Edition)
* Visual Studio 2022, Rider, or VS Code

### Installation & Setup

**1. Clone the repository:**
```bash
git clone [https://github.com/yourusername/TechMart.git](https://github.com/yourusername/TechMart.git)
cd TechMart
```
### Screenshots

### Home
<img src="OutputImages/HomeScreen.png" alt="Home View" width="600">

### Empty Cart
<img src="OutputImages/EmptyCart.png" alt="Empty Cart View" width="600">

### Cart
<img src="OutputImages/ProductInCart.png" alt="Cart View" width="600">

### Checkout Module
<img src="OutputImages/Checkout.png" alt="Checkout View" width="600">

### Order Confirmation
<img src="OutputImages/OrderConfirmation.png" alt="Order Confiramtion View" width="600">

