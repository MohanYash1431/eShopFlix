# API Gateway & AuthService Connection Debugging

## Current Configuration

### eShopFlix.Web
- **URL:** https://localhost:XXXX (Web App)
- **API Gateway Address:** https://localhost:7095/ (from appsettings.Development.json)
- **Login Endpoint Called:** POST `api/Auth/Login`

### OcelotApiGateway
- **Port:** https://localhost:7095/
- **Route:** `/auth/{everything}` → `https://localhost:7290/api/auth/{everything}`

### AuthService.API
- **Port:** https://localhost:7290
- **Endpoint:** POST `/api/Auth/Login`

---

## 🔍 Debugging Steps

### Step 1: Verify All Services Are Running

**Check if AuthService.API is running:**

Open terminal and run:
```bash
curl -k https://localhost:7290/swagger
```

Expected: Swagger UI HTML response (200 OK)

**Check if OcelotApiGateway is running:**

```bash
curl -k https://localhost:7095/swagger
```

Expected: Some response (should not be Connection Refused)

---

### Step 2: Test AuthService API Directly (Bypass Gateway)

Use **Postman** or **curl**:

```bash
curl -X POST https://localhost:7290/api/Auth/Login \
  -H "Content-Type: application/json" \
  -k \
  -d '{
	"email": "admin@example.com",
	"password": "AdminUser@123"
  }'
```

**Expected Response:**
- ✅ **200 OK** with user object
- ❌ **400 Bad Request** with "Invalid email or password."
- ❌ **500 Internal Server Error** - something broke

**If you get connection refused:**
- AuthService.API is NOT running
- Check the port number (should be 7290)

---

### Step 3: Test Through API Gateway

```bash
curl -X POST https://localhost:7095/auth/Login \
  -H "Content-Type: application/json" \
  -k \
  -d '{
	"email": "admin@example.com",
	"password": "AdminUser@123"
  }'
```

**Expected:** Same response as Step 2

**If different response:**
- Gateway is interfering with the request
- Check ocelot.json configuration

---

### Step 4: Enable Detailed Logging

**Modify:** `eShopFlix.Web\HttpClients\AuthServiceClient.cs`

Add logging:

```csharp
public async Task<UserModel?> LoginAsync(LoginModel loginModel)
{
	try
	{
		Console.WriteLine($"🔍 Calling API Gateway: {_httpClient.BaseAddress}api/Auth/Login");
		Console.WriteLine($"📧 Email: {loginModel.Email}");

		using var response = await _httpClient.PostAsJsonAsync("api/Auth/Login", loginModel);

		Console.WriteLine($"📊 Response Status: {response.StatusCode}");
		Console.WriteLine($"📝 Response Headers: {string.Join(", ", response.Headers.Select(h => h.Key))}");

		var content = await response.Content.ReadAsStringAsync();
		Console.WriteLine($"📄 Response Body: {content}");

		if (response.StatusCode == HttpStatusCode.BadRequest)
		{
			if (content == "Invalid email or password.")
			{
				Console.WriteLine("❌ Invalid credentials");
				return null;
			}
		}

		response.EnsureSuccessStatusCode();
		return await response.Content.ReadFromJsonAsync<UserModel>()
			?? throw new JsonException("The login response did not contain a user.");
	}
	catch (Exception ex)
	{
		Console.WriteLine($"❌ Exception: {ex.GetType().Name}");
		Console.WriteLine($"❌ Message: {ex.Message}");
		Console.WriteLine($"❌ InnerException: {ex.InnerException?.Message}");
		throw;
	}
}
```

Run the app and check the **Debug Console** output when clicking login.

---

### Step 5: Verify Database Connection in AuthService

The API might be failing because it can't connect to the database.

**Check:** `BackendServices\AuthService\AuthService.API\appsettings.json`

```json
{
  "ConnectionStrings": {
	"DbConnection": "data source=ADMIN\\SQLEXPRESS; Initial Catalog=AuthServiceDB; persist security info=true;user id=sa;password=***;TrustServerCertificate=true"
  }
}
```

**Verify the database connection works:**

```sql
SELECT COUNT(*) FROM Users;
```

If this fails, the API won't be able to authenticate users.

---

## 🚨 Common Issues

| Symptom | Cause | Fix |
|---------|-------|-----|
| "Unable to sign in right now" + HttpRequestException | API unreachable | Start AuthService.API, check port 7290 |
| "Unable to sign in right now" + TaskCanceledException | Request timeout | API is slow or hanging, check logs |
| "Unable to sign in right now" + JsonException | API returned non-JSON | API returned HTML error page (500 error) |
| 404 from API Gateway | Route not configured | Check ocelot.json route configuration |
| 500 from AuthService | Database connection failed | Check connection string, verify SQL Server running |

---

## 📋 Startup Checklist

Before testing login, ensure:

- [ ] **SQL Server is running** - Run `sqlcmd -S ADMIN\SQLEXPRESS`
- [ ] **AuthServiceDB exists** - Check in SSMS
- [ ] **Users table has data** - Run `SELECT * FROM Users`
- [ ] **Passwords are hashed** - Run `SELECT Password FROM Users LIMIT 1` (should start with `$2y$`)
- [ ] **AuthService.API is running** - curl https://localhost:7290/swagger
- [ ] **OcelotApiGateway is running** - curl https://localhost:7095
- [ ] **eShopFlix.Web is running** - Navigate to login page
- [ ] **appsettings.Development.json has ApigatewayAddress** - Should be `https://localhost:7095/`

---

## 🔧 Quick Fix Checklist

Try these in order:

1. **Stop all apps** (AuthService.API, OcelotApiGateway, eShopFlix.Web)
2. **Clean solution:** `dotnet clean` in root
3. **Rebuild:** `dotnet build`
4. **Start AuthService.API first** (waits for it to fully load)
5. **Then start OcelotApiGateway**
6. **Then start eShopFlix.Web**
7. **Test login**

---

## 📊 Expected Error Messages

After fix:
- ✅ "Invalid email or password" = Correct flow, wrong credentials
- ✅ "Redirects to Home" = Login successful
- ❌ "Unable to sign in right now" = Exception caught (see debug output)

Run the debugging steps above and share:
- Debug Console output
- curl response from AuthService.API
- Current status of all three applications
