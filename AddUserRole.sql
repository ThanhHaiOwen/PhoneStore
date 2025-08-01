-- Script để thêm role "User" (khách hàng) vào bảng AspNetRoles
-- Kiểm tra xem role "User" đã tồn tại chưa
IF NOT EXISTS (SELECT 1 FROM AspNetRoles WHERE Name = 'User')
BEGIN
    -- Thêm role "User" vào bảng AspNetRoles
    INSERT INTO AspNetRoles (Id, Name, NormalizedName, ConcurrencyStamp)
    VALUES (NEWID(), 'User', 'USER', NEWID())
    
    PRINT 'Role "User" đã được thêm thành công!'
END
ELSE
BEGIN
    PRINT 'Role "User" đã tồn tại trong database.'
END

-- Hiển thị tất cả roles hiện có
SELECT Id, Name, NormalizedName FROM AspNetRoles 