# ChatRoom Legacy Code Exam

**Student:** Viktor Simeonov  
**Class:** _(to be filled in)_

Solution of the SoftUni "Working with Legacy Code" exam. The assignment is in
[docs](docs/05.Working-with-Legacy-Code-Exam.docx); the starter project is
<https://github.com/Nik-Sun/ChatRoom-Legacy-Code-Exam>.

## Requirements and database setup

- .NET 10 SDK (built and tested with 10.0.401).
- SQL Server Express LocalDB on Windows. The connection string is
  `DefaultConnection` in `ChatRoom.WebApp/appsettings.json`; change it to use
  another SQL Server instance. The database is created and seeded on first use
  (`EnsureCreated`, no migrations). If an old `ChatRoom` database already exists,
  it is not recreated; drop it to get fresh seed data.
- Tests use EF Core InMemory and need no SQL Server.

## Run and test

From the solution directory:

```text
dotnet restore ChatRoom.sln
dotnet build ChatRoom.sln
dotnet test ChatRoom.sln
dotnet run --project ChatRoom.WebApp
```

The app listens on `https://localhost:13369` and `http://localhost:13370`.
If the browser rejects the certificate, run `dotnet dev-certs https --trust`.

## What changed

**Upgrade to .NET 10**
- All five projects target `net10.0`.
- EF Core, SQL Server, InMemory and Identity packages aligned to 10.0.16.
- Test packages: Microsoft.NET.Test.Sdk 18.13.0, NUnit 4.6.1,
  NUnit3TestAdapter 6.4.0, NUnit.Analyzers 4.15.0, coverlet.collector 10.1.1.
- Removed obsolete or unused packages: Microsoft.AspNetCore.Identity 2.2.0,
  Razor.RuntimeCompilation, CodeGeneration.Design and Moq.

**Refactoring**
- Database access moved from the controllers into services behind interfaces,
  registered with dependency injection; all of it is asynchronous.
- View and form models moved to `ChatRoom.Services/Models`.
- A new room and its owner membership are saved in one `SaveChanges`.

**Room membership**
- The owner can add and remove users. Non-owners get 401, a missing room 404,
  duplicate or invalid requests 400.
- The owner cannot be removed from their own room.

**Fixes to existing behaviour**
- Only room members can post messages (before, any logged-in user could post
  to any room, and a missing room caused a server error).
- Anti-forgery tokens are validated on all POST actions.
- The room page no longer throws a script error when there are no messages.

## Known limitations

- The seeded demo accounts have passwords equal to their usernames, and login
  has no lockout. Suitable for a demo only.
- EF Core caches the model per context type, so the `seedDb` flag of
  `ApplicationDbContext` takes effect only for the first instance in a process.
- Two simultaneous identical "add user" requests can make the second fail with a
  database key error (no duplicate is stored).

## Application overview

ChatRoom provides registration, login, chat rooms, room membership and messages.
The supplied seed contains these demonstration accounts, with the username
also used as the password:

| Username | Password |
| --- | --- |
| guest | guest |
| guest2 | guest2 |
| maria | maria |

## Source

Original teaching material: SoftUni / Software University, Software Engineering
course, Working with Legacy Code exam skeleton. The original ChatRoom project
is at <https://github.com/SoftUni/ChatRoom>. Existing third-party license files
are retained in `ChatRoom.WebApp/wwwroot/lib`.
