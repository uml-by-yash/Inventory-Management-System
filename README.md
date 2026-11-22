# 📦 Inventory Management System

A desktop-based **Inventory Management System** developed using **C#, Windows Forms (WinForms), and Microsoft SQL Server**. This application helps manage products, customers, orders, and inventory-related operations through a user-friendly graphical interface.

---

## 🚀 Project Overview

The Inventory Management System is designed to simplify inventory and business operations. It provides a centralized application for managing product information, customer details, and order records while storing data in a SQL Server database.

This project demonstrates desktop application development, database connectivity, CRUD operations, and event-driven programming using C# and Windows Forms.

## ✨ Features

- 🔐 **User Login** – Authentication system to access the application.
- 📦 **Product Management** – Add, update, delete, and view products.
- 👥 **Customer Management** – Manage customer information and records.
- 🛒 **Order Management** – Create, manage, and view customer orders.
- 📊 **Inventory Management** – Maintain and manage product inventory.
- 🔎 **Data Display** – Display database records in DataGridView.
- 🗄️ **Database Integration** – Store and retrieve data using Microsoft SQL Server.
- 🖥️ **User-Friendly Interface** – Windows Forms-based graphical interface.

## 🛠️ Technologies Used

| Technology | Purpose |
|---|---|
| C# | Application programming language |
| Windows Forms (WinForms) | Desktop graphical user interface |
| .NET Framework | Application development framework |
| Microsoft SQL Server | Database management |
| ADO.NET | Database connectivity and operations |
| Visual Studio Insider | Development environment |

## 📂 Project Modules

### 1. Login Module
- Authenticate users.
- Validate login credentials.
- Restrict unauthorized access.

### 2. Product Module
- Add new products.
- Update product information.
- Delete products.
- View product records.

### 3. Customer Module
- Add customer details.
- Edit customer information.
- Delete customer records.
- View customer data.

### 4. Order Module
- Create new orders.
- Select customers and products.
- Manage order quantities and prices.
- Calculate order totals.
- View existing orders.

## 🗄️ Database

The application uses **Microsoft SQL Server** to store and manage application data.

Database tables may include:
- `tbProduct` – Stores product information.
- `tbCustomer` – Stores customer information.
- `tbOrder` – Stores order information.
- `tbUser` – Stores login credentials, if configured.

The application connects to SQL Server using ADO.NET.

## ⚙️ Installation & Setup

Follow these steps to run the project locally.

### Prerequisites

- Visual Studio
- .NET Framework (compatible with the project)
- Microsoft SQL Server
- SQL Server Management Studio (SSMS)

### 1. Clone the Repository

```bash
git clone https://github.com/uml-by-yash/Inventory-Management-System.git
```

Navigate to the project folder:

```bash
cd Inventory-Management-System
```

### 2. Open the Project

1. Open Visual Studio.
2. Open the downloaded project folder.
3. Open the `.sln` solution file.
4. Restore dependencies if required.

### 3. Configure the Database

1. Open SQL Server Management Studio (SSMS).
2. Connect to your SQL Server instance.
3. Create or restore the project's database.
4. Execute the SQL scripts provided in the repository, if available.
5. Verify that the required tables are created.

### 4. Configure the Connection String

Configure the SQL Server connection string in the project according to your local SQL Server instance.

Example:

```csharp
string connectionString =
    @"Data Source=YOUR_SERVER_NAME;
      Initial Catalog=InventoryDB;
      Integrated Security=True";
```

Replace `YOUR_SERVER_NAME` with your SQL Server instance name and `InventoryDB` with the database name used by the project.

### 5. Run the Application

1. Build the solution in Visual Studio.
2. Resolve any build errors if present.
3. Press `F5` or click **Start**.
4. Log in and start managing your inventory.

## 📸 Screenshots

**🔐 Login Screen**
<p align="center">
  <img width="300" height="500" alt="image" src="https://github.com/user-attachments/assets/46214964-ac43-4bbb-8d25-e5e5a984afdd" />
</p>

**🏠 Dashboard**
<p align="center">
  <img width="1300" height="600" alt="Screenshot 2026-11-22 121040" src="https://github.com/user-attachments/assets/9ca5f541-bd2b-45a0-8884-34873dac66d2" />
</p>

**📦 Product Management**
<p align="center">
  <img width="1923" height="982" alt="Screenshot 2026-11-22 121158" src="https://github.com/user-attachments/assets/c41b716c-9e7d-44c0-b773-2b618a45ed85" />
</p>

**👥 Customer Management**
<p align="center">
  <img width="1923" height="987" alt="Screenshot 2026-11-22 121215" src="https://github.com/user-attachments/assets/9d803e54-0019-47ec-afdf-2e443c2c326e" />
</p>

**📋 Category Management**
<p align="center">
  <img width="1923" height="989" alt="Screenshot 2026-11-22 121227" src="https://github.com/user-attachments/assets/bc9726c0-010a-40e5-a371-8d5d0726e818" />
</p>

**👤 User Management**
<p align="center">
  <img width="1923" height="983" alt="Screenshot 2026-11-22 121242" src="https://github.com/user-attachments/assets/61551aaf-83cd-4668-8eb8-a96ed4391d8b" />
</p>

 **🛒 Order Management**
<p align="center">
  <img width="1917" height="991" alt="Screenshot 2026-11-22 121256" src="https://github.com/user-attachments/assets/36ee99da-2a05-490c-86b4-6d1611ec5059" />
</p>


## 🎯 Learning Objectives

- Building desktop applications using C# and Windows Forms.
- Implementing CRUD operations.
- Connecting applications with Microsoft SQL Server.
- Using ADO.NET for database operations.
- Working with DataGridView.
- Implementing event-driven programming.
- Managing products, customers, and orders in a database-driven application.

## 🔮 Future Improvements

- Inventory stock alerts.
- Sales reports and analytics.
- Export reports to Excel or PDF.
- Improved user authentication and role-based access.
- Enhanced dashboard with charts and statistics.

## 👨‍💻 Author

**Yash Patel**

GitHub: [uml-by-yash](https://github.com/uml-by-yash)

---

⭐ If you find this project interesting, feel free to explore the repository!
