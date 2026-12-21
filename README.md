
# Supply Chain Shipment Tracking and Exception Manager

## 1. Project Overview

The **Supply Chain Shipment Tracking and Exception Manager** is a database-backed, menu-driven console application developed using C# and .NET.

The application manages the shipment lifecycle of a logistics company, starting from customer order registration and continuing through shipment creation, carrier assignment, hub scanning, delivery confirmation and exception resolution.

It provides a structured way to monitor shipment progress, calculate freight charges, identify delayed shipments and generate operational reports.

The main objective is to improve shipment visibility, maintain operational consistency and support timely handling of delivery exceptions.

## 2. Objectives

- Manage customer and order information.
- Create shipments and associate multiple orders with shipments.
- Assign suitable carriers to shipments.
- Track shipment movement through hub scan events.
- Calculate freight charges based on weight slabs.
- Identify overdue shipments and generate exception cases.
- Resolve exception cases and maintain their status.
- Generate reports for carrier performance, transit time and exception cases.
- Maintain data integrity through database constraints and transactions.

## 3. Technology Stack

| Component | Technology |
|---|---|
| Programming Language | C# |
| Framework | .NET 10 |
| Application Type | Console Application |
| Database | Microsoft SQL Server |
| Database Connectivity | ADO.NET |
| SQL Provider | Microsoft.Data.SqlClient |
| Configuration | appsettings.json |
| Dependency Injection | Microsoft.Extensions.DependencyInjection |
| Testing Framework | NUnit |
| Mocking Framework | Moq |

## 4. Functional Modules

### 4.1 Customer Management
- Add and manage customer details.
- Retrieve customer information.
- Maintain customer records for order processing.

### 4.2 Carrier Management
- Maintain carrier information.
- Retrieve available carriers.
- Support carrier assignment based on shipment requirements.

### 4.3 Hub Management
- Maintain hub information.
- Retrieve hub details for shipment routing.
- Support shipment movement between hubs.

### 4.4 Order Management
- Create and manage customer orders.
- Store order weight and fragile-item information.
- Calculate freight charges based on predefined weight slabs.

### 4.5 Shipment Management
- Create shipments.
- Associate orders with shipments through a junction table.
- Assign appropriate carriers.
- Maintain shipment status and expected delivery information.

### 4.6 Scan Event Management
- Record shipment movement at hubs.
- Maintain scan event history.
- Update shipment status based on valid scan progression.
- Support delivery confirmation.

### 4.7 Exception Management
- Identify shipments that exceed their expected delivery time.
- Automatically create exception cases for overdue shipments.
- View existing exception cases.
- Resolve exceptions and update their status.

### 4.8 Reports
The application provides operational reports:

1. Carrier Delivery Performance – Displays delivery performance for carriers.
2. Average Transit Time by Route – Displays the average shipment transit time between routes.
3. Exception Cases by Type – Displays exception cases grouped by their type.
4. Shipment Tracking – Displays shipment tracking information.

## 5. Business Rules

The following business rules are implemented to maintain consistency and prevent invalid operations.

1. **Valid Scan Sequence:** Shipment scans must follow the required shipment progression. Invalid scan transitions are rejected.

2. **Automatic Delay Exception:** When a shipment is more than 24 hours past its expected delivery time, an exception case is generated.

3. **Fragile Goods Suitability:** Fragile orders can only be assigned to carriers certified to handle fragile goods.

4. **Delivered Shipment Protection:** Once a shipment reaches Delivered status, further shipment modifications are not permitted.

5. **Freight Calculation:** Freight charges are calculated using predefined weight slabs.

6. **Order-Shipment Relationship:** Multiple orders can be associated with a shipment using a junction table.

## 6. Application Workflow

The application follows this end-to-end process:

1. Register customer details.
2. Create customer orders with weight and fragile-item information.
3. Calculate the applicable freight charges.
4. Create a shipment.
5. Associate one or more orders with the shipment.
6. Assign a suitable carrier.
7. Record shipment movement through hub scan events.
8. Update shipment status based on scan progression.
9. Confirm successful delivery.
10. Detect overdue shipments and create exception cases.
11. Review and resolve exception cases.
12. Generate operational reports.

## 7. Database Design

The application uses Microsoft SQL Server with a relational database named `SupplyChainDB`.

The database contains the following major entities:

- Customer
- Order
- Shipment
- Carrier
- Hub
- ShipmentOrder (junction table)
- ScanEvent
- ExceptionCase

### Database Features

- Primary key and foreign key relationships.
- Appropriate UNIQUE and NOT NULL constraints.
- Normalised relational database structure.
- Many-to-many relationship between orders and shipments.
- One-to-many relationships between related entities.
- SQL views for operational reporting.
- Database transactions with commit and rollback support.
- Sample data for application demonstration.

### Reports and SQL Views

The application uses the following reporting views:

- `vw_AverageTransitTimeByRoute`
- `vw_CarrierDeliveryPerformance`
- `vw_ExceptionCasesByType`
- `vw_ShipmentTracking`

## 8. Project Architecture

The application follows a layered architecture to separate responsibilities and improve maintainability.

| Layer | Responsibility |
|---|---|
| Entity | Contains domain models and their properties. |
| DAO | Contains database access contracts and implementations. |
| Services | Handles business logic and application rules. |
| Exceptions | Contains custom exception handling. |
| Util | Manages database connection and configuration. |
| Main | Provides the interactive console menu. |
| Tests | Contains unit tests for application functionality. |

### Design Principles

- **Encapsulation:** Entity classes encapsulate data using properties.
- **Abstraction:** Interfaces define contracts for data access and services.
- **Inheritance:** Used where appropriate to share common behaviour.
- **Polymorphism:** Interface-based implementations allow interchangeable components.
- **Separation of Concerns:** Database operations, business logic and user interaction are maintained in separate layers.
- **Dependency Injection:** Dependencies are registered and provided through the .NET dependency injection container.

## 9. Prerequisites

Make sure the following are installed:

- .NET 10 SDK
- Microsoft SQL Server
- SQL Server Management Studio (SSMS) or an equivalent SQL client
- Visual Studio 2026 or Visual Studio Code

## 10. Configuration

Update the database connection string in `appsettings.json` according to your SQL Server configuration.

Example:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER;Database=SupplyChainDB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

Replace `YOUR_SERVER` with your SQL Server instance name.

## 11. Database Setup

1. Open SQL Server Management Studio.
2. Connect to your SQL Server instance.
3. Create the database named `SupplyChainDB` if it does not already exist.
4. Execute the project SQL scripts in the required order:
   - Table creation scripts.
   - Sample data insertion scripts.
   - View and reporting scripts.
5. Verify that the database tables and sample records have been created successfully.

## 12. Running the Application

Open a terminal in the project directory.

Restore dependencies:

```bash
dotnet restore
```

Build the application:

```bash
dotnet build
```

Run the application:

```bash
dotnet run
```

The application displays an interactive console menu with the following options:

1. Customers
2. Carriers
3. Hubs
4. Orders
5. Shipments
6. Scans
7. Exceptions
8. Reports

Select the required option and follow the console instructions.

## 13. Unit Testing

The project uses NUnit and Moq for unit testing.

- NUnit is used to define and execute test cases.
- Moq is used to mock DAO dependencies.
- Service-layer functionality is tested independently of the database.
- Business rule validations and exception scenarios are covered through unit tests.

Run the tests from the solution directory:

```bash
dotnet test
```

## 14. Sample Data

The database is populated with demonstration records, including:

- 5 customers
- 5 carriers
- 5 hubs
- 15 orders
- 10 shipments
- 16 shipment-order associations
- 18 scan events
- 3 initial exception cases

These records support demonstration of shipment creation, tracking, delivery confirmation, delay detection and reporting.

## 15. Assumptions

- The application is designed for logistics operators and dispatchers.
- Shipment tracking is maintained through hub scan events.
- A shipment is considered overdue when its expected delivery time has been exceeded by more than 24 hours.
- Fragile shipments require carriers with the appropriate fragile-goods certification.
- Shipment status changes must follow the defined scan progression.
- Delivered shipments are treated as completed records and cannot be modified.
- Freight charges are calculated using the configured weight slabs.
- SQL Server is used as the persistent data store.

## 16. AI Assistance

AI assistance was used during development for guidance, debugging, code review, documentation and understanding implementation concepts.

All implemented functionality and business rules should be understood and explainable by the developer.

## 17. Conclusion

The Supply Chain Shipment Tracking and Exception Manager provides a structured solution for managing logistics operations.

By combining customer and order management, carrier assignment, shipment tracking, freight calculation, automated delay detection, exception resolution and operational reporting, the application supports a more reliable and transparent shipment management process.
