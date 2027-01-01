-- Check if passwords are actually hashed in the database
SELECT Email, Password, LEN(Password) as HashLength FROM Users;

-- Expected: Password should start with $2y$ or $2a$ and be ~60 characters
-- If passwords are still plain text or numbers, you need to run the update script

-- If passwords are NOT hashed yet, run this:
/*
UPDATE Users 
SET Password = '$2y$10$8Dn4lmNHd4lmK7nH9Dn4le1j8V7V7V7V7V7V7V7V7V7V7V7V7V7V7'
WHERE Email = 'admin@example.com';
*/
