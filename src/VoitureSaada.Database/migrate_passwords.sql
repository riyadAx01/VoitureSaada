-- Migration Script: Hash Existing Plaintext Passwords
-- This script is for reference only - passwords will be automatically upgraded on first login
-- Run this ONLY if you want to pre-hash existing passwords

USE VoitureSaada;
GO

-- NOTE: This is a reference script showing how passwords would be hashed
-- In the actual implementation, passwords are automatically upgraded when users log in
-- The PasswordHasher uses PBKDF2 with SHA256 (100,000 iterations)

-- Example of what a hashed password looks like:
-- Format: {salt}.{hash} (both Base64 encoded)
-- Example: "abc123def456..."...."xyz789uvw012..."

-- Current plaintext passwords in database:
-- admin0x0A: admin123
-- RiyadClient: 123456789

-- IMPORTANT: Do NOT run this script manually!
-- The application will automatically upgrade passwords on first login.

-- If you absolutely need to manually hash passwords, use this C# code:
/*
using VoitureSaada.Web.Services;

var hasher = new PasswordHasher();
string hashedAdmin = hasher.HashPassword("admin123");
string hashedClient = hasher.HashPassword("123456789");

Console.WriteLine($"Admin hash: {hashedAdmin}");
Console.WriteLine($"Client hash: {hashedClient}");

-- Then update manually:
UPDATE Users SET PasswordHash = '{hashedAdmin}' WHERE Username = 'admin0x0A';
UPDATE Users SET PasswordHash = '{hashedClient}' WHERE Username = 'RiyadClient';
*/

-- Verification query to check password format:
SELECT 
    Username, 
    Role,
    CASE 
        WHEN PasswordHash LIKE '%.%' THEN 'Hashed (Secure)'
        ELSE 'Plaintext (Will be upgraded on login)'
    END AS PasswordStatus,
    LEN(PasswordHash) as HashLength
FROM Users;

-- Expected results after migration:
-- - Plaintext passwords: ~10-20 characters
-- - Hashed passwords: ~90-100 characters with a dot separator
