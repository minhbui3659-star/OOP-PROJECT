# Hệ thống Quản lý bảo trì thiết bị

Bài tập lớn học phần Lập trình hướng đối tượng (MI4090): quản lý thiết bị, lịch bảo trì định kỳ, báo hỏng, lệnh công việc và kho phụ tùng.
Công nghệ: .NET 10, ASP.NET Core MVC (Razor), lưu file JSON bằng `System.Text.Json`, kiểm thử bằng xUnit, Bootstrap 5 chạy cục bộ (không CDN).

## Kiến trúc và mẫu thiết kế

- **4 tầng theo DIP:** Giao diện (`Views`, `ViewModels`) → Điều khiển (`Controllers`) → Nghiệp vụ (`Models`, `Services`, `Interfaces`) → Dữ liệu (`Repositories`, `Data`). Mọi interface, kể cả `IRepository<T>`, nằm ở tầng Nghiệp vụ.
- **Strategy:** `IScheduleCalculationStrategy` với `CalendarDaysStrategy` (theo ngày), `OperatingHoursStrategy` (theo giờ vận hành) và `CalendarMonthsStrategy` (theo tháng dương lịch). Thêm cách tính mới chỉ cần một lớp và một dòng đăng ký DI.
- **Factory Method:** `WorkOrderCreator` (abstract) với `PreventiveWorkOrderCreator` và `CorrectiveWorkOrderCreator`.
- **Repository:** `JsonRepository<T>` đọc và ghi 8 file JSON, mỗi lần đọc trả đối tượng mới.

```text
EquipmentMaintenanceWeb/      ứng dụng Web MVC
EquipmentMaintenance.Tests/   153 ca kiểm thử xUnit (UT-01 → UT-15)
docs/                         đặc tả SPEC.md và 16 hình sơ đồ
```

## Chạy và kiểm thử

Cần .NET SDK 10. Chạy từ thư mục gốc repo:

```powershell
dotnet run --project EquipmentMaintenanceWeb
```

Mở `http://localhost:5000`. Nếu cổng 5000 đã bị chiếm, thêm `--urls http://localhost:5001`.

```powershell
dotnet test
```

## Đóng gói bản chạy độc lập (Windows x64)

Máy chạy không cần cài .NET:

```powershell
dotnet publish EquipmentMaintenanceWeb -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o publish
cd publish
.\EquipmentMaintenanceWeb.exe
```

Chạy `.exe` ngay trong thư mục `publish/` (nhấp đúp cũng được) để ứng dụng tìm thấy `wwwroot/` và `Data/`. Trình duyệt mặc định sẽ tự mở trang đăng nhập; nếu không, tự mở `http://localhost:5000`.

## Đăng nhập và demo

Đăng nhập không mật khẩu, chỉ chọn vai trò:

- `MaintenanceManager` (Quản lý bảo trì): danh mục, lịch, giao và hủy lệnh, kho, báo cáo.
- `Technician` (Kỹ thuật viên): chọn thêm một người từ `Tech-01` đến `Tech-05`, chỉ thao tác lệnh của mình.
- `Operator` (Nhân viên vận hành): nhập tên hiển thị, gửi phiếu báo hỏng.

Kịch bản demo trên dữ liệu mẫu:

- **DEMO-01:** Operator báo hỏng `EQ-03` → tự sinh phiếu `BR-007` và lệnh sửa chữa `WO-013` → Manager giao `Tech-02` → `Tech-02` bắt đầu, hoàn thành, ghi 2 phụ tùng → `EQ-03` về Đang hoạt động, kho giảm.
- **DEMO-02:** `Tech-02` mở Hoàn thành lệnh `WO-008` (đã giao, chưa bắt đầu) → bị chặn, báo lỗi chuyển trạng thái.
- **DEMO-03:** `Tech-02` hoàn thành `WO-007`, nhập 2 dòng `SP-07` × 3 và × 2 (kho còn 3) → bị chặn vì không đủ phụ tùng, không file nào thay đổi.

## Khôi phục dữ liệu mẫu

Ứng dụng ghi vào bản sao `Data/` cạnh file chạy, không ghi vào `EquipmentMaintenanceWeb/Data/`. Muốn demo lại từ đầu, tắt ứng dụng rồi chép đè:

```powershell
Copy-Item EquipmentMaintenanceWeb\Data\*.json EquipmentMaintenanceWeb\bin\Debug\net10.0\Data -Force
```

Với bản đóng gói, chép đè vào `publish\Data` thay cho thư mục `bin\...\Data`.
