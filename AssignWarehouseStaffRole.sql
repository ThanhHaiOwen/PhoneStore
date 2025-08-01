-- Script để gán role "WarehouseStaff" cho user
-- Thay đổi email và username theo user thực tế

USE PhoneStore; -- Thay đổi tên database nếu cần

-- Thay đổi email này thành email của user muốn gán role
DECLARE @UserEmail NVARCHAR(256) = 'warehouse@example.com'
DECLARE @RoleName NVARCHAR(256) = 'WarehouseStaff'

-- Tìm UserId và RoleId
DECLARE @UserId NVARCHAR(450)
DECLARE @RoleId NVARCHAR(450)

-- Lấy UserId
SELECT @UserId = Id FROM AspNetUsers WHERE Email = @UserEmail

-- Lấy RoleId
SELECT @RoleId = Id FROM AspNetRoles WHERE Name = @RoleName

-- Kiểm tra xem user đã có role này chưa
IF EXISTS (SELECT 1 FROM AspNetUserRoles WHERE UserId = @UserId AND RoleId = @RoleId)
BEGIN
    PRINT 'ℹ️ User đã có role "WarehouseStaff" rồi.'
END
ELSE
BEGIN
    -- Gán role cho user
    INSERT INTO AspNetUserRoles (UserId, RoleId)
    VALUES (@UserId, @RoleId)
    
    PRINT '✅ Đã gán role "WarehouseStaff" cho user thành công!'
END

-- Hiển thị thông tin user và role
PRINT '📋 Thông tin user và role:'
SELECT 
    u.Email as 'Email',
    u.UserName as 'Username',
    r.Name as 'Role'
FROM AspNetUsers u
INNER JOIN AspNetUserRoles ur ON u.Id = ur.UserId
INNER JOIN AspNetRoles r ON ur.RoleId = r.Id
WHERE u.Email = @UserEmail
ORDER BY r.Name; 