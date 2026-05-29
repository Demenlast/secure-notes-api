# Secure Notes API

A small ASP.NET Core learning project with JWT authentication and protected private notes endpoints.

## Technologies

- ASP.NET Core
- C#
- JWT Authentication
- Swagger
- Minimal API

## Features

- Login endpoint
- JWT access token generation
- Refresh token logic
- Protected private notes endpoint
- Create private note endpoint
- Simple in-memory data storage

## Test User

```text
Username: denis
Password: 12345
```

## Endpoints

```text
POST /auth/login
POST /auth/refresh-token
GET /notes/private
POST /notes/private
```

## How to Run

```bash
dotnet restore
dotnet run
```

Open Swagger in the browser:

```text
http://localhost:5093/swagger
```

If the port is different, use the port shown in the terminal after running the project.

## How to Test

1. Open Swagger.
2. Run `POST /auth/login`.
3. Use the test user:

```json
{
  "username": "denis",
  "password": "12345"
}
```

4. Copy the `accessToken` from the response.
5. Click `Authorize` in Swagger.
6. Paste the token in this format:

```text
Bearer your_access_token_here
```

7. Run `GET /notes/private` to see private notes.
8. Run `POST /notes/private` to create a new private note.

Example request for creating a note:

```json
{
  "text": "This is a new private note"
}
```

## Project Structure

```text
SecureNotesApi
├── Dtos
├── Models
├── Services
├── Program.cs
├── appsettings.json
└── README.md
```

## Screenshots

### Swagger Endpoints

![Swagger Endpoints](screenshots/swagger-endpoints.png)

### Login and JWT Token

![Login Token](screenshots/login-token.png)

### Protected Private Notes

![Private Notes](screenshots/private-notes.png)


## Notes

This is a learning project for my university portfolio.

The project uses in-memory data storage and a demo JWT key, so it is not intended for production use.