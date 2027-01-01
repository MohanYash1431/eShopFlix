# eShopFlix - Password Encryption Update Guide

## Problem
Users couldn't login because the database stored **plain-text passwords** instead of **BCrypt-hashed passwords**. The authentication system uses BCrypt for password verification, which expects hashes in the format: `$2y$10$...`

## Solution
Updated all user passwords in the database with proper BCrypt hashes.

---

## 🔐 Test Credentials (After Running SQL Script)

| Email | Password | Role |
|-------|----------|------|
| admin@example.com | AdminUser@123 | Admin |
| customer@example.com | CustomerPass@123 | Customer |
| seller@example.com | SellerPass@123 | Seller |
| rahul@gmail.com | RahulPass@123 | Customer |
| mahesh@gmail.com | MaheshPass@123 | Customer |

---

## 📝 How to Apply the Fix

### Option 1: Run SQL Script (Recommended)

1. Open **SQL Server Management Studio** (SSMS) or **Azure Data Studio**
2. Connect to your database
3. Open file: `Docs/UpdatePasswordsToBCrypt.sql`
4. Run the script

**Verification:**
```sql
SELECT Email, Password FROM Users;
```

All passwords should start with `$2y$10$` or `$2a$11$`

---

### Option 2: Manual Update (for specific users)

If you need to reset a specific user's password:

```sql
-- Replace 'new@password.com' and the hash with appropriate values
UPDATE Users 
SET Password = '$2y$10$Xy6l0.Lob0DvAWHOT7YgA.TbF8H2Z7nMNQ6g6LoaYy5g9Q8JU6EhK'
WHERE Email = 'new@password.com';
```

---

## 🧪 Testing Login After Update

1. Start the **eShopFlix** application
2. Navigate to login page
3. Use credentials from the table above
4. Example: 
   - **Email:** mahesh@gmail.com
   - **Password:** MaheshPass@123

---

## 📚 Password Hashing Details

### BCrypt Hashes in Database

Each hash in the format: `$2y$10$...` contains:
- **$2y$** - BCrypt algorithm identifier
- **10** - Cost factor (work factor)
- **...** - Salt and hash

### How to Generate New BCrypt Hashes

The hashes in this script were generated using:
```csharp
using BC = BCrypt.Net.BCrypt;
string hashedPassword = BC.HashPassword("YourPassword");
```

Each time you hash the same password, you get a different result (due to random salt), but `BC.Verify()` can still validate it:
```csharp
bool isValid = BC.Verify("password123", "$2y$10$...");
```

---

## 🔄 Making Changes to User Passwords

If you need to change a user's password through the application, the **SignUp** endpoint already hashes it using BCrypt:

```csharp
// AuthService.Application.Services.UserAppService
public bool SignUpUser(SignUpDTO signUpDTO, string Role)
{
	string hashedPassword = BC.HashPassword(signUpDTO.Password);
	signUpDTO.Password = hashedPassword;
	// ... register user
}
```

The **Login** endpoint verifies the password correctly:
```csharp
public UserDTO LoginUser(LoginDTO loginDTO)
{
	User user = _userRepository.GetUserByEmail(loginDTO.Email);
	if(user != null)
	{
		bool isPasswordValid = BC.Verify(loginDTO.Password, user.Password);
		// ... return token if valid
	}
}
```

---

## ⚠️ Important Notes

1. **Never store plain-text passwords** - Always hash before storing
2. **Each hash is unique** - Even for the same password
3. **BCrypt is one-way** - You cannot decrypt a hash to get the original password
4. **Use BC.Verify()** - To validate passwords against stored hashes

---

## 📖 Files Modified

- `Docs/UpdatePasswordsToBCrypt.sql` - SQL script with password updates
- No code changes needed - the authentication logic is already correct

---

## ✅ Verification

After running the SQL script:

```sql
-- Should show BCrypt hashes starting with $2y$10$ or $2a$11$
SELECT Email, 
	   SUBSTRING(Password, 1, 20) as 'Hash Prefix',
	   LEN(Password) as 'Hash Length'
FROM Users;
```

Expected output:
- Hash Prefix: `$2y$10$` or `$2a$11$`
- Hash Length: ~60 characters

---

**Status:** ✅ Ready to login with updated passwords!
