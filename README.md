# Contacts Manager

Professional **WinForms Contacts Manager** built with **.NET Framework 4.8** using a clean layered architecture that separates **Data Access**, **Business Logic**, and **UI** concerns.

The project demonstrates structured desktop application development using **ADO.NET** and Windows Forms, with a strong focus on maintainability, readability, and scalability.

---

## Features

- Layered Architecture (DAL / BLL / UI)
- Windows Forms Desktop Interface
- ADO.NET Database Integration
- CRUD Operations for Contacts
- Clean and Maintainable Code Structure
- Easy to Extend and Customize
- Built with .NET Framework 4.8
- Visual Studio Friendly

---

## Technologies Used

- C#
- WinForms
- .NET Framework 4.8
- ADO.NET
- SQL Server

---

## Project Structure

```text
ContactsManagerDAL   -> Data Access Layer
ContactsManagerBLL   -> Business Logic Layer
ContactsManagerUI    -> WinForms Presentation Layer
```

---

## Getting Started

### Requirements

- Visual Studio 2019 / 2022 / 2026
- .NET Framework 4.8
- SQL Server

---

### Installation

Clone the repository:

```bash
git clone <repository-url>
```

Open the solution file:

```text
ContactsManager.sln
```

Build the solution and run the project.

---

## Database Configuration

Update the connection string inside `App.config`:

```xml
<connectionStrings>
  <add name="ContactsDb"
       connectionString="Server=.;Database=Contacts;Integrated Security=True;" />
</connectionStrings>
```

---

## Architecture Overview

The application follows a clean layered architecture:

- **DAL** handles database operations and queries
- **BLL** handles business rules and application logic
- **UI** handles user interaction and presentation

This separation improves maintainability and makes the project easier to test and extend.

---

## Development Notes

- Uses ADO.NET instead of ORMs for simpler and more explicit database access
- Designed for learning desktop application architecture
- Suitable as a foundation for larger WinForms systems
- Follows separation of concerns principles

---

## Contributing

Contributions are welcome.

1. Fork the repository
2. Create a new branch
3. Commit your changes
4. Open a pull request

---

## License

This project is available for educational and personal use.
