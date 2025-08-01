-- Script để thêm role "WarehouseStaff" (Nhân viên kho) vào bảng AspNetRoles
-- Chạy script này trong SQL Server Management Studio hoặc Azure Data Studio

USE PhoneStore; -- Thay đổi tên database nếu cần

-- Kiểm tra xem role "WarehouseStaff" đã tồn tại chưa
IF NOT EXISTS (SELECT 1 FROM AspNetRoles WHERE Name = 'WarehouseStaff')
BEGIN
    -- Thêm role "WarehouseStaff" vào bảng AspNetRoles
    INSERT INTO AspNetRoles (Id, Name, NormalizedName, ConcurrencyStamp)
    VALUES (NEWID(), 'WarehouseStaff', 'WAREHOUSESTAFF', NEWID())
    
    PRINT '✅ Role "WarehouseStaff" (Nhân viên kho) đã được tạo thành công!'
END
ELSE
BEGIN
    PRINT 'ℹ️ Role "WarehouseStaff" (Nhân viên kho) đã tồn tại trong hệ thống.'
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