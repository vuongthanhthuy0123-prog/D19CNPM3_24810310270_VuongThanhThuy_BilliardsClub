/* =====================================================================
   BÀI 6.8 - HỆ THỐNG QUẢN LÝ BÀN BIDA & DỊCH VỤ GIẢI TRÍ
   CSDL: BilliardsDB
   Mở file trong SQL Server Management Studio -> bấm Execute (F5)
   ===================================================================== */
USE master;
GO
IF DB_ID(N'BilliardsDB') IS NOT NULL
BEGIN
    ALTER DATABASE BilliardsDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE BilliardsDB;
END
GO
CREATE DATABASE BilliardsDB;
GO
USE BilliardsDB;
GO

/* ---------- 1.1. Danh sách bàn chơi ---------- */
CREATE TABLE BanBida
(
    MaBan      INT IDENTITY(1,1) PRIMARY KEY,
    TenBan     NVARCHAR(50)  NOT NULL,
    LoaiBan    NVARCHAR(30)  NULL,                 -- 'Pool (Lỗ)', 'Carom (Phăng)', 'Snooker'
    GiaTheoGio DECIMAL(18,2) NOT NULL CONSTRAINT CK_Ban_Gia CHECK (GiaTheoGio > 0),
    TrangThai  NVARCHAR(20)  NOT NULL CONSTRAINT DF_Ban_TrangThai DEFAULT N'Trống'
               CONSTRAINT CK_Ban_TrangThai CHECK (TrangThai IN (N'Trống', N'Đang chơi', N'Bảo trì'))
);
GO

/* ---------- 1.2. Đồ ăn, nước uống, phụ kiện ---------- */
CREATE TABLE MenuDichVu
(
    MaDV   INT IDENTITY(1,1) PRIMARY KEY,
    TenDV  NVARCHAR(100) NOT NULL,
    LoaiDV NVARCHAR(30)  NULL CONSTRAINT CK_DV_Loai CHECK (LoaiDV IN (N'Đồ uống', N'Đồ ăn', N'Phụ kiện')),
    DonGia DECIMAL(18,2) NOT NULL CONSTRAINT CK_DV_DonGia CHECK (DonGia >= 0),
    TonKho INT NOT NULL CONSTRAINT DF_DV_TonKho DEFAULT 0 CONSTRAINT CK_DV_TonKho CHECK (TonKho >= 0)
);
GO

/* ---------- 1.3. Hóa đơn tính tiền ---------- */
CREATE TABLE HoaDon
(
    MaHD        INT IDENTITY(1,1) PRIMARY KEY,
    MaBan       INT NOT NULL CONSTRAINT FK_HoaDon_Ban REFERENCES BanBida(MaBan),
    GioBatDau   DATETIME NOT NULL,
    GioKetThuc  DATETIME NULL,
    TienGioChoi DECIMAL(18,2) NOT NULL CONSTRAINT DF_HD_TienGio DEFAULT 0,
    TienDichVu  DECIMAL(18,2) NOT NULL CONSTRAINT DF_HD_TienDV DEFAULT 0,
    GiamGia     DECIMAL(18,2) NOT NULL CONSTRAINT DF_HD_GiamGia DEFAULT 0,
    TrangThai   BIT NOT NULL CONSTRAINT DF_HD_TrangThai DEFAULT 0      -- 0: đang mở, 1: đã thanh toán
);
GO

/* ---------- 1.4. Chi tiết dịch vụ gọi thêm ---------- */
CREATE TABLE ChiTietHoaDon
(
    MaHD    INT NOT NULL CONSTRAINT FK_CT_HoaDon REFERENCES HoaDon(MaHD),
    MaDV    INT NOT NULL CONSTRAINT FK_CT_DichVu REFERENCES MenuDichVu(MaDV),
    SoLuong INT NOT NULL CONSTRAINT CK_CT_SoLuong CHECK (SoLuong > 0),
    DonGia  DECIMAL(18,2) NOT NULL,                -- đơn giá tại thời điểm gọi món
    CONSTRAINT PK_ChiTietHoaDon PRIMARY KEY (MaHD, MaDV)
);
GO

/* =====================================================================
   DỮ LIỆU MẪU
   ===================================================================== */
INSERT INTO BanBida (TenBan, LoaiBan, GiaTheoGio, TrangThai) VALUES
(N'Bàn Lỗ 01',          N'Pool (Lỗ)',     60000,  N'Trống'),
(N'Bàn Lỗ 02',          N'Pool (Lỗ)',     60000,  N'Trống'),
(N'Bàn Lỗ 03',          N'Pool (Lỗ)',     60000,  N'Trống'),
(N'Bàn Lỗ 04',          N'Pool (Lỗ)',     60000,  N'Trống'),
(N'Bàn Carom 01',       N'Carom (Phăng)', 80000,  N'Trống'),
(N'Bàn Carom 02',       N'Carom (Phăng)', 80000,  N'Trống'),
(N'Bàn Carom 03',       N'Carom (Phăng)', 80000,  N'Trống'),
(N'Bàn Snooker VIP 01', N'Snooker',       120000, N'Trống'),
(N'Bàn Snooker VIP 02', N'Snooker',       120000, N'Trống'),
(N'Bàn Lỗ 05',          N'Pool (Lỗ)',     60000,  N'Bảo trì');

INSERT INTO MenuDichVu (TenDV, LoaiDV, DonGia, TonKho) VALUES
(N'Nước tăng lực Sting',   N'Đồ uống',  15000, 120),   -- 1
(N'Bia Tiger lon',         N'Đồ uống',  25000, 96),    -- 2
(N'Nước suối Aquafina',    N'Đồ uống',  10000, 150),   -- 3
(N'Trà đá',                N'Đồ uống',  5000,  300),   -- 4
(N'Cà phê sữa đá',         N'Đồ uống',  20000, 8),     -- 5  (sắp hết)
(N'Coca-Cola lon',         N'Đồ uống',  15000, 6),     -- 6  (sắp hết)
(N'Mì xào bò',             N'Đồ ăn',    45000, 40),    -- 7
(N'Mì tôm trứng',          N'Đồ ăn',    30000, 60),    -- 8
(N'Hướng dương rang',      N'Đồ ăn',    15000, 10),    -- 9  (sắp hết)
(N'Khô bò xé',             N'Đồ ăn',    35000, 4),     -- 10 (sắp hết)
(N'Thuê gậy Carbon',       N'Phụ kiện', 30000, 0),     -- 11 (không trừ kho)
(N'Phấn bida (hộp)',       N'Phụ kiện', 10000, 0),     -- 12
(N'Găng tay bida',         N'Phụ kiện', 20000, 0);     -- 13
GO

/* ---------- Lịch sử hóa đơn đã thanh toán trong 30 ngày gần đây (cho phân hệ thống kê) ---------- */
DECLARE @i INT = 0, @r INT, @gio INT, @phut INT, @maBan INT, @maHD INT, @gia DECIMAL(18,2),
        @bd DATETIME, @kt DATETIME, @tienGio DECIMAL(18,2), @ngay DATE;
WHILE @i < 260
BEGIN
    SET @ngay  = DATEADD(DAY, -1 - (@i % 30), CAST(GETDATE() AS DATE));
    SET @r     = ABS(CHECKSUM(NEWID())) % 10;
    -- Buổi tối đông khách nhất: 50% tối, 30% chiều, 20% sáng
    SET @gio   = CASE WHEN @r < 2 THEN 8 + ABS(CHECKSUM(NEWID())) % 4
                      WHEN @r < 5 THEN 12 + ABS(CHECKSUM(NEWID())) % 6
                      ELSE 18 + ABS(CHECKSUM(NEWID())) % 5 END;
    SET @maBan = 1 + ABS(CHECKSUM(NEWID())) % 9;
    SET @phut  = 20 + ABS(CHECKSUM(NEWID())) % 160;
    SET @bd    = DATEADD(MINUTE, ABS(CHECKSUM(NEWID())) % 60, DATEADD(HOUR, @gio, CAST(@ngay AS DATETIME)));
    SET @kt    = DATEADD(MINUTE, @phut, @bd);
    SELECT @gia = GiaTheoGio FROM BanBida WHERE MaBan = @maBan;
    SET @tienGio = CEILING(@phut / 15.0) * 0.25 * @gia;           -- làm tròn block 15 phút

    INSERT INTO HoaDon (MaBan, GioBatDau, GioKetThuc, TienGioChoi, TienDichVu, GiamGia, TrangThai)
    VALUES (@maBan, @bd, @kt, @tienGio, 0,
            CASE WHEN ABS(CHECKSUM(NEWID())) % 6 = 0 THEN ROUND(@tienGio * 0.1, -3) ELSE 0 END, 1);
    SET @maHD = SCOPE_IDENTITY();

    INSERT INTO ChiTietHoaDon (MaHD, MaDV, SoLuong, DonGia)
    SELECT TOP (1 + ABS(CHECKSUM(NEWID())) % 4) @maHD, MaDV, 1 + ABS(CHECKSUM(NEWID())) % 4, DonGia
    FROM MenuDichVu ORDER BY NEWID();

    UPDATE HoaDon SET TienDichVu = (SELECT SUM(SoLuong * DonGia) FROM ChiTietHoaDon WHERE MaHD = @maHD)
    WHERE MaHD = @maHD;
    SET @i = @i + 1;
END
GO

/* ---------- 2 bàn đang có khách chơi (hóa đơn chưa thanh toán) ---------- */
DECLARE @hd1 INT, @hd2 INT;
INSERT INTO HoaDon (MaBan, GioBatDau, TrangThai) VALUES (2, DATEADD(MINUTE, -47, GETDATE()), 0);
SET @hd1 = SCOPE_IDENTITY();
INSERT INTO HoaDon (MaBan, GioBatDau, TrangThai) VALUES (8, DATEADD(MINUTE, -95, GETDATE()), 0);
SET @hd2 = SCOPE_IDENTITY();
UPDATE BanBida SET TrangThai = N'Đang chơi' WHERE MaBan IN (2, 8);

INSERT INTO ChiTietHoaDon (MaHD, MaDV, SoLuong, DonGia) VALUES
(@hd1, 1, 2, 15000), (@hd1, 9, 1, 15000),
(@hd2, 2, 4, 25000), (@hd2, 7, 2, 45000), (@hd2, 11, 1, 30000);
GO

SELECT N'Đã tạo CSDL BilliardsDB thành công!' AS KetQua;
GO
