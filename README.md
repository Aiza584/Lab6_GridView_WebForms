# Lab 6 — ASP.NET Web Forms GridView Inline CRUD (`StudentData`)

Implemented per the Lab 6 tutorial (`https://www.youtube.com/watch?v=pH7E-GM8HjE`).

## Note on Existing Repository
`Hospital_Management_Lab6` is an ASP.NET Core 10 Razor Pages `Patients` CRUD app (matching Lab 7's pattern) rather than an ASP.NET Web Forms `GridView` `StudentData` application, so Lab 6 is built here to match the Lab 6 video specification.

## Features
- Single-page inline CRUD in `Default.aspx` using `<asp:GridView ID="GridView1">` and `<asp:SqlDataSource ID="SqlDataSource1">`
- `TemplateField` columns for `Roll Number`, `Student Name`, `Father Name`, `Mother Name`, and `Operation`
- Inline footer insert (`FooterTemplate` + `LinkButton5_Click`)
- Inline row editing with Orange highlight (`EditItemTemplate` + `RowEditing` / `RowCancelingEdit` / `RowUpdating`)
- Row deletion (`RowDeleting`)
- Status feedback in `Label8`

## Database Setup
Run `setup_db.sql` against SQL Server Express or `(LocalDB)\MSSQLLocalDB` to create `CollegeData` and `dbo.StudentData`.

## Running
Open `Lab6_GridView_WebForms` as an **ASP.NET Web Site** in Visual Studio (or host via IIS Express) targeting .NET Framework 4.8, and navigate to `/Default.aspx`.

## Repository
https://github.com/Aiza584/Lab6_GridView_WebForms

## Lab Manual
The full lab manual for Labs 6–10, with the code walkthrough, screenshots and UML diagrams, is in [docs/Labs_6_to_10_Lab_Manual.docx](docs/Labs_6_to_10_Lab_Manual.docx).

| Lab | Repository |
|---|---|
| Lab 6 | https://github.com/Aiza584/Lab6_GridView_WebForms |
| Lab 7 | https://github.com/Aiza584/Lab7_Books_RazorPages |
| Lab 8 | https://github.com/Aiza584/Lab8_Products_Razor_Repository |
| Lab 9 | https://github.com/Aiza584/Lab9_Products_MVC |
| Lab 10 | https://github.com/Aiza584/Lab10_Products_REST_API |

## UML Diagrams

### Use Case Diagram
![Use Case Diagram](docs/diagrams/lab6_usecase.png)

### Class Diagram
![Class Diagram](docs/diagrams/lab6_class.png)

### Sequence Diagram
![Sequence Diagram](docs/diagrams/lab6_sequence.png)
