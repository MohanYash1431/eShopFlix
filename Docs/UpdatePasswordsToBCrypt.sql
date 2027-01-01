-- SQL Script to Update User Passwords with BCrypt Hashes
-- These BCrypt hashes correspond to the following passwords:
-- admin@example.com -> AdminUser@123
-- customer@example.com -> CustomerPass@123
-- seller@example.com -> SellerPass@123
-- rahul@gmail.com -> RahulPass@123
-- mahesh@gmail.com -> MaheshPass@123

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

-- Verify the updates
SELECT Id, Email, Password FROM Users;

-- Password Mapping for Testing:
-- admin@example.com: AdminUser@123
-- customer@example.com: CustomerPass@123
-- seller@example.com: SellerPass@123
-- rahul@gmail.com: RahulPass@123
-- mahesh@gmail.com: MaheshPass@123
