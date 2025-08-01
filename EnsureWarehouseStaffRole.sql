-- Script để đảm bảo role "WarehouseStaff" tồn tại trong hệ thống
-- Chạy script này trước khi sử dụng chức năng gán role

USE PhoneStore; -- Thay đổi tên database nếu cần

-- Kiểm tra và tạo role "WarehouseStaff" nếu chưa có
IF NOT EXISTS (SELECT 1 FROM AspNetRoles WHERE Name = 'WarehouseStaff')
BEGIN
    INSERT INTO AspNetRoles (Id, Name, NormalizedName, ConcurrencyStamp)
    VALUES (NEWID(), 'WarehouseStaff', 'WAREHOUSESTAFF', NEWID())
    
    PRINT '✅ Role "WarehouseStaff" đã được tạo thành công!'
END
ELSE
BEGIN
    PRINT 'ℹ️ Role "WarehouseStaff" đã tồn tại trong hệ thống.'
END

-- Hiển thị tất cả roles hiện có
PRINT '📋 Danh sách tất cả roles trong hệ thống:'
SELECT 
    Id,
    Name as 'Tên Role',
    NormalizedName as 'Tên Chuẩn Hóa'
FROM AspNetRoles
ORDER BY Name;

-- Hiển thị thống kê users theo role
PRINT '👥 Thống kê users theo role:'
SELECT 
    r.Name as 'Tên Role',
    COUNT(ur.UserId) as 'Số lượng Users'
FROM AspNetRoles r
LEFT JOIN AspNetUserRoles ur ON r.Id = ur.RoleId
GROUP BY r.Name, r.Id
ORDER BY r.Name; 