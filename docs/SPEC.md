# SPEC — EquipmentMaintenanceWeb

Đặc tả kỹ thuật, nguồn chân lý duy nhất cho Giai đoạn 3–4. Khớp với thiết kế đã duyệt ngày 19/12/2026 (Bước 1–13) và báo cáo Word. Mọi tên trong tệp này là tên chính xác phải dùng trong code. Các sơ đồ đã duyệt nằm trong `docs/diagrams/` (`HinhNN_*.svg` và `.png`): Hình 10 Package, Hình 11 Class, Hình 12–13 Sequence, Hình 14 State, Hình 15 Strategy, Hình 16 Factory Method.

Mục lục: 1 Phạm vi · 2 Cây thư mục · 3 Truy vết BFD ↔ Controller ↔ Service · 4 Models · 5 Enums, Exceptions, Interfaces, Options · 6 Quy tắc nghiệp vụ · 7 Repository và JSON · 8 Phân quyền · 9 Giao dịch UC-03, UC-05 · 10 Design Pattern · 11 Dữ liệu mẫu · 12 Unit Test · 13 Đóng gói

---

## 1. Phạm vi

Ứng dụng Web quản lý thiết bị, lập lịch bảo trì định kỳ, tiếp nhận báo hỏng, giao lệnh công việc cho kỹ thuật viên và theo dõi phụ tùng tiêu hao. Không quản lý lương, mua hàng, hóa đơn.

3 tác nhân (`UserRole`): `MaintenanceManager` (Quản lý bảo trì), `Technician` (Kỹ thuật viên), `Operator` (Nhân viên vận hành, người báo hỏng).

Kho dữ liệu: D1 `EquipmentAssets.json`, D2 `MaintenanceSchedules.json`, D3 `WorkOrders.json` (nhúng `UsedParts`), D4 `Technicians.json`, D5 `SpareParts.json`, D6 `BreakdownReports.json`, cùng 2 kho phụ `Locations.json`, `Suppliers.json`.

---

## 2. Cây thư mục

```text
EquipmentMaintenance.slnx
README.md                                hướng dẫn chạy, kiểm thử, đóng gói
EquipmentMaintenanceWeb/
├── Models/                              [Tầng 3]
│   ├── EquipmentAsset.cs                (abstract)
│   ├── ElectricalEquipment.cs
│   ├── MechanicalEquipment.cs
│   ├── WorkOrder.cs                     (abstract)
│   ├── PreventiveWorkOrder.cs
│   ├── CorrectiveWorkOrder.cs
│   ├── SparePartUsage.cs                (nhúng trong WorkOrder)
│   ├── MaintenanceSchedule.cs
│   ├── BreakdownReport.cs
│   ├── Technician.cs
│   ├── SparePart.cs
│   ├── Location.cs
│   └── Supplier.cs
├── Enums/                               [Tầng 3]
│   ├── EquipmentStatus.cs
│   ├── WorkOrderStatus.cs
│   ├── ScheduleCycleType.cs
│   ├── BreakdownSeverity.cs
│   └── UserRole.cs
├── Exceptions/                          [Tầng 3]
│   ├── DomainValidationException.cs
│   ├── InvalidEquipmentException.cs
│   ├── InvalidStateTransitionException.cs
│   ├── InsufficientSparePartException.cs
│   ├── TechnicianWorkloadExceededException.cs
│   └── WorkOrderAccessDeniedException.cs
├── Interfaces/                          [Tầng 3 — mọi interface]
│   ├── IEntity.cs
│   ├── IValidatable.cs
│   ├── IRepository.cs                   (IRepository<T>)
│   ├── IScheduleCalculationStrategy.cs
│   ├── IEquipmentService.cs
│   ├── IScheduleService.cs
│   ├── IBreakdownService.cs             (+ record BreakdownSubmissionResult)
│   ├── IWorkOrderService.cs             (+ record UsedPartRequest)
│   ├── IReportService.cs                (+ record MostFailedEquipmentItem, MonthlySparePartCostItem)
│   ├── ITechnicianService.cs
│   ├── ICatalogService.cs
│   └── ISparePartService.cs
├── Services/                            [Tầng 3]
│   ├── EquipmentService.cs
│   ├── ScheduleService.cs
│   ├── BreakdownService.cs
│   ├── WorkOrderService.cs
│   ├── ReportService.cs
│   ├── TechnicianService.cs
│   ├── CatalogService.cs
│   ├── SparePartService.cs
│   ├── IdGenerator.cs                   (internal static, sinh mã MS-, BR-, WO-; §6)
│   ├── Strategies/
│   │   ├── CalendarDaysStrategy.cs
│   │   ├── OperatingHoursStrategy.cs
│   │   └── CalendarMonthsStrategy.cs    (mở rộng: theo tháng dương lịch)
│   └── Factories/
│       ├── WorkOrderCreator.cs          (abstract)
│       ├── PreventiveWorkOrderCreator.cs
│       └── CorrectiveWorkOrderCreator.cs
├── Options/MaintenanceOptions.cs        [Tầng 3]
├── Repositories/JsonRepository.cs       [Tầng 4]
├── Data/                                [Tầng 4] 8 file JSON (§11)
├── Controllers/                         [Tầng 2] 10 Controller + HomeController
│   ├── EquipmentController.cs
│   ├── TechnicianController.cs
│   ├── LocationController.cs
│   ├── SupplierController.cs
│   ├── ScheduleController.cs
│   ├── BreakdownController.cs
│   ├── WorkOrderController.cs
│   ├── SparePartController.cs
│   ├── ReportController.cs
│   ├── AccountController.cs
│   └── HomeController.cs                (template: Index, Error; không tính vào 10)
├── ViewModels/                          [Tầng 1] 14 ViewModel ở §3.3, cùng:
│   ├── DisplayText.cs                   (static: nhãn, màu badge cho enum; định dạng tiền)
│   └── ErrorViewModel.cs                (của template, chuyển từ Models/ sang)
├── Views/                               [Tầng 1]
│   ├── Shared/_Layout.cshtml, Error.cshtml, _ValidationScriptsPartial.cshtml, _FormErrors.cshtml
│   ├── Home/ Equipment/ Technician/ Location/ Supplier/ Schedule/
│   ├── Breakdown/ WorkOrder/ SparePart/ Report/ Account/
│   └── partial dùng chung: Schedule/_ScheduleTable, SparePart/_PartTable, WorkOrder/_Actions
├── wwwroot/                             [Tầng 1] phẳng, không CDN
│   ├── css/                             bootstrap.min.css, site.css
│   ├── js/                              jquery.min.js, bootstrap.bundle.min.js, jquery.validate.min.js,
│   │                                    jquery.validate.unobtrusive.min.js, site.js
│   └── favicon.ico
├── appsettings.json
└── Program.cs
EquipmentMaintenance.Tests/
├── Models/       EquipmentAssetTests.cs, WorkOrderTests.cs, SparePartTests.cs, MaintenanceScheduleTests.cs,
│                 BreakdownReportTests.cs
├── Services/     BreakdownServiceTests.cs, WorkOrderServiceTests.cs, EquipmentServiceTests.cs,
│                 ScheduleServiceTests.cs
├── Patterns/     ScheduleStrategyTests.cs, WorkOrderCreatorTests.cs
├── Repositories/ JsonRepositoryTests.cs
└── Fakes/        InMemoryRepository.cs, TestData.cs (hàm tạo đối tượng mẫu)
docs/
├── SPEC.md
└── diagrams/     Hinh01 … Hinh16 (.svg, .png)
```

---

## 3. Truy vết chức năng

### 3.1 15 chức năng lá BFD ↔ Controller.Action ↔ Service

| F1.x.y | Chức năng | Vai trò | Controller.Action (GET/POST) | Service.Method | UC | QT |
| --- | --- | --- | --- | --- | --- | --- |
| F1.1.1 | Thêm, sửa, thanh lý thiết bị | Manager | `EquipmentController.Create`, `Edit`, `Decommission` | `IEquipmentService.CreateElectrical` / `CreateMechanical` / `Update` / `Decommission` | UC-01 | bất biến; QT-01 sau thanh lý |
| F1.1.2 | Thêm, sửa kỹ thuật viên | Manager | `TechnicianController.Create`, `Edit` | `ITechnicianService.Create` / `Update` | — | — |
| F1.1.3 | Thêm, sửa vị trí và nhà cung cấp | Manager | `LocationController.Create`, `Edit`; `SupplierController.Create`, `Edit` | `ICatalogService.CreateLocation` / `UpdateLocation` / `CreateSupplier` / `UpdateSupplier` | — | — |
| F1.2.1 | Lập lịch bảo trì | Manager | `ScheduleController.Create` | `IScheduleService.CreateSchedule` | UC-02 | QT-01, QT-05 |
| F1.2.2 | Tra cứu lịch đến hạn | Manager | `ScheduleController.Due` | `IScheduleService.GetDueSchedules` | — | — |
| F1.2.3 | Sinh lệnh bảo trì từ lịch | Manager | `ScheduleController.GenerateWorkOrder` (POST) | `IScheduleService.GeneratePreventiveWorkOrder` | — | QT-01 |
| F1.3.1 | Báo hỏng thiết bị | Operator | `BreakdownController.ReportBreakdown` | `IBreakdownService.SubmitBreakdownReport` | UC-03 ★ | QT-01, QT-08, QT-06 |
| F1.3.2 | Giao lệnh cho kỹ thuật viên | Manager | `WorkOrderController.Assign` | `IWorkOrderService.AssignTechnician` | UC-04 | QT-02, QT-04 |
| F1.3.3 | Bắt đầu hoặc hủy lệnh | Technician (Start), Manager (Cancel) | `WorkOrderController.Start` (POST), `Cancel` (POST) | `IWorkOrderService.StartWorkOrder` / `CancelWorkOrder` | — | QT-02, QT-07 (hủy lệnh sửa chữa) |
| F1.3.4 | Hoàn thành lệnh, ghi phụ tùng | Technician | `WorkOrderController.Complete` | `IWorkOrderService.CompleteWorkOrder` | UC-05 ★ | QT-02, QT-03, QT-05, QT-07 |
| F1.4.1 | Thêm, sửa phụ tùng | Manager | `SparePartController.Create`, `Edit` | `ISparePartService.Create` / `Update` | — | bất biến |
| F1.4.2 | Nhập kho phụ tùng | Manager | `SparePartController.StockIn` | `ISparePartService.StockIn` | UC-06 | bất biến |
| F1.4.3 | Cảnh báo tồn kho thấp | Manager | `SparePartController.LowStock` | `ISparePartService.GetLowStockParts` | — | — |
| F1.5.1 | Thống kê thiết bị hỏng nhiều | Manager | `ReportController.MostFailedEquipment` | `IReportService.GetMostFailedEquipment` | UC-07 | — |
| F1.5.2 | Thống kê chi phí phụ tùng theo tháng | Manager | `ReportController.MonthlySparePartCost` | `IReportService.GetMonthlySparePartCost` | UC-07 | — |

Action hỗ trợ (không phải lá): `Index`, `Details` ở các Controller; `BreakdownController.Details(id)`; `AccountController.Login`, `Logout`, `AccessDenied`; `HomeController.Index`, `Error`.

### 3.2 8 cặp IService/Service

5 Service gốc: `IEquipmentService`/`EquipmentService`, `IScheduleService`/`ScheduleService`, `IBreakdownService`/`BreakdownService`, `IWorkOrderService`/`WorkOrderService`, `IReportService`/`ReportService`.
3 Service bổ sung: `ITechnicianService`/`TechnicianService`, `ICatalogService`/`CatalogService`, `ISparePartService`/`SparePartService`.

Một Controller được gọi nhiều IService để nạp dropdown (ví dụ `BreakdownController` gọi `IEquipmentService.GetAll()` để hiện danh sách thiết bị).

### 3.3 ViewModels

| ViewModel | Dùng ở | Trường chính và kiểm tra |
| --- | --- | --- |
| `EquipmentFormViewModel` | Equipment Create/Edit | `Id` [Required], `Name` [Required], `AssetType` ("Electrical"/"Mechanical"), `LocationId`, `SupplierId`, `InstalledDate`, `OperatingHours` [Range(0, int.MaxValue)], `AverageDailyHours` [Range(0.1, 24)], `PowerRatingKw?`, `VoltageV?`, `LoadCapacityKg?` |
| `TechnicianFormViewModel` | Technician Create/Edit | `Id`, `FullName`, `Specialty` |
| `LocationFormViewModel`, `SupplierFormViewModel` | Location/Supplier | `Id`, `Name`, `Department` / `PhoneNumber` |
| `ScheduleFormViewModel` | Schedule Create | `EquipmentId`, `CycleType`, `CycleValue` [Range(1, 100000)]; `IValidatableObject` chặn thêm theo kiểu: `ByDays` ≤ 3650, `ByCalendarMonths` ≤ 120 |
| `ReportBreakdownViewModel` | Breakdown ReportBreakdown | `EquipmentId` [Required], `ReportedBy` [Required], `Description` [Required, StringLength(500)], `Severity` |
| `AssignWorkOrderViewModel` | WorkOrder Assign | `WorkOrderId`, `TechnicianId` [Required] |
| `CompleteWorkOrderViewModel` + `UsedPartLineViewModel` | WorkOrder Complete | `WorkOrderId`, `List<UsedPartLineViewModel> Lines` (mỗi dòng `SparePartId`, `Quantity` [Range(1, int.MaxValue)]) |
| `SparePartFormViewModel` | SparePart Create/Edit | `Id`, `Name`, `UnitPrice` [Range(typeof(decimal), "0.01", "1000000000")], `MinimumStockLevel` [Range(0, …)], `SupplierId`, `StockQuantity` (chỉ khi Create, ≥ 0) |
| `StockInViewModel` | SparePart StockIn | `SparePartId`, `Quantity` [Range(1, int.MaxValue)] |
| `MostFailedEquipmentViewModel` | Report | `From`, `To`, `Top`, `Items` |
| `MonthlyCostViewModel` | Report | `Year`, `Items` |
| `LoginViewModel` | Account Login | `Role` [Required], `TechnicianId?` (bắt buộc khi Role = Technician), `DisplayName?` |

---

## 4. Models (13 lớp)

Quy ước chung cho mọi lớp:

- Thực thi `IEntity` (có `string Id { get; }`) và `IValidatable` (có `void Validate()`); riêng `SparePartUsage` chỉ thực thi `IValidatable`.
- Thuộc tính `{ get; private set; }`. Vi phạm bất biến ném `DomainValidationException` (thông báo tiếng Việt), trừ khi bảng ghi lớp con cụ thể.
- Mỗi lớp cụ thể có:
  - **constructor tạo mới** (public): dùng khi người dùng tạo đối tượng; tự đặt trạng thái ban đầu; gọi `Validate()` ở dòng cuối.
  - **constructor đọc JSON** gắn `[JsonConstructor]`, khai báo **`internal` hoặc `public`** (không dùng `private`/`protected` cho constructor này, để tránh `NotSupportedException` của System.Text.Json): nhận đủ thuộc tính đã lưu, tên tham số trùng tên thuộc tính (camelCase); gọi `Validate()` ở dòng cuối để chặn file JSON bị sửa tay sai.
- **Không gọi hàm virtual trong constructor lớp cha.** Hai lớp abstract `EquipmentAsset` và `WorkOrder` chỉ có constructor `protected` gán thuộc tính chung, **không** gọi `Validate()`. Chỉ constructor của lớp con cụ thể (`ElectricalEquipment`, `MechanicalEquipment`, `PreventiveWorkOrder`, `CorrectiveWorkOrder`) gọi `Validate()` ở dòng cuối, sau khi đã gán xong thuộc tính riêng. Nếu lớp cha gọi `Validate()` thì bản override của lớp con sẽ chạy khi thuộc tính con chưa được gán và báo lỗi sai. Các lớp không kế thừa (`SparePartUsage`, `MaintenanceSchedule`, `BreakdownReport`, `SparePart`, `Technician`, `Location`, `Supplier`) gọi `Validate()` ở cuối constructor của chính mình.
- Giá trị enum kiểm tra bằng `Enum.IsDefined`.
- "Hôm nay" trong Model luôn được truyền vào bằng tham số `DateOnly today`, không gọi `DateTime.Now` trong Model (để test được).

### 4.1 `EquipmentAsset` (abstract) — D1

```csharp
[JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
[JsonDerivedType(typeof(ElectricalEquipment), "Electrical")]
[JsonDerivedType(typeof(MechanicalEquipment), "Mechanical")]
public abstract class EquipmentAsset : IEntity, IValidatable
```

| Thuộc tính | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `Id` | `string` | Mã thiết bị, người dùng nhập, duy nhất (ví dụ `EQ-03`) |
| `Name` | `string` | Tên thiết bị |
| `LocationId` | `string` | Vị trí đặt máy → `Location` |
| `SupplierId` | `string` | Nhà cung cấp máy → `Supplier` |
| `InstalledDate` | `DateOnly` | Ngày lắp đặt |
| `Status` | `EquipmentStatus` | Trạng thái, chỉ đổi qua hàm nghiệp vụ |
| `OperatingHours` | `int` | Tổng giờ vận hành, nhập tay |
| `AverageDailyHours` | `double` | Giờ chạy trung bình mỗi ngày, dùng cho QT-05 |

Bất biến: (1) `Id`, `Name`, `LocationId`, `SupplierId` không rỗng; (2) `OperatingHours ≥ 0`; (3) `0 < AverageDailyHours ≤ 24`; (4) `InstalledDate` không sau hôm nay (chỉ kiểm tra ở constructor tạo mới, so với tham số `today`; constructor JSON bỏ qua điều này; `Update` không sửa `InstalledDate` nên không cần kiểm tra lại); (5) `Decommissioned` là trạng thái cuối; (6) `Status` là giá trị enum hợp lệ.

| Phương thức | Hành vi |
| --- | --- |
| `void EnsureMaintainable()` | **QT-01.** `Status == Decommissioned` → `InvalidEquipmentException("Thiết bị đã thanh lý...")` |
| `void EnsureCanReportBreakdown()` | **QT-08.** `Status == Broken` → `InvalidEquipmentException("Thiết bị đang hỏng, đã có lệnh sửa chữa...")`. Luôn gọi **sau** `EnsureMaintainable()` |
| `void MarkAsBroken()` | **QT-06.** Chỉ từ `Active` → `Broken`; trạng thái khác → `InvalidEquipmentException` |
| `void MarkAsActive()` | **QT-07.** Chỉ từ `Broken` → `Active`; trạng thái khác (kể cả `Decommissioned`) → `InvalidEquipmentException` |
| `void Decommission()` | `Active` hoặc `Broken` → `Decommissioned`; đã `Decommissioned` → `InvalidEquipmentException`. Việc chặn thanh lý khi thiết bị còn lệnh mở do `EquipmentService.Decommission` làm (§6), vì cần đọc D3 |
| `void UpdateDetails(string name, string locationId, string supplierId, double averageDailyHours)` | Sửa thông tin chung, rồi `Validate()` |
| `void UpdateOperatingHours(int hours)` | Chỉ cho tăng hoặc giữ nguyên; giảm → `DomainValidationException` |
| `abstract string GetTechnicalSummary()` | Mô tả kỹ thuật ngắn, hiển thị trên danh sách (đa hình) |
| `virtual void Validate()` | Kiểm tra bất biến chung |

Thông số riêng của lớp con chỉ nhập khi tạo, không sửa ở Edit.

Constructor tạo mới (tham số cuối `today` để kiểm tra bất biến (4), theo quy ước "hôm nay truyền vào"); `Status = Active`:

- `ElectricalEquipment(string id, string name, string locationId, string supplierId, DateOnly installedDate, int operatingHours, double averageDailyHours, double powerRatingKw, int voltageV, DateOnly today)`
- `MechanicalEquipment(string id, string name, string locationId, string supplierId, DateOnly installedDate, int operatingHours, double averageDailyHours, double loadCapacityKg, DateOnly today)`

`EquipmentService.CreateElectrical`/`CreateMechanical` truyền `today = DateOnly.FromDateTime(DateTime.Today)`.

### 4.2 `ElectricalEquipment : EquipmentAsset`

Thêm `PowerRatingKw` (`double`, > 0), `VoltageV` (`int`, > 0). `override GetTechnicalSummary()` → `"Điện: {PowerRatingKw} kW, {VoltageV} V"`. `override Validate()` gọi `base.Validate()` rồi kiểm tra 2 thuộc tính.

### 4.3 `MechanicalEquipment : EquipmentAsset`

Thêm `LoadCapacityKg` (`double`, > 0). `override GetTechnicalSummary()` → `"Cơ khí: tải {LoadCapacityKg} kg"`. `override Validate()` tương tự.

### 4.4 `WorkOrder` (abstract) — D3

```csharp
[JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
[JsonDerivedType(typeof(PreventiveWorkOrder), "Preventive")]
[JsonDerivedType(typeof(CorrectiveWorkOrder), "Corrective")]
public abstract class WorkOrder : IEntity, IValidatable
```

| Thành viên | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `_usedParts` | `private readonly List<SparePartUsage>` | Composition: dòng phụ tùng thuộc về lệnh |
| `Id` | `string` | Số lệnh, tự sinh `WO-001` |
| `EquipmentId` | `string` | Thiết bị cần bảo trì/sửa |
| `TechnicianId` | `string?` | KTV được giao |
| `CreatedDate` | `DateOnly` | Ngày lập lệnh |
| `DueDate` | `DateOnly` | Hạn hoàn thành |
| `CompletedDate` | `DateOnly?` | Ngày hoàn thành, dùng cho F1.5.2 |
| `Status` | `WorkOrderStatus` | Chỉ đổi qua `Assign`/`Start`/`Complete`/`Cancel` |
| `UsedParts` | `IReadOnlyCollection<SparePartUsage>` | Chỉ đọc, trả về `_usedParts.AsReadOnly()` |
| `IsOpen` | `bool` (tính ra, không lưu: `[JsonIgnore]`) | `Status` là `Assigned` hoặc `InProgress` (dùng cho QT-04) |

Constructor JSON nhận tham số `IReadOnlyCollection<SparePartUsage>? usedParts` và nạp vào `_usedParts`. **Kiểu tham số phải trùng đúng kiểu thuộc tính `UsedParts`** (System.Text.Json so khớp cả tên lẫn kiểu); dùng `IEnumerable<...>` sẽ ném `InvalidOperationException: Each parameter in the deserialization constructor ... must bind to an object property` (đã chạy thử trên .NET 10.0.116). Quy tắc này áp dụng cho mọi tham số của mọi constructor JSON: `technicianId` là `string?`, `completedDate` là `DateOnly?`, `status` là `WorkOrderStatus`...

Bất biến:

1. `Id`, `EquipmentId` không rỗng.
2. `DueDate ≥ CreatedDate`.
3. `Status == New` ⇒ `TechnicianId == null`; `Status` là `Assigned`, `InProgress` hoặc `Completed` ⇒ `TechnicianId != null`; `Status == Cancelled` ⇒ giữ nguyên giá trị lúc hủy (null nếu hủy từ New, giữ KTV cũ nếu hủy từ Assigned).
4. `CompletedDate != null` khi và chỉ khi `Status == Completed`.
5. Chỉ thêm dòng phụ tùng khi `Status == InProgress`.

Bảng chuyển trạng thái (QT-02), khai báo `private static readonly IReadOnlyDictionary<WorkOrderStatus, WorkOrderStatus[]> AllowedTransitions`:

| Từ | Được sang |
| --- | --- |
| `New` | `Assigned`, `Cancelled` |
| `Assigned` | `InProgress`, `Cancelled` |
| `InProgress` | `Completed` |
| `Completed`, `Cancelled` | (không) |

| Phương thức | Hành vi |
| --- | --- |
| `private void TransitionTo(WorkOrderStatus newStatus)` | **QT-02.** Không có trong `AllowedTransitions` → `InvalidStateTransitionException("Không thể chuyển lệnh từ {cũ} sang {mới}")` |
| `void Assign(string technicianId)` | `technicianId` không rỗng; `TransitionTo(Assigned)`; gán `TechnicianId` |
| `void Start()` | `TransitionTo(InProgress)` |
| `void Complete(DateOnly completedDate)` | `completedDate ≥ CreatedDate`; `TransitionTo(Completed)`; gán `CompletedDate` |
| `void Cancel()` | `TransitionTo(Cancelled)`; không đổi `TechnicianId` |
| `void AddUsedPart(SparePartUsage usage)` | `Status != InProgress` → `InvalidStateTransitionException`; trùng `SparePartId` đã có → `DomainValidationException`; thêm vào `_usedParts` |
| `decimal GetTotalPartsCost()` | Tổng `LineTotal` |
| `abstract string GetSourceReference()` | Nguồn lệnh, hiển thị cột "Nguồn lệnh" |
| `abstract string GetOrderTypeName()` | Tên loại lệnh tiếng Việt |
| `virtual void Validate()` | Kiểm tra 5 bất biến |

### 4.5 `PreventiveWorkOrder : WorkOrder`

Thêm `ScheduleId` (`string`, không rỗng). Constructor tạo mới: `(string id, string equipmentId, DateOnly createdDate, DateOnly dueDate, string scheduleId)`, `Status = New`. `GetSourceReference()` → `"Lịch bảo trì {ScheduleId}"`; `GetOrderTypeName()` → `"Bảo trì định kỳ"`; `override Validate()` gọi `base.Validate()` rồi kiểm tra `ScheduleId`.

### 4.6 `CorrectiveWorkOrder : WorkOrder`

Thêm `BreakdownReportId` (`string`, không rỗng). Constructor tạo mới: `(string id, string equipmentId, DateOnly createdDate, DateOnly dueDate, string breakdownReportId)`, `Status = New`. `GetSourceReference()` → `"Phiếu báo hỏng {BreakdownReportId}"`; `GetOrderTypeName()` → `"Sửa chữa"`; `override Validate()` tương tự. **Không** có thuộc tính `Severity` (Severity chỉ nằm ở `BreakdownReport`).

### 4.7 `SparePartUsage` (nhúng trong WorkOrder)

`SparePartId` (`string`, không rỗng), `Quantity` (`int`, > 0), `UnitPriceAtIssue` (`decimal`, > 0, chốt lúc xuất), `LineTotal` (`decimal`, `[JsonIgnore]`, `= Quantity * UnitPriceAtIssue`). Không có Id riêng, không có Repository riêng. Sau khi gộp, mỗi `SparePartId` chỉ có **một** dòng trong một lệnh (khớp khóa tổ hợp `(WorkOrderId, SparePartId)` trên ERD).

### 4.8 `MaintenanceSchedule` — D2

`Id` (tự sinh `MS-01`), `EquipmentId`, `CycleType` (`ScheduleCycleType`), `CycleValue` (`int`, > 0: số ngày, số giờ hoặc số tháng), `NextDueDate` (`DateOnly`).

Bất biến: (1) `Id`, `EquipmentId` không rỗng; (2) `CycleValue > 0`; (3) `CycleType` hợp lệ; (4) `NextDueDate` mới không trước ngày hoàn thành lệnh.

| Phương thức | Hành vi |
| --- | --- |
| `void UpdateNextDueDate(IScheduleCalculationStrategy strategy, DateOnly completedDate, EquipmentAsset equipment)` | **QT-05 (Context của Strategy).** `strategy.CycleType != CycleType` → `DomainValidationException`; `equipment.Id != EquipmentId` → `DomainValidationException`; `NextDueDate = strategy.CalculateNextDueDate(completedDate, CycleValue, equipment)` |
| `bool IsDue(DateOnly today, int daysAhead)` | `NextDueDate ≤ today + daysAhead` |
| `void Validate()` | |

### 4.9 `BreakdownReport` — D6

`Id` (tự sinh `BR-001`), `EquipmentId`, `ReportedBy` (tên người báo), `ReportedAt` (`DateTime`), `Description` (≤ 500 ký tự), `Severity` (`BreakdownSeverity`). Bất biến: `EquipmentId`, `ReportedBy`, `Description` không rỗng; `ReportedAt` không ở tương lai (chỉ kiểm tra ở constructor tạo mới); `Severity` hợp lệ.

Constructor tạo mới: `BreakdownReport(string id, string equipmentId, string reportedBy, DateTime reportedAt, string description, BreakdownSeverity severity, DateTime now)`; `reportedAt > now` → `DomainValidationException`. Tham số `now` theo cùng quy ước "hôm nay truyền vào" (Model không gọi `DateTime.Now`).

### 4.10 `SparePart` — D5

`Id` (người dùng nhập, `SP-07`), `Name`, `UnitPrice` (`decimal`, > 0), `StockQuantity` (`int`, ≥ 0 mọi lúc), `MinimumStockLevel` (`int`, ≥ 0), `SupplierId`.

| Phương thức | Hành vi |
| --- | --- |
| `bool HasEnoughStock(int quantity)` | `quantity ≤ StockQuantity` |
| `void DeductStock(int quantity)` | **QT-03.** `quantity ≤ 0` → `DomainValidationException`; `quantity > StockQuantity` → `InsufficientSparePartException("Phụ tùng {Name} chỉ còn {StockQuantity}, không đủ {quantity}")`; trừ kho |
| `void AddStock(int quantity)` | `quantity ≤ 0` → `DomainValidationException`; cộng kho (UC-06) |
| `bool IsBelowMinimum()` | `StockQuantity < MinimumStockLevel` (F1.4.3) |
| `void UpdateDetails(string name, decimal unitPrice, int minimumStockLevel, string supplierId)` | Không đổi `StockQuantity` |

### 4.11 `Technician` — D4

`Id` (người dùng nhập, `Tech-01`), `FullName`, `Specialty` (ví dụ "Điện", "Cơ khí"; chỉ kiểm tra không rỗng). `UpdateDetails(fullName, specialty)`, `Validate()`.

### 4.12 `Location`

`Id` (`LOC-01`), `Name`, `Department`. `UpdateDetails(name, department)`, `Validate()`.

### 4.13 `Supplier`

`Id` (`SUP-01`), `Name`, `PhoneNumber`. `UpdateDetails(name, phoneNumber)`, `Validate()`.

---

## 5. Enums, Exceptions, Interfaces, Options

### 5.1 Enums (5)

| Enum | Giá trị |
| --- | --- |
| `EquipmentStatus` | `Active`, `Broken`, `Decommissioned` |
| `WorkOrderStatus` | `New`, `Assigned`, `InProgress`, `Completed`, `Cancelled` |
| `ScheduleCycleType` | `ByDays`, `ByOperatingHours`, `ByCalendarMonths` (mở rộng, §10.1) |
| `BreakdownSeverity` | `Low`, `Medium`, `High`, `Critical` |
| `UserRole` | `MaintenanceManager`, `Technician`, `Operator` |

### 5.2 Exceptions (6)

| Lớp | Kế thừa | Dùng cho |
| --- | --- | --- |
| `DomainValidationException` | `Exception` | Gốc; lỗi bất biến chung, trùng mã, không tìm thấy đối tượng |
| `InvalidEquipmentException` | `DomainValidationException` | QT-01, QT-07, QT-08 |
| `InvalidStateTransitionException` | `DomainValidationException` | QT-02 |
| `InsufficientSparePartException` | `DomainValidationException` | QT-03 |
| `TechnicianWorkloadExceededException` | `DomainValidationException` | QT-04 |
| `WorkOrderAccessDeniedException` | `DomainValidationException` | UC-05 E3: KTV thao tác lệnh không giao cho mình |

Mỗi lớp có constructor `(string message)`. Thông báo tiếng Việt, hiển thị được thẳng cho người dùng.

### 5.3 Interfaces (12)

```csharp
public interface IEntity { string Id { get; } }
public interface IValidatable { void Validate(); }

public interface IRepository<T> where T : class, IEntity
{
    IReadOnlyList<T> GetAll();
    T? GetById(string id);
    void Add(T entity);        // trùng Id → DomainValidationException
    void Update(T entity);     // không tìm thấy → DomainValidationException
    void Delete(string id);
}

public interface IScheduleCalculationStrategy
{
    ScheduleCycleType CycleType { get; }
    DateOnly CalculateNextDueDate(DateOnly completedDate, int cycleValue, EquipmentAsset equipment);
}

public interface IEquipmentService
{
    IReadOnlyList<EquipmentAsset> GetAll();
    EquipmentAsset GetById(string id);
    void CreateElectrical(string id, string name, string locationId, string supplierId, DateOnly installedDate,
                          int operatingHours, double averageDailyHours, double powerRatingKw, int voltageV);
    void CreateMechanical(string id, string name, string locationId, string supplierId, DateOnly installedDate,
                          int operatingHours, double averageDailyHours, double loadCapacityKg);
    void Update(string id, string name, string locationId, string supplierId, int operatingHours, double averageDailyHours);
    void Decommission(string id);
}

public interface ITechnicianService
{
    IReadOnlyList<Technician> GetAll();
    Technician GetById(string id);
    void Create(string id, string fullName, string specialty);
    void Update(string id, string fullName, string specialty);
}

public interface ICatalogService
{
    IReadOnlyList<Location> GetLocations();
    Location GetLocationById(string id);
    void CreateLocation(string id, string name, string department);
    void UpdateLocation(string id, string name, string department);
    IReadOnlyList<Supplier> GetSuppliers();
    Supplier GetSupplierById(string id);
    void CreateSupplier(string id, string name, string phoneNumber);
    void UpdateSupplier(string id, string name, string phoneNumber);
}

public interface IScheduleService
{
    IReadOnlyList<MaintenanceSchedule> GetAll();
    MaintenanceSchedule GetById(string id);
    string CreateSchedule(string equipmentId, ScheduleCycleType cycleType, int cycleValue);   // trả Id lịch
    IReadOnlyList<MaintenanceSchedule> GetDueSchedules(DateOnly today);                      // dùng DueSoonDays
    string GeneratePreventiveWorkOrder(string scheduleId);                                   // trả Id lệnh
}

public record BreakdownSubmissionResult(string BreakdownReportId, string WorkOrderId);
public interface IBreakdownService
{
    IReadOnlyList<BreakdownReport> GetAll();
    BreakdownReport GetById(string id);
    string? GetWorkOrderIdForReport(string breakdownReportId);
    BreakdownSubmissionResult SubmitBreakdownReport(string equipmentId, string reportedBy,
                                                    string description, BreakdownSeverity severity);
}

public record UsedPartRequest(string SparePartId, int Quantity);
public interface IWorkOrderService
{
    IReadOnlyList<WorkOrder> GetAll();
    WorkOrder GetById(string id);
    IReadOnlyList<WorkOrder> GetByTechnician(string technicianId);
    void AssignTechnician(string workOrderId, string technicianId);
    void StartWorkOrder(string workOrderId, string technicianId);
    void CompleteWorkOrder(string workOrderId, string technicianId, IReadOnlyList<UsedPartRequest> usedParts);
    void CancelWorkOrder(string workOrderId);
}

public interface ISparePartService
{
    IReadOnlyList<SparePart> GetAll();
    SparePart GetById(string id);
    void Create(string id, string name, decimal unitPrice, int stockQuantity, int minimumStockLevel, string supplierId);
    void Update(string id, string name, decimal unitPrice, int minimumStockLevel, string supplierId);
    void StockIn(string id, int quantity);
    IReadOnlyList<SparePart> GetLowStockParts();
}

public record MostFailedEquipmentItem(string EquipmentId, string EquipmentName, int BreakdownCount);
public record MonthlySparePartCostItem(int Month, decimal TotalCost);
public interface IReportService
{
    IReadOnlyList<MostFailedEquipmentItem> GetMostFailedEquipment(DateOnly from, DateOnly to, int top);
    IReadOnlyList<MonthlySparePartCostItem> GetMonthlySparePartCost(int year);
}
```

`GetById` (và `GetLocationById`, `GetSupplierById`) của Service: không tìm thấy → `DomainValidationException("Không tìm thấy ...")`. Các hàm này phục vụ trang Edit/Details, để Controller không phải tự lọc danh sách.

### 5.4 `MaintenanceOptions` và `appsettings.json`

```csharp
public class MaintenanceOptions
{
    public const string SectionName = "Maintenance";
    public string DataDirectory { get; set; } = "Data";
    public int MaxOpenWorkOrdersPerTechnician { get; set; } = 3;
    public int DueSoonDays { get; set; } = 7;
}
```

```json
{
  "Logging": { "LogLevel": { "Default": "Information", "Microsoft.AspNetCore": "Warning" } },
  "AllowedHosts": "*",
  "Urls": "http://localhost:5000",
  "Maintenance": {
    "DataDirectory": "Data",
    "MaxOpenWorkOrdersPerTechnician": 3,
    "DueSoonDays": 7
  }
}
```

`DataDirectory` là đường dẫn tương đối, ghép với `AppContext.BaseDirectory` (thư mục chứa file chạy). Nếu `DataDirectory` là đường dẫn tuyệt đối thì `Path.Combine` trả về chính nó; UT-14 dùng cách này để ghi vào thư mục tạm. Ứng dụng chỉ chạy HTTP nội bộ nên bỏ `UseHsts` và `UseHttpsRedirection` của template.

### 5.5 Program.cs (đăng ký)

- Giữ `var builder = WebApplication.CreateBuilder(args);` của template (không đổi `ContentRootPath`, để `MapStaticAssets()` chạy đúng cả lúc dev lẫn lúc publish).
- Thư mục dữ liệu **không** phụ thuộc thư mục làm việc: `JsonRepository<T>` ghép `AppContext.BaseDirectory` với `MaintenanceOptions.DataDirectory`. `.csproj` chép `Data/**` ra output và publish (§13). Khi chạy dev, dữ liệu thật nằm ở `bin/.../Data`; muốn khôi phục dữ liệu mẫu thì xóa thư mục đó rồi build lại.
- Chạy bản publish bằng cách mở `.exe` ngay trong thư mục `publish/` (double-click), để `wwwroot/` được tìm thấy.
- `builder.Services.Configure<MaintenanceOptions>(builder.Configuration.GetSection(MaintenanceOptions.SectionName));`
- `AddSingleton(typeof(IRepository<>), typeof(JsonRepository<>))`
- 8 dòng `AddScoped<IXxxService, XxxService>()`
- `AddSingleton<IScheduleCalculationStrategy, CalendarDaysStrategy>()`, `AddSingleton<IScheduleCalculationStrategy, OperatingHoursStrategy>()`, `AddSingleton<IScheduleCalculationStrategy, CalendarMonthsStrategy>()`
- `AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(o => { o.LoginPath = "/Account/Login"; o.AccessDeniedPath = "/Account/AccessDenied"; })`, `AddAuthorization()`
- `AddControllersWithViews(o => o.Filters.Add(new AuthorizeFilter()))`: mặc định mọi trang cần đăng nhập; `AccountController.Login`, `HomeController.Error` gắn `[AllowAnonymous]`. Cùng chỗ này đặt thông báo lỗi model binding tiếng Việt qua `o.ModelBindingMessageProvider` (để trống, không phải số, giá trị không hợp lệ).
- Văn hóa (culture): đặt cố định `en-US` cho model binding bằng `app.UseRequestLocalization(new RequestLocalizationOptions().SetDefaultCulture("en-US").AddSupportedCultures("en-US").AddSupportedUICultures("en-US"))`, đặt ngay sau `UseExceptionHandler`. Lý do: máy Windows tiếng Việt dùng dấu phẩy thập phân, còn jQuery Validation và `<input type=number>` gửi dấu chấm, nên `AverageDailyHours = 7.5` hay `UnitPrice` sẽ bị báo sai định dạng. Ngày trên View định dạng tường minh `dd/MM/yyyy`.
- Pipeline: `UseExceptionHandler("/Home/Error")` (khi không phải Development), `UseRouting`, `UseAuthentication`, `UseAuthorization`, `MapStaticAssets()`, `MapControllerRoute(...).WithStaticAssets()`.
- Bản đóng gói (khi không phải Development): đăng ký `app.Lifetime.ApplicationStarted`, mở trình duyệt mặc định tới `app.Urls.FirstOrDefault() ?? "http://localhost:5000"` bằng `Process.Start(new ProcessStartInfo(url) { UseShellExecute = true })`; lỗi `Win32Exception`, `InvalidOperationException`, `PlatformNotSupportedException` chỉ ghi cảnh báo vào log.

Creator của Factory Method **không** đăng ký DI (lý do ở §10.2).

---

## 6. Quy tắc nghiệp vụ QT-01 → QT-08

| Mã | Quy tắc | Cài đặt ở | Khi vi phạm | Dùng ở |
| --- | --- | --- | --- | --- |
| QT-01 | Thiết bị `Decommissioned` không được tạo lệnh mới, không được lập lịch mới | `EquipmentAsset.EnsureMaintainable()` (Model); gọi trong `WorkOrderCreator.Create`, `ScheduleService.CreateSchedule`, `BreakdownService.SubmitBreakdownReport` | `InvalidEquipmentException` | UC-02, UC-03, F1.2.3 |
| QT-02 | Lệnh chỉ đi New → Assigned → InProgress → Completed, hoặc sang Cancelled từ New/Assigned; không nhảy cóc, không đi ngược | `WorkOrder.TransitionTo` (private), gọi qua `Assign`/`Start`/`Complete`/`Cancel` | `InvalidStateTransitionException` | UC-04, UC-05, F1.3.3 |
| QT-03 | Số lượng xuất không vượt tồn kho; **gộp tổng theo `SparePartId` trước khi kiểm tra** | `SparePart.DeductStock` (chốt cuối, Model); gộp và kiểm tra trước trong `WorkOrderService.CompleteWorkOrder` | `InsufficientSparePartException` | UC-05 |
| QT-04 | Mỗi KTV giữ tối đa N lệnh đang mở (Assigned hoặc InProgress); N = `MaxOpenWorkOrdersPerTechnician` | `WorkOrderService.AssignTechnician` (Service) | `TechnicianWorkloadExceededException` | UC-04 |
| QT-05 | Hoàn thành lệnh định kỳ thì tính lại `NextDueDate` theo chiến lược của lịch; lập lịch mới cũng tính `NextDueDate` đầu tiên bằng chiến lược | `MaintenanceSchedule.UpdateNextDueDate` (Model), gọi từ `WorkOrderService.CompleteWorkOrder`; `ScheduleService.CreateSchedule` | Tự động | UC-02, UC-05 |
| QT-06 | Báo hỏng thì thiết bị sang `Broken` và hệ thống tự sinh một `CorrectiveWorkOrder` trạng thái New | `BreakdownService.SubmitBreakdownReport` → `EquipmentAsset.MarkAsBroken()`, `CorrectiveWorkOrderCreator.Create` | Tự động | UC-03 |
| QT-07 | Hoàn thành lệnh sửa chữa thì thiết bị chuyển `Broken` → `Active`; hủy lệnh sửa chữa (báo nhầm) cũng đưa thiết bị về `Active`; `MarkAsActive()` chỉ nhận chuyển từ Broken | `WorkOrderService.CompleteWorkOrder` và `WorkOrderService.CancelWorkOrder` (khi là `CorrectiveWorkOrder`) → `EquipmentAsset.MarkAsActive()` | Tự động; `MarkAsActive` ném `InvalidEquipmentException` nếu thiết bị không ở Broken | UC-05, F1.3.3 |
| QT-08 | Thiết bị đang `Broken` không nhận báo hỏng mới (tránh lệnh sửa chữa trùng) | `EquipmentAsset.EnsureCanReportBreakdown()` (Model), gọi **sau** `EnsureMaintainable()` | `InvalidEquipmentException` | UC-03 |

Công thức QT-05:

- `CalendarDaysStrategy` (`ByDays`): `completedDate.AddDays(cycleValue)`.
- `OperatingHoursStrategy` (`ByOperatingHours`): `completedDate.AddDays(Math.Max(1, (int)Math.Floor(cycleValue / equipment.AverageDailyHours)))`. Làm tròn xuống để bảo trì sớm hơn chứ không trễ, tối thiểu 1 ngày.
- `CalendarMonthsStrategy` (`ByCalendarMonths`): `completedDate.AddMonths(cycleValue)`. Tháng đích thiếu ngày thì lùi về ngày cuối tháng (31/01 + 1 tháng = 28/02, năm nhuận 29/02).

Hạn hoàn thành khi tạo lệnh (Factory Method, §10.2):

- Lệnh định kỳ: `DueDate = max(today, schedule.NextDueDate)`.
- Lệnh sửa chữa: `DueDate = today + số ngày theo Severity`: Critical 1, High 2, Medium 3, Low 7.

Sinh mã tự động (`MS-`, `BR-`, `WO-`): Service gọi `IdGenerator.NextId(items, prefix, defaultDigits)`, lấy số lớn nhất trong phần đuôi các Id hiện có cộng 1, giữ độ dài (`MS-09` → `MS-10`, `WO-012` → `WO-013`). Mã danh mục (thiết bị, KTV, vị trí, nhà cung cấp, phụ tùng) do người dùng nhập; trùng → `DomainValidationException`.

Hàm khác của Service (không phải QT nhưng phải làm đúng):

- `EquipmentService.Decommission(id)`: `EquipmentService` nhận thêm `IRepository<WorkOrder>` qua constructor. Lấy thiết bị; nếu còn lệnh nào của thiết bị (`EquipmentId == id`) ở trạng thái `New`, `Assigned` hoặc `InProgress` → `InvalidEquipmentException("Thiết bị còn lệnh công việc chưa xong, hãy hoàn thành hoặc hủy trước khi thanh lý")`. Nếu không còn → `equipment.Decommission()` → `Update`. Lý do: một lệnh InProgress của thiết bị đã thanh lý sẽ bị kẹt, không hủy được (QT-02) và không hoàn thành được (QT-07).
- `ScheduleService.CreateSchedule`: lấy thiết bị → `EnsureMaintainable()` (QT-01) → chọn strategy theo `cycleType` → `nextDueDate = strategy.CalculateNextDueDate(today, cycleValue, equipment)` → tạo `MaintenanceSchedule` → `Add`.
- `ScheduleService.GeneratePreventiveWorkOrder(scheduleId)`: lấy lịch và thiết bị → nếu đã có `PreventiveWorkOrder` với `ScheduleId == scheduleId` ở trạng thái `New`, `Assigned` hoặc `InProgress` → `DomainValidationException("Lịch này đã có lệnh bảo trì đang mở")` → `new PreventiveWorkOrderCreator(schedule).Create(newId, equipment, today)` → `Add`.
- `WorkOrderService.AssignTechnician`: lấy lệnh, KTV (không có → `DomainValidationException`) → đếm `GetAll().Count(w => w.TechnicianId == technicianId && w.IsOpen)`; `≥ N` → `TechnicianWorkloadExceededException` → `workOrder.Assign(technicianId)` → `Update`.
- `WorkOrderService.StartWorkOrder`: lấy lệnh → `workOrder.TechnicianId != technicianId` → `WorkOrderAccessDeniedException` → `workOrder.Start()` → `Update`.
- `WorkOrderService.CancelWorkOrder`: lấy lệnh → `workOrder.Cancel()` (QT-02) → nếu là `CorrectiveWorkOrder` thì lấy thiết bị và `equipment.MarkAsActive()` (QT-07, coi như báo hỏng nhầm; nếu thiết bị không ở Broken thì `InvalidEquipmentException`) → ghi `_equipments.Update(equipment)` (nếu có) rồi `_workOrders.Update(workOrder)`. Lý do: không có bước này thì thiết bị kẹt ở Broken vĩnh viễn (QT-08 chặn báo hỏng mới, chỉ hoàn thành lệnh sửa chữa mới về Active). Đây là câu kiểm tra kiểu lệnh thứ hai, cùng loại hạn chế với `switch` ở UC-05.
- `ReportService.GetMostFailedEquipment`: đếm `BreakdownReport` theo `EquipmentId` với `ReportedAt` trong [from, to], sắp giảm dần, lấy `top`.
- `ReportService.GetMonthlySparePartCost`: các lệnh `Completed` có `CompletedDate.Year == year`, nhóm theo tháng, cộng `GetTotalPartsCost()`.

"Hôm nay" trong Service: `DateOnly.FromDateTime(DateTime.Today)`.

---

## 7. Repository và JSON

`JsonRepository<T> : IRepository<T> where T : class, IEntity`

- Tên file: tên kiểu số nhiều, cố định trong một bảng tra: `EquipmentAsset` → `EquipmentAssets.json`, `MaintenanceSchedule` → `MaintenanceSchedules.json`, `WorkOrder` → `WorkOrders.json`, `Technician` → `Technicians.json`, `SparePart` → `SpareParts.json`, `BreakdownReport` → `BreakdownReports.json`, `Location` → `Locations.json`, `Supplier` → `Suppliers.json`. Thư mục = `Path.Combine(AppContext.BaseDirectory, options.DataDirectory)`; tạo thư mục nếu chưa có.
- Chỉ nhận `IOptions<MaintenanceOptions>` qua constructor (không phụ thuộc gì của ASP.NET Core).
- `private readonly object _lock = new();` Mọi thao tác đọc/ghi nằm trong `lock (_lock)`.
- Mỗi lần `GetAll`/`GetById` đọc file và deserialize thành **đối tượng mới**. File chưa có → danh sách rỗng.
- Ghi: serialize toàn bộ `List<T>` (khai báo kiểu `List<T>` để `$type` được ghi), ghi ra file tạm rồi `File.Move(temp, path, overwrite: true)`.
- `JsonSerializerOptions` dùng chung: `WriteIndented = true`, `PropertyNamingPolicy = null` (giữ PascalCase), `Converters = { new JsonStringEnumConverter() }`, `Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping` (giữ tiếng Việt đọc được).
- Lỗi đọc JSON (`JsonException`) hoặc vi phạm bất biến khi đọc: để ngoại lệ đi lên, trang lỗi chung xử lý; không nuốt lỗi.

Ví dụ một lệnh trong `WorkOrders.json`:

```json
{
  "$type": "Corrective",
  "BreakdownReportId": "BR-003",
  "Id": "WO-007",
  "EquipmentId": "EQ-05",
  "TechnicianId": "Tech-03",
  "CreatedDate": "2026-12-10",
  "DueDate": "2026-12-11",
  "CompletedDate": null,
  "Status": "InProgress",
  "UsedParts": []
}
```

`$type` phải là thuộc tính đầu tiên của mỗi phần tử.

---

## 8. Phân quyền 3 vai trò

### 8.1 Đăng nhập

`AccountController.Login` (GET hiện form, POST nhận `LoginViewModel`), không mật khẩu:

- Chọn vai trò. Nếu `Technician`, chọn một KTV từ `ITechnicianService.GetAll()`. Nếu `Operator`, nhập tên hiển thị (dùng làm giá trị mặc định của `ReportedBy`).
- Tạo cookie với các claim: `ClaimTypes.Name` (tên), `ClaimTypes.Role` (tên `UserRole`), `"TechnicianId"` (chỉ khi là Technician).
- `Logout` xóa cookie. `AccessDenied` hiện trang "Bạn không có quyền truy cập chức năng này".

### 8.2 Bảng quyền

| Chức năng | MaintenanceManager | Technician | Operator |
| --- | --- | --- | --- |
| F1.1.x danh mục | ✓ | | |
| F1.2.x lịch bảo trì | ✓ | | |
| F1.3.1 Báo hỏng, xem chi tiết phiếu vừa gửi | ✓ (xem) | | ✓ |
| F1.3.2 Giao lệnh, F1.3.3 Hủy lệnh | ✓ | | |
| F1.3.3 Bắt đầu, F1.3.4 Hoàn thành | | ✓ (chỉ lệnh của mình) | |
| WorkOrder Index/Details | ✓ (tất cả) | ✓ (chỉ lệnh của mình, `GetByTechnician`) | |
| F1.4.x kho, F1.5.x báo cáo | ✓ | | |

### 8.3 Hai tầng kiểm tra

- **Tầng 2 (vai trò):** `[Authorize(Roles = "MaintenanceManager")]` / `"Technician"` / `"Operator"` trên Controller hoặc Action. `WorkOrderController.Details` cho Technician: nếu lệnh không phải của mình thì trả `Forbid()`.
- **Tầng 3 (quyền sở hữu):** `StartWorkOrder` và `CompleteWorkOrder` so `workOrder.TechnicianId` với `technicianId` truyền vào; khác → `WorkOrderAccessDeniedException`. Controller lấy `technicianId` từ claim `"TechnicianId"` và truyền xuống như tham số `string`; Service không đọc cookie hay `HttpContext`.
- **Tầng 1:** `_Layout.cshtml` ẩn menu theo `User.IsInRole(...)`, chỉ để dễ dùng.

### 8.4 Xử lý lỗi ở Controller

Mọi Action POST bọc lời gọi Service:

```csharp
try { ...; return RedirectToAction(...); }
catch (DomainValidationException ex)
{
    ModelState.AddModelError(string.Empty, ex.Message);
    // nạp lại dropdown nếu cần
    return View(vm);
}
```

Action POST không có form riêng (Start, Cancel, Decommission, GenerateWorkOrder) dùng `TempData["Error"]` rồi `RedirectToAction`. `_Layout.cshtml` hiện `TempData["Error"]` và `TempData["Success"]` bằng alert Bootstrap. Mọi form POST có `[ValidateAntiForgeryToken]`.

---

## 9. Hai giao dịch phức hợp

### 9.1 UC-03 Báo hỏng (`BreakdownService.SubmitBreakdownReport`)

1. `BreakdownController.ReportBreakdown` (POST): `ModelState` sai → trả lại form.
2. Gọi `SubmitBreakdownReport(equipmentId, reportedBy, description, severity)`.
3. `equipment = _equipments.GetById(equipmentId)`; null → `DomainValidationException`.
4. `equipment.EnsureMaintainable()` (QT-01) **rồi** `equipment.EnsureCanReportBreakdown()` (QT-08).
5. `var now = DateTime.Now;` `report = new BreakdownReport(NextId("BR"), equipmentId, reportedBy, now, description, severity, now)`.
6. `equipment.MarkAsBroken()` (QT-06).
7. `workOrder = new CorrectiveWorkOrderCreator(report).Create(NextId("WO"), equipment, today)`.
8. Ghi: `_reports.Add(report)`, `_equipments.Update(equipment)`, `_workOrders.Add(workOrder)`.
9. Trả `new BreakdownSubmissionResult(report.Id, workOrder.Id)`.
10. Controller: `RedirectToAction("Details", "Breakdown", new { id = result.BreakdownReportId })`. Trang chi tiết phiếu hiện thông tin phiếu và số lệnh sửa chữa vừa sinh.

Mọi kiểm tra (bước 3–7) chạy xong trước khi ghi (bước 8).

Sơ đồ tuần tự: `Hinh12_Sequence_UC03`.

### 9.2 UC-05 Hoàn thành lệnh (`WorkOrderService.CompleteWorkOrder`)

1. `WorkOrderController.Complete` (POST): lấy `technicianId` từ claim, đổi `vm.Lines` thành `List<UsedPartRequest>`.
2. `workOrder = _workOrders.GetById(workOrderId)`; null → `DomainValidationException`.
3. **Quyền sở hữu:** `workOrder.TechnicianId != technicianId` → `WorkOrderAccessDeniedException`.
4. **Kiểm tra trạng thái sớm:** `workOrder.Status != WorkOrderStatus.InProgress` → `InvalidStateTransitionException` (Model vẫn giữ chốt chặn cuối ở `AddUsedPart` và `TransitionTo`).
5. **Gộp:** mỗi `UsedPartRequest` có `Quantity ≤ 0` → `DomainValidationException`; nhóm theo `SparePartId`, cộng `Quantity` → danh sách `(sparePartId, totalQuantity)`.
6. **Kiểm tra trước, chưa trừ:** với mỗi mã, `part = _spareParts.GetById(id)`; null → `DomainValidationException`; `!part.HasEnoughStock(totalQuantity)` → `InsufficientSparePartException` (QT-03).
7. **Trừ và ghi nhận:** với mỗi mã, `part.DeductStock(totalQuantity)`; `workOrder.AddUsedPart(new SparePartUsage(id, totalQuantity, part.UnitPrice))`. Mỗi mã đúng một dòng.
8. `workOrder.Complete(today)` → `TransitionTo(Completed)` (QT-02), gán `CompletedDate`.
9. `equipment = _equipments.GetById(workOrder.EquipmentId)`.
10. `switch (workOrder)`:
    - `PreventiveWorkOrder p`: `schedule = _schedules.GetById(p.ScheduleId)`; `strategy = _strategies.Single(s => s.CycleType == schedule.CycleType)`; `schedule.UpdateNextDueDate(strategy, today, equipment)` (QT-05); `_schedules.Update(schedule)`.
    - `CorrectiveWorkOrder`: `equipment.MarkAsActive()` (QT-07); `_equipments.Update(equipment)`.
11. Ghi: `_spareParts.Update(part)` cho từng mã, `_workOrders.Update(workOrder)`.
12. Controller: `RedirectToAction("Details", new { id = workOrderId })`. Trang chi tiết là trang Master–Detail: thông tin lệnh và bảng `UsedParts` (mã, tên, số lượng, đơn giá lúc xuất, thành tiền, tổng).

Vì `JsonRepository<T>` trả đối tượng mới ở mỗi lần đọc, ngoại lệ ở bất kỳ bước nào từ 2 đến 10 đều không làm đổi file JSON nào. Câu `switch` theo kiểu lệnh ở bước 10 là hạn chế đã ghi nhận (thêm loại lệnh thứ ba phải sửa chỗ này).

Sơ đồ tuần tự: `Hinh13_Sequence_UC05`. Sơ đồ trạng thái: `Hinh14_State`.

---

## 10. Design Pattern

### 10.1 Strategy (nhóm Hành vi)

| Vai trò | Lớp |
| --- | --- |
| Strategy | `IScheduleCalculationStrategy` |
| ConcreteStrategy | `CalendarDaysStrategy` (`CycleType => ByDays`), `OperatingHoursStrategy` (`CycleType => ByOperatingHours`), `CalendarMonthsStrategy` (`CycleType => ByCalendarMonths`) |
| Context | `MaintenanceSchedule.UpdateNextDueDate(strategy, completedDate, equipment)` |
| Client | `WorkOrderService`, `ScheduleService` (nhận `IEnumerable<IScheduleCalculationStrategy>` qua DI, chọn bằng `Single(s => s.CycleType == ...)`) |

Mở rộng theo tháng dương lịch (đã cài, minh họa nguyên lý Open/Closed): thêm `ByCalendarMonths` vào `ScheduleCycleType`; tạo `CalendarMonthsStrategy` (`completedDate.AddMonths(cycleValue)`); thêm một dòng đăng ký Singleton trong Program.cs; thêm nhãn `"Theo tháng"` và đơn vị `"tháng"` trong `DisplayText`; giới hạn 120 tháng trong `ScheduleFormViewModel`; viết UT-15. **Không** sửa `MaintenanceSchedule`, `WorkOrderService`, `ScheduleService` hay hai strategy cũ: `MaintenanceSchedule` nhận kiểu mới nhờ `Enum.IsDefined`, Service tự chọn chiến lược qua DI. Kịch bản mở rộng `InspectionWorkOrder` (Factory Method) vẫn để ở dạng đề xuất, chưa cài.

Sơ đồ: `Hinh15_Strategy`.

### 10.2 Factory Method chuẩn GoF (nhóm Khởi tạo)

| Vai trò | Lớp |
| --- | --- |
| Creator | `WorkOrderCreator` (abstract) |
| ConcreteCreator | `PreventiveWorkOrderCreator(MaintenanceSchedule schedule)`, `CorrectiveWorkOrderCreator(BreakdownReport report)` |
| Product | `WorkOrder` (abstract) |
| ConcreteProduct | `PreventiveWorkOrder`, `CorrectiveWorkOrder` |
| Client | `ScheduleService.GeneratePreventiveWorkOrder`, `BreakdownService.SubmitBreakdownReport` |

```csharp
public abstract class WorkOrderCreator
{
    public WorkOrder Create(string newId, EquipmentAsset equipment, DateOnly today)
    {
        equipment.EnsureMaintainable();                                 // QT-01
        WorkOrder order = CreateWorkOrder(newId, equipment.Id, today);  // factory method
        order.Validate();
        return order;
    }
    protected abstract WorkOrder CreateWorkOrder(string newId, string equipmentId, DateOnly today);
}
```

- `PreventiveWorkOrderCreator.CreateWorkOrder`: `due = schedule.NextDueDate < today ? today : schedule.NextDueDate`; `new PreventiveWorkOrder(newId, equipmentId, today, due, schedule.Id)`.
- `CorrectiveWorkOrderCreator.CreateWorkOrder`: `new CorrectiveWorkOrder(newId, equipmentId, today, today.AddDays(GetDueDays(report.Severity)), report.Id)`; `private static int GetDueDays(BreakdownSeverity)`: Critical 1, High 2, Medium 3, Low 7.
- Creator giữ dữ liệu của đúng một lần tạo lệnh nên Service `new` Creator, **không** đăng ký DI. Repository, Service, Strategy vẫn qua DI.

Sơ đồ: `Hinh16_FactoryMethod`.

---

## 11. Dữ liệu mẫu (`Data/*.json`)

Yêu cầu chung: khóa ngoại khớp nhau; mọi đối tượng thỏa bất biến (constructor JSON gọi `Validate()` khi Repository đọc file); ngày tương đối quanh thời điểm demo (tháng 12/2026), có dữ liệu `Completed` ở ít nhất 3 tháng khác nhau của năm 2026 để báo cáo F1.5.2 có số.

| File | Số bản ghi | Bắt buộc có |
| --- | --- | --- |
| `Locations.json` | 5 | `LOC-01` … `LOC-05` |
| `Suppliers.json` | 5 | `SUP-01` … `SUP-05` |
| `Technicians.json` | 5 | `Tech-01` … `Tech-05`, chuyên môn Điện/Cơ khí |
| `EquipmentAssets.json` | 10 | Đủ cả 2 lớp con. `EQ-03` **Active** (DEMO-01), lấy đúng ví dụ Biểu mẫu 1: "Máy nén khí trục vít", Electrical 22 kW / 380 V, `LOC-02`, `SUP-01`, lắp 2022-03-15, 5200 giờ, 16 giờ/ngày; `EQ-05` **Broken** (có lệnh sửa chữa đang mở); `EQ-08` **Decommissioned** (demo QT-01, không có lệnh New/Assigned/InProgress nào); có thiết bị `AverageDailyHours` = 8, 16, 24 |
| `MaintenanceSchedules.json` | 8 | Có cả `ByDays` và `ByOperatingHours`; ít nhất 2 lịch đến hạn trong `DueSoonDays`; 1 lịch quá hạn; không có lịch cho `EQ-08` sau ngày thanh lý; mỗi lịch có tối đa một PreventiveWorkOrder đang mở; ít nhất 1 lịch đến hạn **chưa** có lệnh mở (để demo F1.2.3) |
| `SpareParts.json` | 10 | `SP-01` … `SP-10`. `SP-07` "Vòng bi 6205", `UnitPrice` = 85000, **`StockQuantity` = 3**, `MinimumStockLevel` = 5, `SupplierId` = `SUP-02` (đúng ví dụ Biểu mẫu 5 trong báo cáo; dùng cho DEMO-03 và cảnh báo tồn thấp); ít nhất 1 phụ tùng khác dưới ngưỡng |
| `BreakdownReports.json` | 6 | `BR-001` … `BR-006`; mỗi phiếu có **đúng một** `CorrectiveWorkOrder` trỏ tới; `EQ-05` có ≥ 3 phiếu theo thời gian (đứng đầu F1.5.1) |
| `WorkOrders.json` | 12 | 6 Preventive + 6 Corrective. Trạng thái: New 2 (TechnicianId null), Assigned 3, InProgress 3, Completed 3 (có `UsedParts`, `CompletedDate` ở các tháng khác nhau), Cancelled 1 (hủy từ Assigned, giữ TechnicianId; là lệnh **Preventive**, xem BAN_GIAO §4 mục 6) |

Phân bổ lệnh mở cho demo (N = 3):

- `Tech-01` giữ đủ 3 lệnh mở (2 Assigned + 1 InProgress) → giao thêm bị chặn (QT-04).
- `Tech-02` giữ 1 lệnh **Assigned** (dùng cho DEMO-02) và 1 lệnh **InProgress** (dùng cho DEMO-03) → vẫn nhận được lệnh mới ở DEMO-01.
- Lệnh sửa chữa đang mở của `EQ-05` là lệnh InProgress thứ ba, thuộc `Tech-03` (khác `Tech-01`/`Tech-02`).

Ràng buộc nhất quán trạng thái (bắt buộc, vì trạng thái thiết bị chỉ đổi qua QT-06/QT-07):

- Thiết bị có `CorrectiveWorkOrder` đang mở (New/Assigned/InProgress) thì phải ở `Broken`; mỗi thiết bị `Broken` có **đúng một** lệnh sửa chữa đang mở (QT-08).
- Thiết bị `Active` không có lệnh sửa chữa đang mở. Lệnh sửa chữa `Completed` thì thiết bị của nó đã về `Active` (trừ khi sau đó bị báo hỏng lại).
- `EQ-08` (Decommissioned) không có lệnh đang mở và không có lịch có `NextDueDate` sau ngày thanh lý.

Kịch bản demo:

- **DEMO-01:** Operator báo hỏng `EQ-03` → `CorrectiveWorkOrder` tự sinh (New) → Manager giao cho `Tech-02` → `Tech-02` bắt đầu, hoàn thành, ghi 2 phụ tùng → `SpareParts.json` giảm, `EQ-03` về Active.
- **DEMO-02:** `Tech-02` mở thẳng trang Hoàn thành của lệnh đang **Assigned** (chưa bắt đầu) → bị chặn bằng `InvalidStateTransitionException`, Web hiện lỗi tiếng Việt. (Dùng lệnh Assigned chứ không dùng lệnh New: lệnh New chưa có KTV nên sẽ bị chặn trước bằng `WorkOrderAccessDeniedException`.) Trang GET `Complete` mở được với mọi lệnh đang mở của chính KTV; kiểm tra trạng thái nằm ở Service khi POST.
- **DEMO-03:** `Tech-02` hoàn thành lệnh InProgress, nhập 2 dòng `SP-07` × 3 và `SP-07` × 2 (tổng 5, kho còn 3) → `InsufficientSparePartException`, không file JSON nào thay đổi.

---

## 12. Unit Test xUnit (UT-01 → UT-15)

Quy ước: mẫu AAA; tên `UTxx_Lop_Ham_TinhHuong_KetQua`; dùng `Assert.Throws<T>()` cho ca bị chặn. Test Service dùng `Fakes/InMemoryRepository<T> : IRepository<T>`; lớp giả này lưu chuỗi JSON (dùng cùng `JsonSerializerOptions` với `JsonRepository<T>`) và trả **bản sao mới** ở mỗi lần đọc, giống hành vi thật. `IOptions<MaintenanceOptions>` tạo bằng `Options.Create(...)`.

| Mã | Tên test | Phủ |
| --- | --- | --- |
| UT-01 | `UT01_EquipmentAsset_EnsureMaintainable_Decommissioned_ThrowsInvalidEquipmentException` | QT-01 |
| UT-02 | `UT02_WorkOrder_Complete_FromAssigned_ThrowsInvalidStateTransitionException` (kèm một ca đi đúng New → Assigned → InProgress → Completed thì qua) | QT-02 |
| UT-03 | `UT03_SparePart_DeductStock_EqualToStock_StockBecomesZero` | QT-03 biên đúng |
| UT-04 | `UT04_SparePart_DeductStock_ExceedsStockByOne_ThrowsInsufficientSparePartException` | QT-03 biên chặn |
| UT-05 | `UT05_WorkOrderService_AssignTechnician_AtLimitN_ThrowsTechnicianWorkloadExceededException` (kèm ca N−1 thì qua) | QT-04 |
| UT-06 | `UT06_MaintenanceSchedule_UpdateNextDueDate_CalendarDaysVsOperatingHours_ReturnsDifferentDates` | QT-05, Strategy |
| UT-07 | `UT07_OperatingHoursStrategy_CycleShorterThanOneDay_ReturnsAtLeastOneDay` | QT-05 biên `Math.Max(1, …)` |
| UT-08 | `UT08_BreakdownService_SubmitBreakdownReport_MarksBrokenAndCreatesNewCorrectiveWorkOrder` | QT-06, Factory Method |
| UT-09 | `UT09_WorkOrderService_CompleteCorrective_EquipmentReturnsToActive` | QT-07 |
| UT-10 | `UT10_EquipmentAsset_EnsureCanReportBreakdown_Broken_ThrowsInvalidEquipmentException` | QT-08 |
| UT-11 | `UT11_WorkOrderService_Complete_DuplicateLinesSumExceedsStock_ThrowsAndChangesNothing` | QT-03 gộp theo `SparePartId`, tính nguyên tử |
| UT-12 | `UT12_WorkOrderService_Complete_ByOtherTechnician_ThrowsWorkOrderAccessDeniedException` | Phân quyền Tầng 3 |
| UT-13 | `UT13_WorkOrderCreator_CreatesCorrectProductAndDueDate` (Preventive: DueDate theo lịch; Corrective Critical: today + 1) | Factory Method |
| UT-14 | `UT14_JsonRepository_SaveAndReload_PreservesDerivedTypesAndUsedParts` (ghi vào thư mục tạm rồi đọc lại; kiểm tra `$type` ra đúng lớp con và `UsedParts` không mất) | `[JsonPolymorphic]`, Composition |
| UT-15 | `UT15_CalendarMonthsStrategy_MonthEnd_ClampsToLastDayOfMonth` (31/01 + 3 tháng = 30/04; 31/01 + 1 tháng = 28/02 năm thường, 29/02 năm nhuận; kèm ca 12 tháng không phụ thuộc giờ vận hành) | QT-05, Strategy mở rộng |

Mỗi mã UT có thêm các ca phụ cùng tiền tố `UTxx_` (biên, ca đi đúng, ca bị chặn không ghi gì). Tổng 76 hàm test, 153 ca khi chạy (tính cả từng bộ dữ liệu `[Theory]`). Các ca phụ phủ thêm bất biến của mọi Model, 3 ràng buộc chặn (`EquipmentService.Decommission`, `ScheduleService.GeneratePreventiveWorkOrder`, `WorkOrderService.CancelWorkOrder`) và việc `InMemoryRepository<T>` cư xử giống `JsonRepository<T>`.

Lưu kết quả: `dotnet test --logger "trx;LogFileName=test-results.trx"` và chụp màn hình kết quả.

---

## 13. Đóng gói Windows độc lập

```bash
dotnet publish EquipmentMaintenanceWeb -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o publish
```

- `.csproj` khai báo `Data/**` với `CopyToOutputDirectory` và `CopyToPublishDirectory` = `PreserveNewest`. `appsettings.json` và static assets (`wwwroot`) đi theo mặc định.
- Kiểm tra thư mục `publish/` có `EquipmentMaintenanceWeb.exe`, `appsettings.json`, `Data/`, `wwwroot/`.
- Chạy `.exe` (nhấp đúp trong thư mục `publish/`): console hiện `http://localhost:5000` và trình duyệt mặc định tự mở trang đăng nhập (§5.5). Chép `publish/` sang máy khác (không cài .NET SDK), chạy lại, chụp màn hình làm minh chứng C17.

