# Login Troubleshooting Guide

## Issue: "user = null" in AccountController.cs line 33

This means `_authServiceClient.LoginAsync()` returned `null`, which happens when:
1. ❌ The API endpoint returns 400 (Bad Request)
2. ❌ The user is not found in the database
3. ❌ The password hash doesn't match

---

## 🔧 Step-by-Step Debugging

### Step 1: Verify the Endpoint Fix ✅
**What I Fixed:** Changed client endpoint from `"auth/Login"` to `"api/Auth/Login"`

- **File:** `eShopFlix.Web\HttpClients\AuthServiceClient.cs` line 18
- **Old:** `PostAsJsonAsync("auth/Login", loginModel)`
- **New:** `PostAsJsonAsync("api/Auth/Login", loginModel)`

**Hot Reload:** Your app should automatically pick up this change. If not, restart the application.

---

### Step 2: Verify Passwords in Database

**Run this SQL query:**

```sql
SELECT Email, Password FROM Users;
```

**Expected Output:**
- Password should start with `$2y$10$` or `$2a$11$`
- Password should be ~60 characters long
- NOT plain numbers like `9945851431`

**If passwords are still plain text:**
- Run: `Docs/UpdatePasswordsToBCrypt.sql`
- Then execute the queries

---

### Step 3: Enable Detailed Logging

Add logging to see what's happening:

**Modify: `BackendServices\AuthService\AuthService.Application\Services\UserAppService.cs`**

```csharp
public UserDTO LoginUser(LoginDTO loginDTO)
{
	Console.WriteLine($"🔍 Login attempt for email: {loginDTO.Email}");

	User user = _userRepository.GetUserByEmail(loginDTO.Email);

	if(user != null)
	{
		Console.WriteLine($"✅ User found: {user.Name}");
		Console.WriteLine($"📝 Password from DB: {user.Password.Substring(0, 20)}...");

		bool isPasswordValid = BC.Verify(loginDTO.Password, user.Password);
		Console.WriteLine($"🔐 Password valid: {isPasswordValid}");

		if (isPasswordValid)
		{
			UserDTO model = _mapper.Map<UserDTO>(user);
			model.Token = GenerateJWT(model);
			return model;
		}
	}
	else
	{
		Console.WriteLine($"❌ User NOT found with email: {loginDTO.Email}");
	}
	return null;
}
```

This will show in the **Debug Console** what's happening.

---

### Step 4: Verify API Response

**Use Postman or curl to test the API directly:**

```bash
curl -X POST https://localhost:7XXX/api/Auth/Login \
  -H "Content-Type: application/json" \
  -d '{
	"email": "admin@example.com",
	"password": "AdminUser@123"
  }'
```

Replace `7XXX` with your AuthService API port (check launchSettings.json).

**Expected Response:**
- ✅ **200 OK** with user object and token
- ❌ **400 Bad Request** with message "Invalid email or password."

---

### Step 5: Check Connection String

**File:** `BackendServices\AuthService\AuthService.API\appsettings.json`

Verify:
- Server name is correct
- Database name is `AuthServiceDB`
- Credentials are correct
- `TrustServerCertificate=true` is set

---

## 🚨 Common Issues & Solutions

| Issue | Cause | Fix |
|-------|-------|-----|
| "user = null" but email exists in DB | Password not hashed | Run `UpdatePasswordsToBCrypt.sql` |
| "Invalid email or password" | Wrong password hash format | Verify password starts with `$2y$10$` |
| 404 error from API | Wrong endpoint path | Endpoint must be `api/Auth/Login` (not `auth/Login`) |
| Database connection fails | Connection string wrong | Check appsettings.json, verify SQL Server is running |
| "User not found" | Email doesn't exist in DB | Add user via SignUp or insert manually |

---

## 📋 Verification Checklist

- [ ] **Endpoint fixed:** Changed from "auth/Login" to "api/Auth/Login"
- [ ] **App restarted:** After code change (or hot reload applied)
- [ ] **SQL script run:** `UpdatePasswordsToBCrypt.sql` executed
- [ ] **Passwords verified:** SELECT query shows BCrypt hashes
- [ ] **Test credentials correct:** Using email/password from PASSWORD_UPDATE_GUIDE.md
- [ ] **Connection string valid:** Can connect to AuthServiceDB

---

## 🆘 Still Not Working?

1. **Check Debug Console output** - Look for the logging messages from Step 3
2. **Run DEBUG_LOGIN_ISSUES.sql** - Verify database state
3. **Test API directly with Postman** - Bypass the web UI
4. **Check AuthService logs** - See what the API is returning
5. **Verify password hash format** - Must start with `$2y$10$`

---

## Test Login After Fix

1. Restart the application
2. Navigate to: `https://localhost:XXXX/Account/Login`
3. Enter: 
   - **Email:** admin@example.com
   - **Password:** AdminUser@123
4. Click "Log in"

✅ **Expected:** Redirects to Home page
❌ **Actual:** Still shows "Invalid email or password"

**If still failing:** Check Debug Console for the logging output from Step 3.
