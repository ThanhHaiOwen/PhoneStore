-- Script kiểm tra và tạo role "User" cho khách hàng
-- Chạy script này trong SQL Server Management Studio hoặc Azure Data Studio

USE PhoneStore; -- Thay đổi tên database nếu cần

-- Kiểm tra xem role "User" đã tồn tại chưa
IF NOT EXISTS (SELECT 1 FROM AspNetRoles WHERE Name = 'User')
BEGIN
    -- Tạo role "User" cho khách hàng
    INSERT INTO AspNetRoles (Id, Name, NormalizedName, ConcurrencyStamp)
    VALUES (NEWID(), 'User', 'USER', NEWID())
    
    PRINT '✅ Role "User" đã được tạo thành công cho khách hàng!'
END
ELSE
BEGIN
    PRINT 'ℹ️ Role "User" đã tồn tại trong hệ thống.'
END

-- Kiểm tra xem role "Admin" đã tồn tại chưa
IF NOT EXISTS (SELECT 1 FROM AspNetRoles WHERE Name = 'Admin')
BEGIN
    -- Tạo role "Admin" cho quản trị viên
    INSERT INTO AspNetRoles (Id, Name, NormalizedName, ConcurrencyStamp)
    VALUES (NEWID(), 'Admin', 'ADMIN', NEWID())
    
    PRINT '✅ Role "Admin" đã được tạo thành công cho quản trị viên!'
END
ELSE
BEGIN
    PRINT 'ℹ️ Role "Admin" đã tồn tại trong hệ thống.'
END

-- Hiển thị tất cả roles hiện có
PRINT '📋 Danh sách tất cả roles trong hệ thống:'
SELECT 
    Id,
    Name as 'Tên Role',
    NormalizedName as 'Tên Chuẩn Hóa',
    ConcurrencyStamp as 'Concurrency Stamp'
FROM AspNetRoles
ORDER BY Name;

-- Kiểm tra số lượng users trong từng role
PRINT '👥 Thống kê users theo role:'
SELECT 
    r.Name as 'Tên Role',
    COUNT(ur.UserId) as 'Số lượng Users'
FROM AspNetRoles r
LEFT JOIN AspNetUserRoles ur ON r.Id = ur.RoleId
GROUP BY r.Name, r.Id
ORDER BY r.Name; 