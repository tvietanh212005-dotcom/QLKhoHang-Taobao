/* =====================================================================
   ĐỒ ÁN HỌC PHẦN 2 - ĐỀ SỐ 02
   Xây dựng phần mềm quản lý kho hàng nhập từ Taobao, Tmall
   Sinh viên: Trần Việt Anh - Lớp K47TP
   Tệp: kịch bản tạo CSDL QLKhoHangTaobao (SQL Server)

   CÁCH CHẠY
   - Mở tệp này trong SQL Server Management Studio (SSMS).
   - Kết nối tới máy chủ (ví dụ .\SQLEXPRESS), nhấn F5 để chạy toàn bộ.
   - Chạy xong, hai bảng kết quả ở cuối tệp phải đúng như ghi chú.

   !!! CẢNH BÁO !!!
   Kịch bản này XÓA CSDL QLKhoHangTaobao nếu nó đã tồn tại, rồi tạo
   lại từ đầu cùng dữ liệu mẫu. Mọi dữ liệu đang có trong CSDL đó sẽ MẤT.
   ===================================================================== */


/* ---------------------------------------------------------------------
   1. TẠO CSDL
   --------------------------------------------------------------------- */
USE master;
GO
IF DB_ID(N'QLKhoHangTaobao') IS NOT NULL
BEGIN
    ALTER DATABASE QLKhoHangTaobao SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE QLKhoHangTaobao;
END
GO
CREATE DATABASE QLKhoHangTaobao;
GO
USE QLKhoHangTaobao;
GO


/* ---------------------------------------------------------------------
   2. TẠO BẢNG (8 bảng). Mọi ràng buộc đều được đặt tên rõ ràng.
   --------------------------------------------------------------------- */
CREATE TABLE LoaiHang (
    MaLoai  INT IDENTITY(1,1) NOT NULL,
    TenLoai NVARCHAR(100)     NOT NULL,
    CONSTRAINT PK_LoaiHang         PRIMARY KEY (MaLoai),
    CONSTRAINT UQ_LoaiHang_TenLoai UNIQUE (TenLoai)
);

CREATE TABLE NhaCungCap (
    MaNCC   INT IDENTITY(1,1) NOT NULL,
    TenShop NVARCHAR(150)     NOT NULL,
    NenTang NVARCHAR(10)      NOT NULL,
    LienKet NVARCHAR(300)     NULL,
    GhiChu  NVARCHAR(300)     NULL,
    CONSTRAINT PK_NhaCungCap         PRIMARY KEY (MaNCC),
    CONSTRAINT CK_NhaCungCap_NenTang CHECK (NenTang IN (N'Taobao', N'Tmall'))
);

CREATE TABLE MatHang (
    MaMH        INT IDENTITY(1,1) NOT NULL,
    TenMH       NVARCHAR(200)     NOT NULL,
    MaLoai      INT               NOT NULL,
    MaNCC       INT               NOT NULL,
    DonViTinh   NVARCHAR(20)      NOT NULL CONSTRAINT DF_MatHang_DonViTinh   DEFAULT N'Cái',
    GiaNhapCNY  DECIMAL(18,2)     NOT NULL,
    GiaBan      DECIMAL(18,0)     NOT NULL,
    SoLuongTon  INT               NOT NULL CONSTRAINT DF_MatHang_SoLuongTon  DEFAULT 0,
    NgayCapNhat DATETIME          NOT NULL CONSTRAINT DF_MatHang_NgayCapNhat DEFAULT GETDATE(),
    CONSTRAINT PK_MatHang            PRIMARY KEY (MaMH),
    CONSTRAINT FK_MatHang_LoaiHang   FOREIGN KEY (MaLoai) REFERENCES LoaiHang(MaLoai),
    CONSTRAINT FK_MatHang_NhaCungCap FOREIGN KEY (MaNCC)  REFERENCES NhaCungCap(MaNCC),
    CONSTRAINT CK_MatHang_GiaNhapCNY CHECK (GiaNhapCNY >= 0),
    CONSTRAINT CK_MatHang_GiaBan     CHECK (GiaBan >= 0),
    CONSTRAINT CK_MatHang_SoLuongTon CHECK (SoLuongTon >= 0)
);

CREATE TABLE KhachHang (
    MaKH   INT IDENTITY(1,1) NOT NULL,
    TenKH  NVARCHAR(100)     NOT NULL,
    SDT    VARCHAR(15)       NULL,
    DiaChi NVARCHAR(250)     NULL,
    Email  VARCHAR(100)      NULL,
    CONSTRAINT PK_KhachHang PRIMARY KEY (MaKH)
);

CREATE TABLE PhieuNhap (
    MaPN         INT IDENTITY(1,1) NOT NULL,
    NgayNhap     DATE              NOT NULL CONSTRAINT DF_PhieuNhap_NgayNhap     DEFAULT GETDATE(),
    MaNCC        INT               NOT NULL,
    TyGia        DECIMAL(18,2)     NOT NULL,
    PhiVanChuyen DECIMAL(18,0)     NOT NULL CONSTRAINT DF_PhieuNhap_PhiVanChuyen DEFAULT 0,
    MaVanDon     NVARCHAR(50)      NULL,
    GhiChu       NVARCHAR(300)     NULL,
    CONSTRAINT PK_PhieuNhap            PRIMARY KEY (MaPN),
    CONSTRAINT FK_PhieuNhap_NhaCungCap FOREIGN KEY (MaNCC) REFERENCES NhaCungCap(MaNCC),
    CONSTRAINT CK_PhieuNhap_TyGia      CHECK (TyGia > 0)
);

CREATE TABLE ChiTietPhieuNhap (
    MaPN      INT           NOT NULL,
    MaMH      INT           NOT NULL,
    SoLuong   INT           NOT NULL,
    DonGiaCNY DECIMAL(18,2) NOT NULL,
    CONSTRAINT PK_ChiTietPhieuNhap PRIMARY KEY (MaPN, MaMH),
    CONSTRAINT FK_CTPN_PhieuNhap   FOREIGN KEY (MaPN) REFERENCES PhieuNhap(MaPN),
    CONSTRAINT FK_CTPN_MatHang     FOREIGN KEY (MaMH) REFERENCES MatHang(MaMH),
    CONSTRAINT CK_CTPN_SoLuong     CHECK (SoLuong > 0),
    CONSTRAINT CK_CTPN_DonGiaCNY   CHECK (DonGiaCNY >= 0)
);

CREATE TABLE PhieuXuat (
    MaPX     INT IDENTITY(1,1) NOT NULL,
    NgayXuat DATE              NOT NULL CONSTRAINT DF_PhieuXuat_NgayXuat DEFAULT GETDATE(),
    MaKH     INT               NOT NULL,
    GhiChu   NVARCHAR(300)     NULL,
    CONSTRAINT PK_PhieuXuat           PRIMARY KEY (MaPX),
    CONSTRAINT FK_PhieuXuat_KhachHang FOREIGN KEY (MaKH) REFERENCES KhachHang(MaKH)
);

CREATE TABLE ChiTietPhieuXuat (
    MaPX      INT           NOT NULL,
    MaMH      INT           NOT NULL,
    SoLuong   INT           NOT NULL,
    DonGiaBan DECIMAL(18,0) NOT NULL,
    CONSTRAINT PK_ChiTietPhieuXuat PRIMARY KEY (MaPX, MaMH),
    CONSTRAINT FK_CTPX_PhieuXuat   FOREIGN KEY (MaPX) REFERENCES PhieuXuat(MaPX),
    CONSTRAINT FK_CTPX_MatHang     FOREIGN KEY (MaMH) REFERENCES MatHang(MaMH),
    CONSTRAINT CK_CTPX_SoLuong     CHECK (SoLuong > 0),
    CONSTRAINT CK_CTPX_DonGiaBan   CHECK (DonGiaBan >= 0)
);
GO


/* ---------------------------------------------------------------------
   3. TRIGGER TỰ CẬP NHẬT TỒN KHO
   - Mỗi lệnh INSERT/UPDATE/DELETE trên bảng chi tiết chỉ kích hoạt trigger
     MỘT lần cho cả lô dòng (bảng inserted/deleted), nên trigger gộp theo
     mặt hàng rồi cập nhật tồn kho một lượt.
   - Phiếu nhập: dòng thêm vào làm tồn TĂNG, dòng bị xóa làm tồn GIẢM.
   - Phiếu xuất: ngược lại.
   - Nếu tồn kho sắp âm, ràng buộc CK_MatHang_SoLuongTon (SoLuongTon >= 0)
     báo lỗi 547 và toàn bộ lệnh bị hoàn tác.
   --------------------------------------------------------------------- */
CREATE TRIGGER trg_CTPN_TonKho ON ChiTietPhieuNhap
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE mh
    SET mh.SoLuongTon  = mh.SoLuongTon + d.Delta,
        mh.NgayCapNhat = GETDATE()
    FROM MatHang mh
    JOIN (SELECT MaMH, SUM(Delta) AS Delta
          FROM (SELECT MaMH,  SoLuong AS Delta FROM inserted
                UNION ALL
                SELECT MaMH, -SoLuong        FROM deleted) x
          GROUP BY MaMH) d ON mh.MaMH = d.MaMH;
END
GO

CREATE TRIGGER trg_CTPX_TonKho ON ChiTietPhieuXuat
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE mh
    SET mh.SoLuongTon  = mh.SoLuongTon + d.Delta,
        mh.NgayCapNhat = GETDATE()
    FROM MatHang mh
    JOIN (SELECT MaMH, SUM(Delta) AS Delta
          FROM (SELECT MaMH, -SoLuong AS Delta FROM inserted
                UNION ALL
                SELECT MaMH,  SoLuong        FROM deleted) x
          GROUP BY MaMH) d ON mh.MaMH = d.MaMH;
END
GO


/* ---------------------------------------------------------------------
   4. DỮ LIỆU MẪU
   Mặt hàng được tạo với tồn kho 0; tồn kho tăng/giảm nhờ trigger khi
   thêm các phiếu nhập và phiếu xuất ở dưới.
   --------------------------------------------------------------------- */
INSERT INTO LoaiHang(TenLoai) VALUES
(N'Đồ gia dụng'),
(N'Phụ kiện điện thoại'),
(N'Thời trang'),
(N'Đồ chơi');

INSERT INTO NhaCungCap(TenShop, NenTang, LienKet) VALUES
(N'Shop Gia Dụng Quảng Châu', N'Taobao', N'https://taobao.com/shop-demo-1'),
(N'Phụ Kiện Số Chính Hãng',   N'Tmall',  N'https://tmall.com/shop-demo-2'),
(N'Thời Trang Hàng Châu',     N'Taobao', N'https://taobao.com/shop-demo-3');

INSERT INTO MatHang(TenMH, MaLoai, MaNCC, DonViTinh, GiaNhapCNY, GiaBan) VALUES
(N'Nồi chiên không dầu 5L', 1, 1, N'Cái', 180.00, 950000),
(N'Ốp lưng trong suốt',     2, 2, N'Cái',   6.50,  45000),
(N'Sạc nhanh 65W',          2, 2, N'Cái',  38.00, 220000),
(N'Áo khoác gió nam',       3, 3, N'Cái',  55.00, 320000),
(N'Mô hình xe đồ chơi',     4, 1, N'Cái',  15.00,  95000);

INSERT INTO KhachHang(TenKH, SDT, DiaChi, Email) VALUES
(N'Nguyễn Văn An', '0901234567', N'Cầu Giấy, Hà Nội',   'an@example.com'),
(N'Trần Thị Bình', '0912345678', N'Đống Đa, Hà Nội',    'binh@example.com'),
(N'Lê Minh Châu',  '0923456789', N'Thanh Xuân, Hà Nội', NULL);

-- 3 phiếu nhập (tỷ giá mẫu 3600 VND cho 1 CNY)
INSERT INTO PhieuNhap(NgayNhap, MaNCC, TyGia, PhiVanChuyen, MaVanDon) VALUES
('20261020', 1, 3600, 450000, N'SF0001'),
('20261022', 2, 3600, 200000, N'SF0002'),
('20261024', 3, 3600, 300000, N'SF0003');

INSERT INTO ChiTietPhieuNhap(MaPN, MaMH, SoLuong, DonGiaCNY) VALUES
(1, 1,  20, 180.00),
(1, 5,  50,  15.00),
(2, 2, 100,   6.50),
(2, 3,  40,  38.00),
(3, 4,  30,  55.00);

-- 3 phiếu xuất
INSERT INTO PhieuXuat(NgayXuat, MaKH) VALUES
('20261025', 1),
('20261028', 2),
('20261101', 1);

INSERT INTO ChiTietPhieuXuat(MaPX, MaMH, SoLuong, DonGiaBan) VALUES
(1, 1,  2, 950000),
(1, 3,  3, 220000),
(2, 2, 10,  45000),
(2, 4,  2, 320000),
(3, 5,  5,  95000),
(3, 3,  1, 220000);
GO


/* ---------------------------------------------------------------------
   5. KIỂM TRA NHANH SAU KHI CHẠY
   --------------------------------------------------------------------- */
-- Kết quả đúng: tồn kho lần lượt 18 / 90 / 36 / 28 / 45
SELECT MaMH, TenMH, SoLuongTon FROM MatHang ORDER BY MaMH;

-- Kết quả đúng: PhieuNhap 3, ChiTietPhieuNhap 5, PhieuXuat 3, ChiTietPhieuXuat 6
SELECT 'PhieuNhap' AS Bang, COUNT(*) AS SoDong FROM PhieuNhap
UNION ALL SELECT 'ChiTietPhieuNhap', COUNT(*) FROM ChiTietPhieuNhap
UNION ALL SELECT 'PhieuXuat',        COUNT(*) FROM PhieuXuat
UNION ALL SELECT 'ChiTietPhieuXuat', COUNT(*) FROM ChiTietPhieuXuat;
GO
