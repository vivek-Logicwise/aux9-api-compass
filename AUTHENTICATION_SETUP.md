# Firebase Authentication Setup Guide

## Overview
This guide explains how to enable Firebase JWT authentication in aux9-api-compass API **without database authorization checks**. Users only need a valid Firebase JWT token to access protected endpoints.

---

## Architecture

**Authentication Flow:**
```
Client → Firebase JWT Token → API validates token → Access granted
```

**What's Protected:**
- `[Authorize]` - Requires valid Firebase JWT token
- `[ActiveAuth]` - Additional validation (user must be authenticated)

**No Database Required:**
- No `AuthorizationEntries` table needed
- No email/app permission checks
- Pure Firebase authentication

---

## Setup Steps

### 1. Get Firebase Project Credentials

1. Go to [Firebase Console](https://console.firebase.google.com/)
2. Select your project (or create a new one)
3. Click **gear icon** → **Project Settings**
4. Copy your **Project ID** (e.g., `my-app-12345`)

### 2. Update Configuration

Edit `aux9-compass.API/appsettings.json`:

```json
{
  "Authentication": {
    "Firebase": {
      "ProjectId": "YOUR-FIREBASE-PROJECT-ID",
      "ServiceAccountPath": ""
    }
  }
}
```

**Replace `YOUR-FIREBASE-PROJECT-ID`** with your actual Firebase Project ID.

> **Note:** `ServiceAccountPath` can remain empty for JWT validation (only needed for Firebase Admin SDK operations)

### 3. Enable Authentication in Controllers

Current state: Authentication is **commented out** for local testing.

To enable, edit `aux9-compass.API/Controllers/CompassCenterController.cs`:

**Change from:**
```csharp
// [Authorize]  // TODO: Uncomment when Firebase is configured
[ApiController]
[Route("api/compasscenter")]
public sealed class CompassCenterController : BaseController
```

**Change to:**
```csharp
[Authorize]
[ApiController]
[Route("api/compasscenter")]
public sealed class CompassCenterController : BaseController
```

**Also uncomment** all `[ActiveAuth("compass")]` attributes on individual endpoints.

---

## How Authentication Works

### JWT Token Validation

The API validates Firebase tokens automatically:

1. **Authority:** `https://securetoken.google.com/{projectId}`
2. **Issuer:** `https://securetoken.google.com/{projectId}`
3. **Audience:** Your Firebase Project ID
4. **Lifetime:** Tokens must not be expired
5. **Signing Key:** Validated against Firebase's public keys

Configuration in `Program.cs`:

```csharp
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.Authority = config["Authentication:Firebase:Authority"];
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuers = new List<string> { config["Authentication:Firebase:Issuer"] },
            ValidateAudience = true,
            ValidAudiences = new List<string> { config["Authentication:Firebase:Audience"] },
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            RequireExpirationTime = true
        };
    });
```

### ActiveAuth Attribute

Simplified version without database checks:

```csharp
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public sealed class ActiveAuthAttribute : Attribute, IAsyncAuthorizationFilter
{
    public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        // Simply checks if user is authenticated via Firebase JWT
        if (context.HttpContext.User?.Identity?.IsAuthenticated != true)
        {
            context.Result = new UnauthorizedResult();
        }
    }
}
```

---

## Testing Authentication

### Option 1: Test with Swagger UI

1. Run the API:
   ```bash
   dotnet run --project aux9-compass.API
   ```

2. Open Swagger: http://localhost:5150/swagger

3. Click the **Authorize** button (🔒 icon)

4. Enter your Firebase token:
   ```
   Bearer YOUR_FIREBASE_JWT_TOKEN
   ```

5. Click **Authorize**

6. Try any endpoint - it should work with a valid token

### Option 2: Test with Postman

```http
GET http://localhost:5150/api/compasscenter/items/all
Authorization: Bearer YOUR_FIREBASE_JWT_TOKEN
```

### Option 3: Test with cURL

```bash
curl -X GET "http://localhost:5150/api/compasscenter/items/all" \
  -H "Authorization: Bearer YOUR_FIREBASE_JWT_TOKEN"
```

---

## Getting a Firebase JWT Token

### From Your Frontend App

If you have a web/mobile app with Firebase Authentication:

```javascript
import { getAuth } from "firebase/auth";

const auth = getAuth();
const user = auth.currentUser;

if (user) {
  const token = await user.getIdToken();
  console.log("JWT Token:", token);
}
```

### For Testing (Firebase Console)

1. Go to Firebase Console → **Authentication** → **Users**
2. Create a test user (or use existing)
3. Use Firebase SDK to sign in and get token
4. Or use the Firebase REST API to get a token:

```bash
curl -X POST "https://identitytoolkit.googleapis.com/v1/accounts:signInWithPassword?key=YOUR_API_KEY" \
  -H "Content-Type: application/json" \
  -d '{
    "email": "test@example.com",
    "password": "password123",
    "returnSecureToken": true
  }'
```

The response will contain `idToken` - use this as your JWT token.

---

## Common Issues & Solutions

### Issue: "Invalid token"

**Cause:** Token expired, wrong project ID, or malformed token

**Solution:**
- Verify `ProjectId` in appsettings.json matches your Firebase project
- Get a fresh token (they expire after 1 hour)
- Check token format: `Bearer {token}` (with space)

### Issue: "401 Unauthorized"

**Cause:** No token provided or invalid authentication header

**Solution:**
- Ensure header is: `Authorization: Bearer YOUR_TOKEN`
- Check that `[Authorize]` is uncommented in controllers
- Verify token is not expired

### Issue: "Failed to determine the https port"

**Cause:** Development SSL warning (safe to ignore locally)

**Solution:** This is just a warning and doesn't affect authentication

---

## Security Best Practices

1. **Never commit Firebase credentials** to source control
2. **Use environment variables** for sensitive config in production
3. **Enable Firebase App Check** for additional security
4. **Set token expiration** appropriately (1 hour default)
5. **Use HTTPS** in production
6. **Validate token claims** in custom middleware if needed

---

## Production Deployment

### Environment Variables

For production, use environment variables instead of appsettings.json:

```bash
export Authentication__Firebase__ProjectId="your-project-id"
export Authentication__Firebase__Authority="https://securetoken.google.com/your-project-id"
export Authentication__Firebase__Issuer="https://securetoken.google.com/your-project-id"
export Authentication__Firebase__Audience="your-project-id"
```

### Azure App Service Configuration

Add in **Configuration** → **Application settings**:
- `Authentication:Firebase:ProjectId` = `your-project-id`
- `Authentication:Firebase:Authority` = `https://securetoken.google.com/your-project-id`
- `Authentication:Firebase:Issuer` = `https://securetoken.google.com/your-project-id`
- `Authentication:Firebase:Audience` = `your-project-id`

---

## Advanced: Custom Claims

If you need to check custom claims (e.g., roles, permissions):

```csharp
[HttpGet("admin-only")]
[Authorize]
public async Task<IActionResult> AdminEndpoint()
{
    var userEmail = User.FindFirst("email")?.Value;
    var isAdmin = User.FindFirst("admin")?.Value == "true";
    
    if (!isAdmin)
    {
        return Forbid();
    }
    
    return Ok("Admin access granted");
}
```

Set custom claims in Firebase:

```javascript
// Firebase Admin SDK (backend)
admin.auth().setCustomUserClaims(uid, { admin: true });
```

---

## Next Steps

1. ✅ Update `appsettings.json` with your Firebase Project ID
2. ✅ Uncomment `[Authorize]` and `[ActiveAuth]` attributes
3. ✅ Test with Swagger using a valid Firebase JWT token
4. ✅ Integrate with your frontend application
5. ✅ Deploy to production with environment variables

---

## Support

For issues or questions:
- Firebase Authentication Docs: https://firebase.google.com/docs/auth
- ASP.NET Core JWT Auth: https://docs.microsoft.com/aspnet/core/security/authentication/
- aux9-api-compass: See README.md

---

**Last Updated:** February 11, 2026
