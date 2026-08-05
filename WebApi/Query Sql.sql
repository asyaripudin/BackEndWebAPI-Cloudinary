select * from Users

INSERT INTO Users
VALUES
('heny', '2025000001', 'admin123', 'Admin', 1, NULL, GETDATE()),
('bambang', '2025000002', '12345678', 'Staff', 1, NULL, GETDATE()),
('rita', '2025000003', '12345678', 'Staff', 1, NULL, GETDATE()),
('hendra', '2025000004', '12345678', 'Staff', 1, NULL, GETDATE()),
('putri', '2025000005', '12345678', 'Staff', 1, NULL, GETDATE()),
('sony', '2026000006', '12345678', 'Staff', 1, NULL, GETDATE()),
('dian', '2026000007', '12345678', 'Staff', 1, NULL, GETDATE()),
('jonathan', '2026000008', '12345678', 'Staff', 1, NULL, GETDATE()),
('wahyu', '2026000009', '12345678', 'Staff', 1, NULL, GETDATE()),
('cinthya', '2026000010', '12345678', 'Staff', 1, NULL, GETDATE());

update Users set IsActive=0 where Nik='2026000007'

select * from Karyawan;
update Karyawan set Status='Kawin' where Nik='2026000007'

