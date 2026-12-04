# BÀI 6.8: HỆ THỐNG QUẢN LÝ BÀN BIDA & DỊCH VỤ GIẢI TRÍ (BILLIARDS CLUB MANAGEMENT SYSTEM)

## MỤC 1: THÔNG TIN SINH VIÊN

- **Họ và tên sinh viên:** Vương Thanh Thúy
- **Mã sinh viên:** 24810310270
- **Lớp:** D19CNPM3

## MỤC 2: BÁO CÁO TỔNG KẾT

### Công nghệ sử dụng
- C# WinForms - .NET 10 (`net10.0-windows`), SQL Server, thư viện `Microsoft.Data.SqlClient`.
- Kiến trúc 3 lớp **DTO - DAL - BUS - GUI**. Mọi câu lệnh SQL đều dùng `SqlParameter` (chống SQL Injection).

### Chức năng đã hoàn thành
| Yêu cầu | Cách thực hiện |
|---|---|
| Sơ đồ bàn trực quan | Đọc bảng `BanBida`, **sinh Button động** vào `FlowLayoutPanel`. Màu: Trống `#28A745`, Đang chơi `#DC3545`, Bảo trì `#6C757D` (khóa nút Mở bàn) |
| Đếm giờ thời gian thực | `System.Windows.Forms.Timer` cập nhật thời gian đã chơi **mỗi giây** trên từng bàn |
| Mở bàn | `SqlTransaction`: tạo `HoaDon` (`GioBatDau = GETDATE()`, `TrangThai = 0`) + đổi bàn sang "Đang chơi" |
| Chuyển bàn (nâng cao) | `SqlTransaction`: đổi `MaBan` của hóa đơn đang mở + đảo trạng thái 2 bàn |
| Gọi món (Disconnected Model) | `SqlDataAdapter` nạp `ChiTietHoaDon` vào `DataTable`, hiển thị lên `DataGridView` (`AutoGenerateColumns = false`). Thêm món cộng dồn số lượng, giảm / xóa món, `SqlCommandBuilder` + `adapter.Update()` |
| Kiểm tra tồn kho | Không cho gọi Đồ ăn / Đồ uống vượt quá `TonKho` |
| Thanh toán | Hộp thoại xác nhận: tiền giờ (làm tròn block 15 phút **hoặc** chính xác theo phút), tiền dịch vụ, giảm giá (Giờ vàng / VIP / tự nhập), tổng tiền |
| Toàn vẹn dữ liệu | `SqlTransaction` ở `HoaDonDAL`: cập nhật hóa đơn → trừ kho (bỏ qua "Phụ kiện") → trả bàn về "Trống" → `Commit()`; lỗi bất kỳ → `Rollback()` |
| Báo cáo 3.1 | KPI: Tổng doanh thu, Tiền giờ, Tiền dịch vụ, Số lượt khách + bảng doanh thu theo ngày + biểu đồ cột chồng & biểu đồ tròn tỷ trọng |
| Báo cáo 3.2 | Tổng giờ chơi & doanh thu theo từng bàn, theo loại bàn; số hóa đơn theo khung giờ Sáng / Chiều / Tối + biểu đồ |
| Báo cáo 3.3 | Top 5 dịch vụ bán chạy (`SqlDataReader`); cảnh báo hàng có `TonKho <= 10` tô đỏ bằng `CellFormatting`; nút **Xuất báo cáo nhập hàng (CSV)** |
| Quản lý menu | Thêm / sửa / xóa món, nhập thêm hàng vào kho |

> Biểu đồ được tự vẽ bằng GDI+ (`GUI/BieuDo`) vì thư viện `System.Windows.Forms.DataVisualization` không có sẵn trên .NET 10.

### Cấu trúc thư mục
```
D19CNPM3_24810310270_VuongThanhThuy_BilliardsClub/
├── .gitignore
├── README.md
├── Database/ScriptDB.sql      # Tạo CSDL BilliardsDB + dữ liệu mẫu
├── docs/                      # 5 ảnh chụp màn hình
└── src/
    ├── BilliardsClub.sln
    ├── DTO/   BanBidaDTO, MenuDichVuDTO, HoaDonDTO, ChiTietHoaDonDTO, ThongKeDTO
    ├── DAL/   DBConnection, BanBidaDAL, MenuDichVuDAL, ChiTietHoaDonDAL, HoaDonDAL (SqlTransaction), ThongKeDAL
    ├── BUS/   BanBidaBUS, MenuDichVuBUS, HoaDonBUS, ThongKeBUS
    └── GUI/   frmMain, frmThanhToan, frmStatistics, frmQuanLyMenu
```

## MỤC 3: HƯỚNG DẪN CHẠY

1. Mở **SQL Server Management Studio**, mở file `Database/ScriptDB.sql` và bấm **Execute (F5)** để tạo CSDL `BilliardsDB` kèm dữ liệu mẫu (10 bàn, 13 món, ~260 hóa đơn trong 30 ngày, 2 bàn đang chơi).
2. Mở file `src/BilliardsClub.sln` bằng **Visual Studio 2022** (cần .NET 10 SDK), bấm **F5**.
3. Chương trình tự dò SQL Server (`.\SQLEXPRESS`, `.`, `(localdb)\MSSQLLocalDB`, `localhost`). Nếu tên server khác, sửa chuỗi kết nối trong `src/App.config`.

## MỤC 4: HÌNH ẢNH KẾT QUẢ CÁC MÀN HÌNH CHỨC NĂNG

### 1. Sơ đồ bàn trực quan (Trống / Đang chơi / Bảo trì / Đếm giờ)
<img width="1917" height="1020" alt="image" src="https://github.com/user-attachments/assets/613222d9-e8e4-471b-b644-c62dae77285b" />

### 2. Gọi đồ uống / Thuê phụ kiện & DataGridView
<img width="1917" height="1017" alt="image" src="https://github.com/user-attachments/assets/d7f54e00-1e0b-4275-8eb9-936c8f8a6b8e" />

### 3. Xác nhận thanh toán & tính tiền tự động
<img width="1917" height="1020" alt="image" src="https://github.com/user-attachments/assets/6c0df5e4-151e-4649-87b1-ab1b9545be0a" />
<img width="1917" height="1018" alt="image" src="https://github.com/user-attachments/assets/575d141b-a0de-4ef9-b77b-fa962cb4c677" />

### 4. Báo cáo cơ cấu doanh thu & hiệu suất bàn
<img width="1917" height="1017" alt="image" src="https://github.com/user-attachments/assets/78edd84d-694b-4344-9af2-07a82aab4066" />
<img width="1917" height="1020" alt="image" src="https://github.com/user-attachments/assets/88e243f7-526e-41a4-9af3-fc6f9c31a77a" />

### 5. Thống kê dịch vụ bán chạy & cảnh báo tồn kho
<img width="1917" height="1016" alt="image" src="https://github.com/user-attachments/assets/1e80b41e-8065-4427-82ba-8553bc1b16b1" />

## MỤC 5: VIDEO CHẠY DEMO

🎬 Link video: *(dán link Google Drive hoặc YouTube vào đây)*
