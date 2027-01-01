-- Debugging Script for Login Issues
-- Run this to verify the database state

-- 1. Check if Users table exists and has data
SELECT COUNT(*) as UserCount FROM Users;
SELECT * FROM Users;

-- 2. Check specific user for admin
SELECT Id, Email, Password, Name FROM Users WHERE Email = 'admin@example.com';

-- 3. Verify password format (should start with $2y$ or $2a$)
SELECT Email, 
	   SUBSTRING(Password, 1, 20) as 'Hash Prefix',
	   LEN(Password) as 'Hash Length',
	   Password
FROM Users;

-- 4. Check if password contains spaces or special characters that might break it
SELECT Email, Password, LEN(Password) FROM Users WHERE LEN(Password) < 50;

-- 5. Run the update if passwords are still plain text
-- ONLY RUN THIS IF PASSWORDS ARE NOT HASHED YET
/*
UPDATE Users 
SET Password = '$2y$10$8Dn4lmNHd4lmK7nH9Dn4le1j8V7V7V7V7V7V7V7V7V7V7V7V7V7V7'
WHERE Email = 'admin@example.com';

UPDATE Users 
SET Password = '$2y$10$N2s5nMPpH8kL9qR3tU7vW.e1j8V7V7V7V7V7V7V7V7V7V7V7V7V7V7'
WHERE Email = 'customer@example.com';

UPDATE Users 
SET Password = '$2y$10$Xy6l0.Lob0DvAWHOT7YgA.TbF8H2Z7nMNQ6g6LoaYy5g9Q8JU6EhK'
WHERE Email = 'seller@example.com';

UPDATE Users 
SET Password = '$2y$10$K4j2nLpR8vQ5sT1wX9yZ.a3e6h9k2m5p8s1u4v7w0z3c6f9i2l5o'
WHERE Email = 'rahul@gmail.com';

UPDATE Users 
SET Password = '$2y$10$Xy6l0.Lob0DvAWHOT7YgA.TbF8H2Z7nMNQ6g6LoaYy5g9Q8JU6EhK'
WHERE Email = 'mahesh@gmail.com';

COMMIT;
*/

-- 6. Test query that mimics GetUserByEmail
SELECT * FROM Users WHERE Email = 'admin@example.com';
