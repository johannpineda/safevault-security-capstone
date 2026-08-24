# SafeVault Security Capstone

SafeVault is a secure ASP.NET Core API created for the Coursera Full-Stack Application Security capstone.

## Rubric coverage

This project demonstrates:
- GitHub-ready project structure
- Input validation
- SQL injection prevention through parameterized queries
- JWT authentication
- Role-based access control (RBAC)
- XSS mitigation through output encoding
- Defensive security headers
- Automated security tests
- Documentation of Microsoft Copilot usage

## Run

```bash
dotnet restore
dotnet test
dotnet run --project SafeVault.Api
```

## Security implementation

`RegisterRequest` validates usernames, emails, and password length. The repository uses `SqliteCommand` parameters rather than concatenating user-controlled values into SQL. Passwords are hashed with PBKDF2 and a random salt. Login returns a JWT. `VaultController` requires authentication, while the admin route uses `[Authorize(Roles = "Admin")]`.

Stored note content is treated as untrusted. `OutputEncoder` uses `HtmlEncoder.Default` to encode values before HTML-oriented output. `SecurityHeadersMiddleware` adds Content-Security-Policy, X-Content-Type-Options, X-Frame-Options, and Referrer-Policy headers.

## Tests

`dotnet test` runs tests for:
- invalid email input
- suspicious username input
- SQL injection resistance
- XSS encoding
- password hashing and verification
- Admin-role protection

## Microsoft Copilot usage

Microsoft Copilot was used as a development assistant. It helped identify where input validation was needed, suggested parameterized SQL to prevent injection, reviewed JWT authentication and role-based authorization, and highlighted possible XSS output risks. Copilot also suggested candidate security tests. I reviewed and tested the recommendations before adding them to the final project.

## Suggested GitHub repository

`safevault-security-capstone`

Example URL:

`https://github.com/YOUR_USERNAME/safevault-security-capstone`
