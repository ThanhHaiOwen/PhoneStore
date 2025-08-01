-- Thêm voucher test cho Lucky Wheel
INSERT INTO Vouchers (Code, Type, DiscountValue, MinOrderTotal, StartDate, EndDate, GlobalUsageLimit, PerUserUsageLimit, IsActive, UsedCount)
VALUES 
('LUCKY10K', 0, 10000, 100000, GETDATE(), DATEADD(month, 3, GETDATE()), 50, 1, 1, 0),
('LUCKY20K', 0, 20000, 200000, GETDATE(), DATEADD(month, 3, GETDATE()), 30, 1, 1, 0),
('LUCKY30K', 0, 30000, 300000, GETDATE(), DATEADD(month, 3, GETDATE()), 20, 1, 1, 0),
('LUCKY50K', 0, 50000, 500000, GETDATE(), DATEADD(month, 3, GETDATE()), 10, 1, 1, 0),
('LUCKY100K', 0, 100000, 1000000, GETDATE(), DATEADD(month, 3, GETDATE()), 5, 1, 1, 0),
('LUCKY5PERCENT', 1, 5, 100000, GETDATE(), DATEADD(month, 3, GETDATE()), 25, 1, 1, 0),
('LUCKY10PERCENT', 1, 10, 200000, GETDATE(), DATEADD(month, 3, GETDATE()), 15, 1, 1, 0),
('LUCKY15PERCENT', 1, 15, 500000, GETDATE(), DATEADD(month, 3, GETDATE()), 8, 1, 1, 0); 