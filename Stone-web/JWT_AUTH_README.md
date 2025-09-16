# JWT Authentication System - Stone Web

## Overview
This document describes the JWT (JSON Web Token) authentication system implemented for the Stone Web admin panel. The system provides secure authentication for admin users with session management and middleware protection.

## Features
- ✅ JWT token-based authentication
- ✅ HTTP-only cookie storage for web sessions
- ✅ Bearer token support for API calls
- ✅ Custom middleware for route protection
- ✅ Automatic token expiration handling
- ✅ Password hashing with SHA256
- ✅ Database-backed admin user management
- ✅ Backward compatibility with existing session system

## System Components

### 1. Models
- **AdminUser**: Database entity for admin users
- **LoginRequest**: DTO for login credentials
- **LoginResponse**: DTO for login response with token

### 2. Services
- **IJwtService/JwtService**: Handles token generation and validation
- **IAdminService/AdminService**: Manages admin user authentication and operations

### 3. Middleware
- **AdminAuthenticationMiddleware**: Protects admin routes and validates JWT tokens

### 4. Controller
- **AdminController**: Updated with JWT authentication endpoints

## Configuration

### JWT Settings (appsettings.json)
```json
{
  "JwtSettings": {
    "SecretKey": "YourVeryLongAndSecureSecretKeyThatIsAtLeast256BitsLongForHS256Algorithm123456789",
    "Issuer": "Stone-web",
    "Audience": "Stone-web-users",
    "TokenExpirationMinutes": 60
  }
}
```

## Authentication Flow

### Web Login Flow
1. User submits credentials via `/admin/login` (POST)
2. System validates credentials against database
3. JWT token is generated and stored in HTTP-only cookie
4. User is redirected to dashboard
5. Subsequent requests are authenticated via cookie

### API Login Flow
1. Client sends POST request to `/admin/api/login`
2. System validates credentials
3. Returns JWT token in response body
4. Client stores token and sends it in Authorization header

## Usage

### Default Admin Credentials
- **Username**: `admin`
- **Password**: `admin@123`

### Protected Routes
All routes starting with `/admin` are protected except:
- `/admin/login` - Login page
- `/admin/logout` - Logout endpoint

### API Endpoints
- `POST /admin/api/login` - API login endpoint
- Returns JWT token for API authentication

### JavaScript Integration
Include `auth.js` in admin pages for:
- Token management
- API calls with authentication
- Auto-logout on token expiration

```javascript
// Example API call
const response = await AUTH.apiCall('/admin/api/some-endpoint', {
    method: 'GET'
});
```

## Security Features

### Token Security
- Tokens are signed with HMAC SHA256
- 1-hour expiration time (configurable)
- HTTP-only cookies prevent XSS attacks
- Secure flag for HTTPS connections

### Password Security
- SHA256 hashing with salt
- Salted with "Stone-web-salt" string
- Stored as base64 encoded hash

### Middleware Protection
- Validates tokens on every admin request
- Automatic redirect to login for invalid/expired tokens
- Supports both cookie and bearer token authentication

## Database Schema

### AdminUsers Table
```sql
CREATE TABLE [AdminUsers] (
    [Id] int NOT NULL IDENTITY,
    [Username] nvarchar(50) NOT NULL,
    [PasswordHash] nvarchar(100) NOT NULL,
    [Role] nvarchar(50) NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    [LastLoginAt] datetime2 NULL,
    [IsActive] bit NOT NULL,
    CONSTRAINT [PK_AdminUsers] PRIMARY KEY ([Id])
);
```

## Migration Commands

### Create Migration
```bash
dotnet ef migrations add AddAdminUser --project "Path\To\Stone-web"
```

### Update Database
```bash
dotnet ef database update --project "Path\To\Stone-web"
```

## Testing the System

### 1. Start the Application
```bash
dotnet run --project "Path\To\Stone-web"
```

### 2. Access Admin Panel
Navigate to `http://localhost:5293/admin`

### 3. Login
Use default credentials:
- Username: `admin`
- Password: `admin@123`

### 4. Test API Authentication
```javascript
// Test API login
const loginResponse = await fetch('/admin/api/login', {
    method: 'POST',
    headers: {
        'Content-Type': 'application/json'
    },
    body: JSON.stringify({
        username: 'admin',
        password: 'admin@123'
    })
});

const data = await loginResponse.json();
console.log('Token:', data.token);
```

## Troubleshooting

### Common Issues

1. **Service Resolution Error**
   - Ensure services are registered in Program.cs
   - Check middleware uses scoped services correctly

2. **Token Not Found**
   - Check cookie settings (secure, httpOnly)
   - Verify JWT configuration in appsettings.json

3. **Database Connection Issues**
   - Ensure connection string is correct
   - Run migrations to create AdminUsers table

4. **Authentication Loops**
   - Check middleware excludes login/logout routes
   - Verify token validation logic

## Security Recommendations

1. **Change Default Password**
   - Update default admin credentials immediately

2. **Secure Secret Key**
   - Use a strong, random secret key
   - Store in environment variables for production

3. **HTTPS Only**
   - Enable secure cookies in production
   - Use HTTPS for all admin communications

4. **Token Expiration**
   - Set appropriate expiration times
   - Implement refresh token mechanism if needed

## Migration from Session-Based Auth

The system maintains backward compatibility:
- Old session-based code still works
- New JWT authentication provides enhanced security
- Gradual migration possible

## API Reference

### Login Endpoints

#### Web Login
```http
POST /admin/login
Content-Type: application/x-www-form-urlencoded

username=admin&password=admin@123
```

#### API Login
```http
POST /admin/api/login
Content-Type: application/json

{
    "username": "admin",
    "password": "admin@123"
}
```

Response:
```json
{
    "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
    "expires": "2023-11-15T10:30:00Z",
    "role": "Admin",
    "username": "admin"
}
```

### Protected API Calls
```http
GET /admin/api/some-endpoint
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

## Maintenance

### Regular Tasks
1. Monitor token expiration logs
2. Review admin user access
3. Update JWT secret keys periodically
4. Backup admin user database

### Updates
1. Update NuGet packages regularly
2. Review security recommendations
3. Test authentication flow after updates

---

**Note**: This system provides robust security for admin access while maintaining the existing blog functionality for regular users. Only admin users need authentication - blog viewing remains public as requested.
