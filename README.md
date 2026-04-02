<h1 align="center">🏢 Visitor Management System</h1>

<p align="center">
A simple Windows Forms application built using <b>.NET</b> and <b>SQL Server</b> to manage visitor records efficiently.
</p>

---

## 🚀 Features

✨ Add new visitors  
📋 View all visitor records  
❌ Delete visitors  
🔄 Auto-refresh DataGridView  
💬 Confirmation before deleting  

---

## 🛠️ Tech Stack

| Technology        | Usage                  |
|------------------|------------------------|
| C# (.NET)        | Application logic      |
| Windows Forms    | UI Design              |
| SQL Server       | Database               |
| ADO.NET          | Database connectivity  |

---

## 🗄️ Database Structure

**Database:** `visitorDB`  
**Table:** `visitor_info`

| Column Name   | Data Type | Description              |
|--------------|----------|--------------------------|
| Id           | int      | Primary Key (Identity)   |
| Name         | nvarchar | Visitor Name             |
| Phone        | nvarchar | Contact Number           |
| Purpose      | nvarchar | Visit Purpose            |
| VisitorTime  | datetime | Visit Time               |

---

## 🔗 Connection String

```csharp
string connectionString = "Data Source=LAPTOP-QHPLUJJL\\SQLEXPRESS;Initial Catalog=visitorDB;Integrated Security=True";
