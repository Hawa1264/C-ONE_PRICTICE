# SQL CommandBuilder Object – Student Management System

## Project Description
This project is a Student Management System developed using C# Windows Forms and SQL Server. It uses the SQL CommandBuilder Object to manage student records easily.

## Project Title
**SQL CommandBuilder Object**

## Technologies Used
- C#
- Windows Forms
- SQL Server
- ADO.NET
- Visual Studio

## Database Information
- **Database Name:** `school_app`
- **Table Name:** `students`

## Table Structure

| Column | Data Type |
|---|---|
| id | INT |
| fullname | VARCHAR(100) |
| age | INT |
| mobile | VARCHAR(20) |

## Project Features

1. **Add Student:** Insert new student information into the database.
2. **Read Students:** Retrieve and display all student records.
3. **Update Student:** Modify existing student information.
4. **Delete Student:** Remove student records from the database.
5. **DataGridView:** Display student information in a table.
6. **SQL CommandBuilder:** Automatically generates INSERT, UPDATE, and DELETE commands based on a SELECT statement.

## SQL CommandBuilder Object

The `SqlCommandBuilder` is an ADO.NET class used with `SqlDataAdapter`. It automatically generates SQL INSERT, UPDATE, and DELETE commands based on the SELECT statement.

## Connection String

```csharp
Data Source=localhost\SQLEXPRESS01;
Initial Catalog=school_app;
Integrated Security=True;
```

## How to Run the Project

1. Install Visual Studio.
2. Make sure SQL Server is installed.
3. Create a database named `school_app`.
4. Create a table named `students`.
5. Open the project in Visual Studio.
6. Check the SQL Server connection string.
7. Run the application.

## User Interface

The application contains:
- ID TextBox
- Full Name TextBox
- Age TextBox
- Mobile TextBox
- ADD Button
- READ Button
- UPDATE Button
- DELETE Button
- DataGridView

## Author
**Hawa Abdullahi Ibrahim**

## Conclusion

This project demonstrates how to develop a Student Management System using C# Windows Forms, SQL Server, ADO.NET, and the SQL CommandBuilder Object. It helps users manage student records through basic database operations.

---

**Project Name:** SQL CommandBuilder Object  
**Programming Language:** C#  
**Database:** SQL Server